using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Commands.UpdateEmployeeStatus
{
    public class UpdateEmployeeStatusCommandHandler : ICommandHandler<UpdateEmployeeStatusCommand>
    {
        private readonly BoroContext _context;
        public UpdateEmployeeStatusCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<CommandResult> Handle(UpdateEmployeeStatusCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Employee)
                    .FirstOrDefaultAsync(u => u.UserId == command.UserId);
                if (user == null)
                {
                    return CommandResult.Fail("Usuario no encontrado.");
                }
                user.Employee.Active = (short)(user.Employee.Active == 1 ? 0 : 1);
                user.Employee.UpdateAt = DateTime.UtcNow;
                user.Active = user.Employee.Active;
                user.UpdateAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return CommandResult.Ok("Disponibilidad del empleado y cuenta de usuario actualizado.");
            }
            catch (Exception)
            {
                return CommandResult.Fail("Ocurrió un error al actualizar el estado del empleado.");
            }
        }
    }
}
