using Eboro_api.Features.Prospect.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Prospect.Services.Commands.UpdateProspect
{
    public class UpdateProspectCommandHandler : ICommandHandler<UpdateProspectCommand>
    {
        private readonly BoroContext _context;
        public UpdateProspectCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public  async Task<CommandResult> Handle(UpdateProspectCommand command, CancellationToken cancellationToken = default)
        {
            var existingProspect = await _context.Prospects
                  .FirstOrDefaultAsync(p => p.ProspectId == command.ProspectId, cancellationToken);
            if (existingProspect == null)
                return CommandResult.Fail($"Prospecto con ID {command.ProspectId} no encontrado.");

            if (command.Prospect.EmployeeId.HasValue)
            {
                var existingEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeId == command.Prospect.EmployeeId.Value, cancellationToken);
                if (existingEmployee == null)
                    return CommandResult.Fail($"Empleado con ID {command.Prospect.EmployeeId.Value} no encontrado.");

                existingProspect.EmployeeId = command.Prospect.EmployeeId.Value;
            }

            if (command.Prospect.IdentCardnumber != null)
                existingProspect.IdentCardnumber = command.Prospect.IdentCardnumber.ToUpper();
            if (command.Prospect.Names != null)
                existingProspect.Names = command.Prospect.Names.ToUpper();
            if (command.Prospect.Surname != null)
                existingProspect.Surname = command.Prospect.Surname.ToUpper();
            if (command.Prospect.Zone != null)
                existingProspect.Zone = command.Prospect.Zone.ToUpper();
            if (command.Prospect.Phone != null)
                existingProspect.Phone = command.Prospect.Phone;
            if (command.Prospect.Amount.HasValue)
                existingProspect.RequestedAmount = command.Prospect.Amount.Value;
            if (command.Prospect.Income.HasValue)
                existingProspect.WeekIncome = command.Prospect.Income.Value;
            if (command.Prospect.ProspectStatus != null)
                existingProspect.ProspectStatus = command.Prospect.ProspectStatus;
            if (command.Prospect.BussinesType != null)
                existingProspect.BussinesType = command.Prospect.BussinesType.ToUpper();
            if (command.Prospect.Comments != null)
                existingProspect.Comments = command.Prospect.Comments.ToUpper();
            if (command.Prospect.DateVisit.HasValue)
                existingProspect.DateVisit = DateTime.SpecifyKind(command.Prospect.DateVisit.Value, DateTimeKind.Utc);
            if (command.Prospect.UpdateAt.HasValue)
                existingProspect.UpdateAt = DateTime.SpecifyKind(command.Prospect.UpdateAt.Value, DateTimeKind.Utc);
            if (command.Prospect.Active.HasValue)
                existingProspect.Active = command.Prospect.Active.Value;

            _context.Prospects.Update(existingProspect);

            // --- NEW: update or insert CustomerFile record(s) from command.Prospect.CustomerFiles ---
            var incomingFile = command.Prospect.CustomerFiles?.FirstOrDefault();
            if (incomingFile != null)
            {
                // Try to find the most recent CustomerFile for this prospect
                var existingFile = await _context.CustomerFiles
                    .Where(cf => cf.ProspectId == existingProspect.ProspectId)
                    .OrderByDescending(cf => cf.CreateAt)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingFile != null)
                {
                    // Update only the provided URLs (keep existing when null)
                    if (!string.IsNullOrWhiteSpace(incomingFile.UrlFrontCardnumber))
                        existingFile.UrlFrontCardnumber = incomingFile.UrlFrontCardnumber;
                    if (!string.IsNullOrWhiteSpace(incomingFile.UrlBackCardnumber))
                        existingFile.UrlBackCardnumber = incomingFile.UrlBackCardnumber;
                    if (!string.IsNullOrWhiteSpace(incomingFile.UrlDocEvidencia))
                        existingFile.UrlDocEvidencia = incomingFile.UrlDocEvidencia;

                    existingFile.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                    _context.CustomerFiles.Update(existingFile);
                }
                else
                {
                    // Insert new customer file record
                    var newFile = new CustomerFile
                    {
                        ProspectId = existingProspect.ProspectId,
                        UrlFrontCardnumber = incomingFile.UrlFrontCardnumber ?? string.Empty,
                        UrlBackCardnumber = incomingFile.UrlBackCardnumber,
                        UrlDocEvidencia = incomingFile.UrlDocEvidencia,
                        CreateAt = DateTime.SpecifyKind(incomingFile.CreateAt == default ? DateTime.UtcNow : incomingFile.CreateAt, DateTimeKind.Utc),
                        UpdateAt = incomingFile.UpdateAt.HasValue ? DateTime.SpecifyKind(incomingFile.UpdateAt.Value, DateTimeKind.Utc) : null
                    };
                    _context.CustomerFiles.Add(newFile);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return CommandResult.Ok("Prospecto actualizado exitosamente.");
        }
    }
}
