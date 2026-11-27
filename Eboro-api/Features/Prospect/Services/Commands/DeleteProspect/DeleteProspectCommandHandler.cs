using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Prospect.Services.Commands.DeleteProspect
{
    public class DeleteProspectCommandHandler : ICommandHandler<DeleteProspectCommand>
    {
        private readonly BoroContext _context;
        public DeleteProspectCommandHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CommandResult> Handle(DeleteProspectCommand command, CancellationToken cancellationToken = default)
        {
            var existingProspect = await _context.Prospects
                .FirstOrDefaultAsync(p => p.ProspectId == command.ProspectId, cancellationToken);

            if (existingProspect == null)
                return CommandResult.Fail($"Prospecto con ID {command.ProspectId} no encontrado.");

            existingProspect.Active = 0;
            existingProspect.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
            _context.Prospects.Update(existingProspect);
            await _context.SaveChangesAsync(cancellationToken);

            return CommandResult.Ok("Prospecto eliminado lógicamente (Active = 0).");
        }
    }
}
