using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Infrastructure.Providers.Storage;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Prospect.Services.Commands.RegisterFirstProspection
{
    public class RegisterFirstProspectionCommandHandler : ICommandHandler<RegisterFirstProspectionCommand>
    {
        private readonly BoroContext _context;
        private readonly IStorageProvider _storageProvider;

        public RegisterFirstProspectionCommandHandler(BoroContext context, IStorageProvider storageProvider)
        {
            _context = context;
            _storageProvider = storageProvider;
        }

        public async Task<CommandResult> Handle(RegisterFirstProspectionCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                var dto = command.Prospect;

                if (dto.EmployeeId <= 0)
                {
                    return CommandResult.Fail("EmployeeId debe ser un número positivo.");
                }
                if (string.IsNullOrWhiteSpace(dto.IdentCardnumber))
                    return CommandResult.Fail("El numero de Identificacion es requerido.");
                if (string.IsNullOrWhiteSpace(dto.Names))
                    return CommandResult.Fail("Nombres es requerido.");
                if (string.IsNullOrWhiteSpace(dto.Surname))
                    return CommandResult.Fail("Un apellido es requerido.");
                if (string.IsNullOrWhiteSpace(dto.Phone))
                    return CommandResult.Fail("Phone es requerido.");
                if (dto.RequestedAmount <= 0)
                    return CommandResult.Fail("RequestedAmount debe ser mayor que cero.");
                if (dto.SignatureFormFile.Length == 0)
                    return CommandResult.Fail("La firma del prospecto es requerido.");

                var normalizedIdent = dto.IdentCardnumber.Trim().ToUpper();
                var phone = dto.Phone.Trim();

                var existingProspect = await _context.Prospects
                    .AnyAsync(p => p.IdentCardnumber.ToUpper() == normalizedIdent || p.Phone == phone, cancellationToken);

                if (existingProspect)
                    return CommandResult.Fail("Existe un registro asociado al número/cédula proporcionado.");

                var signatureUrl = await _storageProvider.UploadFileAsync(dto.SignatureFormFile, "Testing/firmas", normalizedIdent);

                var prospect = new Shared.BaseModels.Prospect
                {
                    EmployeeId = dto.EmployeeId,
                    IdentCardnumber = normalizedIdent,
                    Names = dto.Names.Trim().ToUpper(),
                    Surname = dto.Surname.Trim().ToUpper(),
                    Phone = phone,
                    RequestedAmount = dto.RequestedAmount,
                    SignatureUrl = signatureUrl,
                    ProspectStatus = "PENDIENTE",
                    UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
                    Active = 1
                };

                _context.Prospects.Add(prospect);
                await _context.SaveChangesAsync(cancellationToken);

                return CommandResult.Ok("Primera prospección registrada exitosamente.", new
                {
                    prospect.ProspectId,
                    prospect.SignatureUrl
                });
            }
            catch (Exception ex)
            {
                return CommandResult.Fail($"Error al registrar la primera prospección: {ex.Message}");
            }
        }
    }
}
