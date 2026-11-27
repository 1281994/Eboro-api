using Eboro_api.Features.Employee.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Commands.CreateRole
{
    public class CreateRoleCommandHandler : ICommandHandler<CreateRoleCommand>
    {
        private readonly BoroContext _context;

        public CreateRoleCommandHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CommandResult> Handle(CreateRoleCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                // Build permission list from the command payload
                var permissions = new List<(Permission permission, short state)>();
                foreach (var permissionDto in command.Permissions)
                {
                    var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionDto.Name, cancellationToken);

                    if (permission == null)
                    {
                        return CommandResult.Fail($"El permiso proporcionado no se encontro");
                    }

                    var normalizedState = permissionDto.Status ?? 1;
                    permissions.Add((permission, normalizedState));
                }
                // Create the role entity
                var newRole = new Role
                {
                    Name = command.roleDto.RolName.ToUpper(),
                    Description = command.roleDto.Description
                };
                _context.Roles.Add(newRole); // Persist the role to get its ID
                await _context.SaveChangesAsync(cancellationToken);

                // Assign permissions to the role
                foreach (var (permission, state) in permissions)
                {
                    var rolePermission = new RolePermission
                    {
                        IdUserRol = newRole.RolId,
                        IdPermission = permission.IdPermission,
                        State = state

                    };
                    _context.RolePermissions.Add(rolePermission);
                }
                await _context.SaveChangesAsync(cancellationToken); // Save permission assignments
                return CommandResult.Ok("Rol creado exitosamente.", newRole);

            }
            catch (Exception ex)
            {
                return CommandResult.Fail($"Error al crear el rol: {ex.Message}");
            }
        }
    }
}
