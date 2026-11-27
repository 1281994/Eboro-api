using Eboro_api.Features.Authentication.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.BaseModels;
using Eboro_api.Shared.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Eboro_api.Features.Authentication.Services
{
    public class JwtAuthenticateManager: IJwtAuthenticationManager
    {
        private readonly string key;
        private readonly BoroContext _context;
        public JwtAuthenticateManager(string key, BoroContext context)
        {
            this.key = key;
            _context = context;
        }

        public async Task<TokenModel?> AuthenticateAsync(string username, string password, string deviceId)
        {
            // Validar entradas
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            username = username.Trim();

            // Obtener el id del usuario a partir del único valor que coincide con el username
            int userId;
            try
            {
                // Use AsNoTracking to avoid returning a cached/tracked user id/entity
                userId = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.Active == 1 && EF.Functions.ILike(u.Username, username))
                    .Select(u => u.UserId)
                    .SingleOrDefaultAsync();
            }
            catch (InvalidOperationException)
            {
                // Existe más de un usuario con el mismo username -> tratar como fallo de autenticación
                return null;
            }

            if (userId == 0)
            {
                // No se encontró el usuario
                return null;
            }

            // Cargar el usuario por id (incluye los hashes necesarios para verificar la contraseña)
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return null;
            }

            if (user.PasswordHash == null || user.HashSalt == null)
            {
                return null;
            }

            // Verificar la contraseña
            bool isPasswordValid = PasswordHasher.VerifyPassword(password, user.PasswordHash, user.HashSalt);
            if (!isPasswordValid)
            {
                return null;
            }

            // Construir claims básicos
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString())
            };

            // Obtener roles basados en userId y agregarlos a los claims
            var roleNames = await _context.UserRoles
                .AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Rol)
                .Select(ur => ur.Rol != null ? ur.Rol.Name : null)
                .Where(r => r != null)
                .ToListAsync();

            foreach (var role in roleNames)
            {
                claims.Add(new Claim(ClaimTypes.Role, role!));
            }

            // Generate a JWT token
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenkey = Encoding.ASCII.GetBytes(key);
            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(tokenkey), SecurityAlgorithms.HmacSha256Signature),
                IssuedAt = DateTime.UtcNow,
                Issuer = "Eboro_Main",
                Audience = "Eboro_Main"
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(token);
            string refreshToken = GenerateRefreshToken();
            if (string.IsNullOrEmpty(refreshToken))
            {
                return null;
            }
            var isSaved = SaveToken(user.UserId, refreshToken, deviceId);
            if (!isSaved)
            {
                return null;
            }
            TokenModel tokenModel = new TokenModel()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ValidUptoUtc = DateTime.UtcNow.AddDays(2),
                EmployeeId = user.EmployeeId,
                Userid = user.UserId
            };
            return tokenModel;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
           
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
        private bool SaveToken(int userId, string refreshToken, string deviceId)
        {
            // verify if user device exists
            var existingUserDevice = _context.UserDevices
                .FirstOrDefault(ud => ud.UserId == userId && ud.DeviceId == deviceId);
            if (existingUserDevice != null)
            {
                // update existing record
                existingUserDevice.MobileToken = refreshToken;
                existingUserDevice.LastUpdated = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
                existingUserDevice.IsActive = true;
                _context.UserDevices.Update(existingUserDevice);
                _context.SaveChanges();
                return true;
            }
            // create new record
            var saveUserDevice = new UserDevice
            {
                UserId = userId,
                DeviceId = deviceId,
                MobileToken = refreshToken,
                IsActive = true,
                LastUpdated = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified)
            };
            // save to database
            _context.UserDevices.Add(saveUserDevice);
            _context.SaveChanges();
            return true;
        }

        public async Task<TokenModel?> RefreshAsync(string accessToken, string refreshToken, string deviceId)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(accessToken);
            var username = token.Claims.FirstOrDefault(claim => claim.Type == "unique_name")?.Value;

            if (username == null)
                return null;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                return null;
            var userDevice = await _context.UserDevices
                .Where(ud => ud.UserId == user.UserId && ud.IsActive && ud.DeviceId == deviceId)
                .OrderByDescending(ud => ud.LastUpdated)
                .FirstOrDefaultAsync();

            if (userDevice == null || userDevice.MobileToken != refreshToken)
                return null;

            // Generar nuevos tokens
            var newAccessToken = GenerateAccessToken(user);
            var newRefreshToken = GenerateRefreshToken();

            // Actualizar el refresh token en la base de datos
            userDevice.MobileToken = newRefreshToken;
            userDevice.LastUpdated = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            userDevice.IsActive = true;
            await _context.SaveChangesAsync();

            return new TokenModel
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ValidUptoUtc = DateTime.UtcNow.AddDays(2),
            };
        }
        public string GenerateAccessToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            // obtener la clave secreta desde la configuración
            var key = Encoding.ASCII.GetBytes(this.key);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(ClaimTypes.Name, user.Username),
            // Puedes agregar más claims si lo necesitas
        }),
                Expires = DateTime.UtcNow.AddMinutes(60),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = "Eboro_Main",
                Audience = "Eboro_Main"
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
