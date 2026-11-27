using System.Text.Json;
using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Infrastructure.Providers.Storage;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Prospect.Services.Commands.AddProspect
{
    public class AddProspectCommandHandler : ICommandHandler<AddProspectCommand>
    {
        private readonly BoroContext _context;
        private readonly IStorageProvider _storageProvider;
        private readonly IWebSocketRegistry _registry;
        public AddProspectCommandHandler(BoroContext context, IStorageProvider storageProvider, IWebSocketRegistry registry)
        {
            _context = context;
            _storageProvider = storageProvider;
            _registry = registry;
        }
        public  async Task<CommandResult> Handle(AddProspectCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                if (command.ProspectId <= 0)
                    return CommandResult.Fail("ProspectId es requerido.");

                var prospect = await _context.Prospects
                    .FirstOrDefaultAsync(p => p.ProspectId == command.ProspectId, cancellationToken);

                if (prospect == null)
                    return CommandResult.Fail($"Prospecto con ID {command.ProspectId} no encontrado.");

                // verify employee exists
                var existingEmployee = await _context.Employees
                    .AnyAsync(e => e.EmployeeId == command.Prospect.EmployeeId, cancellationToken);

                if (!existingEmployee)
                    return CommandResult.Fail($"Empleado con ID {command.Prospect.EmployeeId} no encontrado.");

                // Ensure required files are present
                var files = command.Files ?? new List<IFormFile>();
                if (files.Count < 2)
                {
                    return CommandResult.Fail("Se requieren al menos las imágenes de frente y reverso de la cédula.");
                }

                var normalizedIdent = prospect.IdentCardnumber?.Trim().ToUpper() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(normalizedIdent))
                    return CommandResult.Fail("El prospecto no tiene cédula registrada para subir archivos.");

                // Build upload descriptor (handler chooses folders)
                var filesToUpload = new List<(IFormFile file, string folder, string cedula)>();
                // first two: front/back
                filesToUpload.Add((files[0], "Testing/cedula/frente", normalizedIdent ?? string.Empty));
                filesToUpload.Add((files[1], "Testing/cedula/reverso", normalizedIdent ?? string.Empty));
                if (files.Count > 2)
                {
                    // optional evidence
                    filesToUpload.Add((files[2], "Testing/evidencias/negocio", normalizedIdent ?? string.Empty));
                }

                // Upload files AFTER validation
                var urls = await _storageProvider.UploadFilesAsync(filesToUpload);
                if (urls.Count < 2)
                {
                    return CommandResult.Fail("Error al subir archivos.");
                }

                prospect.EmployeeId = command.Prospect.EmployeeId;
                prospect.DocumentType = command.Prospect.DocumentType?.Trim().ToUpper();
                prospect.ExpeditionTime = command.Prospect.ExpeditionTime.HasValue
                    ? DateTime.SpecifyKind(command.Prospect.ExpeditionTime.Value, DateTimeKind.Utc)
                    : null;
                prospect.ExpirationDate = command.Prospect.ExpirationDate.HasValue
                    ? DateTime.SpecifyKind(command.Prospect.ExpirationDate.Value, DateTimeKind.Utc)
                    : null;
                prospect.Zone = command.Prospect.Zone?.Trim().ToUpper();
                prospect.Nationality = command.Prospect.Nationality?.Trim().ToUpper();
                prospect.PersonType = command.Prospect.PersonType?.Trim().ToUpper();
                prospect.WeekIncome = command.Prospect.WeekIncome;
                prospect.BussinesType = command.Prospect.BussinesType?.Trim().ToUpper();
                prospect.Comments = command.Prospect.Comments?.Trim().ToUpper();
                prospect.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                prospect.Active = 1;

                // Persist uploaded file records
                var frontUrl = urls.ElementAtOrDefault(0);
                var backUrl = urls.ElementAtOrDefault(1);
                var evidUrl = urls.ElementAtOrDefault(2);

                var existingFile = await _context.CustomerFiles
                    .Where(cf => cf.ProspectId == prospect.ProspectId)
                    .OrderByDescending(cf => cf.CreateAt)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingFile != null)
                {
                    existingFile.UrlFrontCardnumber = frontUrl ?? existingFile.UrlFrontCardnumber;
                    existingFile.UrlBackCardnumber = backUrl ?? existingFile.UrlBackCardnumber;
                    existingFile.UrlDocEvidencia = evidUrl ?? existingFile.UrlDocEvidencia;
                    existingFile.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                    _context.CustomerFiles.Update(existingFile);
                }
                else
                {
                    var file = new CustomerFile
                    {
                        ProspectId = prospect.ProspectId,
                        UrlFrontCardnumber = frontUrl,
                        UrlBackCardnumber = backUrl,
                        UrlDocEvidencia = evidUrl,
                        CreateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc)
                    };

                    _context.CustomerFiles.Add(file);
                }

                _context.Prospects.Update(prospect);

                await _context.SaveChangesAsync(cancellationToken);

                // Notificar a Gerentes conectados con el nombre del prospecto
                try
                {
                    var notification = new
                    {
                        type = "notification",
                        fromRole = "System",
                        payload = new
                        {
                            eventType = "prospect_added",
                            name = $"{prospect.Names} {prospect.Surname}".Trim(),
                            prospectId = prospect.ProspectId
                        }
                    };

                    var json = JsonSerializer.Serialize(notification);
                    await _registry.SendAsync("Gerente", json, cancellationToken);
                }
                catch
                {
                    // ignorar errores de notificación
                }

                return CommandResult.Ok("Prospección full registrada exitosamente.");
            }
            catch (Exception ex)
            {
               return CommandResult.Fail($"Error al agregar el prospecto: {ex.Message}");
            }
        }
    }
}
