using Eboro_api.Features.Employee.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Commands.UpdateRole
{
    public class UpdateRoleCommandHandler : ICommandHandler<UpdateRoleCommand>
    {
        private readonly BoroContext _context;

        public UpdateRoleCommandHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CommandResult> Handle(UpdateRoleCommand command, CancellationToken cancellationToken = default)
        {
            if (command.Permissions == null || command.Permissions.Count == 0)
            {
                return CommandResult.Fail("No se proporcionaron permisos para actualizar.");
            }

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RolId == command.RoleId, cancellationToken);

            if (role == null)
            {
                return CommandResult.Fail("El rol especificado no existe.");
            }

            var currentAssignments = await _context.RolePermissions
                .Where(rp => rp.IdUserRol == role.RolId)
                .ToDictionaryAsync(rp => rp.IdPermission, rp => rp, cancellationToken);

            foreach (var permissionDto in command.Permissions)
            {
                var permission = await _context.Permissions
                    .FirstOrDefaultAsync(p => p.IdPermission == permissionDto.PermissionId, cancellationToken);

                if (permission == null)
                {
                    return CommandResult.Fail($"El permiso con ID '{permissionDto.PermissionId}' no existe.");
                }

                var desiredState = permissionDto.Status ?? 1;

                if (currentAssignments.TryGetValue(permission.IdPermission, out var existingAssignment))
                {
                    existingAssignment.State = desiredState;
                }
                else
                {
                    var newAssignment = new RolePermission
                    {
                        IdUserRol = role.RolId,
                        IdPermission = permission.IdPermission,
                        State = desiredState
                    };
                    _context.RolePermissions.Add(newAssignment);
                    currentAssignments.Add(permission.IdPermission, newAssignment);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return CommandResult.Ok("Permisos del rol actualizados correctamente.", role);
        }
    }
}
