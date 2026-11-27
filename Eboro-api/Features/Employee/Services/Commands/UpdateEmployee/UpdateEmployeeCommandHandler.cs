using Eboro_api.Features.Employee.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Eboro_api.Shared.Utils;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : ICommandHandler<UpdateEmployeeCommand>
    {
        private readonly BoroContext _context;
        public UpdateEmployeeCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<CommandResult> Handle(UpdateEmployeeCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Employee)
                    .Include(user => user.UserRoles)
                    .ThenInclude(ur => ur.Rol)
                    .FirstOrDefaultAsync(u => u.UserId == command.Id);

                if (user == null)
                {
                    return CommandResult.Fail("Usuario no encontrado.");
                }
                // if the name or surname or phone is different, update it
                if (user.Employee.Names == command.Employee.Names 
                    && user.Employee.Surname == command.Employee.Surnames 
                    && user.Employee.AssignedPhone == command.Employee.Phone 
                    && user.Employee.Address == command.Employee.Address 
                    && user.Employee.Latitude == command.Employee.Latitude 
                    && user.Employee.Longitude == command.Employee.Longitude
                    && user.Username == command.Employee.UserName 
                    && string.IsNullOrEmpty(command.Employee.Password) 
                    && user.UserRoles.FirstOrDefault()?.Rol.Name == command.Employee.Role)
                {
                    return CommandResult.Fail("No se han realizado cambios en los detalles del empleado.");
                }
                else
                {
                    user.Employee.Names = command.Employee.Names?.ToUpper();
                    user.Employee.Surname = command.Employee.Surnames?.ToUpper();
                    user.Employee.AssignedPhone = command.Employee.Phone;
                    user.Employee.Address = command.Employee.Address?.ToUpper();
                    user.Employee.Latitude = command.Employee.Latitude;
                    user.Employee.Longitude = command.Employee.Longitude;
                }
                // Update role
                var newRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == command.Employee.Role);
                if (newRole == null)
                {
                    return CommandResult.Fail("El rol especificado no existe.");
                }
                // Put the updated role
                var userRole = user.UserRoles.FirstOrDefault();
                if (userRole == null)
                {
                    // If the user has no role, create a new UserRole
                    userRole = new UserRole
                    {
                        User = user,
                        Rol = newRole
                    };
                    _context.UserRoles.Add(userRole);
                    // save changes
                    await _context.SaveChangesAsync();
                }
                else
                {
                    userRole.Rol = newRole;
                }
                // if the username is different, update it
                if (user.Username != command.Employee.UserName)
                {
                    // Check if the new username is already taken
                    if (await _context.Users.AnyAsync(u => u.Username == command.Employee.UserName && u.UserId != command.Id))
                    {
                        return CommandResult.Fail("El nombre de usuario ya está en uso.");
                    }
                    else
                    {
                        user.Username = command.Employee.UserName;
                    }
                }
                // if the password is different from null or empty, update it
                if (!string.IsNullOrWhiteSpace(command.Employee.Password))
                {
                    Console.WriteLine("Actualizando contraseña del empleado");
                    // Compute the new hash and salt first, then assign and save once to avoid intermediate invalid state
                    var (passwordHash, hashSalt) = PasswordHasher.HashPassword(command.Employee.Password);
                    user.PasswordHash = passwordHash;
                    user.HashSalt = hashSalt;
                    Console.WriteLine("Contraseña actualizada");
                    Console.WriteLine("Hash: " + Convert.ToBase64String(passwordHash));
                    Console.WriteLine("Salt: " + Convert.ToBase64String(hashSalt));
                }

                user.Employee.UpdateAt = command.Employee.UpdateAt.UtcDateTime;
                user.UpdateAt = command.Employee.UpdateAt.UtcDateTime;
                await _context.SaveChangesAsync(cancellationToken);
                return CommandResult.Ok("Detalles del empleado actualizados correctamente.");
            }
            catch (Exception)
            {
                return CommandResult.Fail("Ocurrió un error al actualizar los detalles del empleado.");
            }
        }
    }
}
