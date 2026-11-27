using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Prospect.Services.Commands.RejectProspect
{
    public class RejectProspectCommandHandler : ICommandHandler<RejectProspectCommand>
    {
        private readonly BoroContext _context;
        public RejectProspectCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<CommandResult> Handle(RejectProspectCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                var existingProspect = await _context.Prospects
                   .FirstOrDefaultAsync(p => p.ProspectId == command.ProspectId);
                if (existingProspect == null)
                    return CommandResult.Fail("Prospecto no encontrado");
                // actualizar el estado del prospecto
                existingProspect.ProspectStatus = "RECHAZADO";
                existingProspect.Comments = command.Reason;
                existingProspect.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                _context.Prospects.Update(existingProspect);
                await _context.SaveChangesAsync();
                return CommandResult.Ok("Prospecto rechazado exitosamente");
            }
            catch (Exception)
            {
                return CommandResult.Fail("Error al rechazar el prospecto");
            }
        }
    }
}
