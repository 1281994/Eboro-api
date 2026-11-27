using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Eboro_api.Shared.Utils;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Commands.CreateEmployee
{
    public class createEmployeeCommandHandler :ICommandHandler<createEmployeeCommand>
    {
        private readonly BoroContext _context;

        public createEmployeeCommandHandler(BoroContext context)
        {
            _context = context;
        }

        public  async Task<CommandResult> Handle(createEmployeeCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                if (await _context.Users.AnyAsync(u => u.Username == command.EmployeeDto.UserName))
                {
                    return CommandResult.Fail("El nombre de usuario ya está en uso.");
                }
                string prefix = command.EmployeeDto.Codesufix;
                int maxNumber = 0;
                // Obtener todos los códigos que comienzan con el prefijo
                List<string> existingCodes = await _context.Employees
                    .Where(e => e.CodeEmployee.StartsWith(prefix))
                    .Select(e => e.CodeEmployee)
                    .ToListAsync();

                // Buscar el número más alto después del prefijo
                foreach (var code in existingCodes)
                {
                    string numberPart = code.Substring(prefix.Length);
                    if (int.TryParse(numberPart, out int number))
                    {
                        if (number > maxNumber)
                        {
                            maxNumber = number;
                        }
                    }
                }
                // Generar el nuevo número
                int newNumber = maxNumber + 1;

                string newEmployeeCode = $"{prefix}{newNumber}";

                // 3. Crear la instancia del Empleado
                var employee = new Shared.BaseModels.Employee
                {
                    CodeEmployee = newEmployeeCode.ToUpper(),
                    Names = command.EmployeeDto.Names.ToUpper(),
                    Surname = command.EmployeeDto.Surnames.ToUpper(),
                    AssignedPhone = command.EmployeeDto.Phone,
                    Address = command.EmployeeDto.Address?.ToUpper(),
                    Latitude = command.EmployeeDto.Latitude,
                    Longitude = command.EmployeeDto.Longitude,
                    CreateAt = command.EmployeeDto.CreateAt.UtcDateTime,
                    Active = 1
                };
                // 3. Hashear la contraseña de forma segura
                var (passwordHash, hashSalt) = PasswordHasher.HashPassword(command.EmployeeDto.Password);

                // 4. Crear la instancia del Usuario
                var user = new User
                {
                    Username = command.EmployeeDto.UserName,
                    PasswordHash = passwordHash,
                    HashSalt = hashSalt,
                    CreateAt = command.EmployeeDto.CreateAt.UtcDateTime,
                    Active = 1
                };
                // Asignar el empleado al usuario
                user.Employee = employee;

                // 5 . Asignar el rol al usuario
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == command.EmployeeDto.Role);
                if (role == null)
                {
                    //return BadRequest(new { message = "El rol especificado no existe." });
                }

                // 6 asociar el rol al usuario
                var userRole = new UserRole
                {
                    User = user,
                    Rol = role ?? new Role()
                };
                _context.UserRoles.Add(userRole);

                // 7. Guardar los cambios en la base de datos
                await _context.SaveChangesAsync();

                // 8 . Retornar una respuesta exitosa
                return CommandResult.Ok("Empleado creado exitosamente.");
            }
            catch (Exception ex)
            {
                return CommandResult.Fail($"Error al crear el empleado: {ex.Message}");
            }
        }
    }
}
