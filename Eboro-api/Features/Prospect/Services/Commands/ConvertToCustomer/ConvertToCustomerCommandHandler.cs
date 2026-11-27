using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Prospect.Services.Commands.ConvertToCustomer
{
    public class ConvertToCustomerCommandHandler : ICommandHandler<ConvertToCustomerCommand>
    {
        private readonly BoroContext _context;
        public ConvertToCustomerCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<CommandResult> Handle(ConvertToCustomerCommand command, CancellationToken cancellationToken = default)
        {
            if (command.ProspectId <= 0)
                return CommandResult.Fail("ProspectId es requerido.");

            if (command.EmployeeId <= 0)
                return CommandResult.Fail("EmployeeId es requerido.");

            var existingProspect = await _context.Prospects
                .FirstOrDefaultAsync(p => p.ProspectId == command.ProspectId, cancellationToken);
            if (existingProspect == null)
                return CommandResult.Fail($"Prospecto con ID {command.ProspectId} no encontrado.");

            var employeeExists = await _context.Employees
                .AnyAsync(e => e.EmployeeId == command.EmployeeId, cancellationToken);
            if (!employeeExists)
                return CommandResult.Fail($"Empleado con ID {command.EmployeeId} no encontrado.");

            if (existingProspect.Active != 1)
                return CommandResult.Fail("El prospecto no está activo.");

            if (string.IsNullOrWhiteSpace(existingProspect.IdentCardnumber))
                return CommandResult.Fail("El prospecto no tiene un número de cédula asignado.");

            var normalizedIdent = existingProspect.IdentCardnumber.Trim().ToUpper();
            var customerExists = await _context.Customers
                .AnyAsync(c => c.IdentCardnumber != null && c.IdentCardnumber.ToUpper() == normalizedIdent, cancellationToken);
            if (customerExists)
                return CommandResult.Fail($"Ya existe un cliente con el número de cédula {normalizedIdent}.");

            var documentType = FirstValue(existingProspect.DocumentType, "PENDIENTE");
            var issueDate = existingProspect.ExpeditionTime ?? DefaultDate();
            var expirationDate = existingProspect.ExpirationDate ?? DefaultDate();
            var nationality = FirstValue(existingProspect.Nationality, "PENDIENTE");
            var personType = FirstValue(existingProspect.PersonType, "PENDIENTE");

            var age = (short)0;

            var phoneNumbers = BuildPhoneNumbers(existingProspect.Phone);
            if (phoneNumbers.Count == 0)
                return CommandResult.Fail("Debe existir al menos un número de teléfono para crear el cliente.");

            var areaId = await ResolveAreaId(existingProspect.Zone, cancellationToken);
            var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
            var customer = new Shared.BaseModels.Customer
            {
                EmployeeId = command.EmployeeId,
                BranchId = null,
                AreaId = areaId,
                MaritalStatusId = null,
                CustomerClassificationId = 1, // Nuevo cliente (id 1)
                IdentCardnumber = normalizedIdent,
                DocumentType = documentType,
                IssueDate = ToUtc(issueDate),
                ExpirationDate = ToUtc(expirationDate),
                Names = existingProspect.Names,
                Surnames = existingProspect.Surname,
                Nationality = nationality,
                Email = null,
                BirthDate = null,
                Age = age,
                Profession = "PENDIENTE",
                PersonType = personType,
                Address = "PENDIENTE",
                Neighborhood = "PENDIENTE",
                Latitude = null,
                Longitude = null,
                PhoneNumbers = phoneNumbers,
                CreatedAt = now,
                UpdateAt = null,
                Active = 1
            };

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                _context.Customers.Add(customer);

                existingProspect.ProspectStatus = "APROBADO";
                existingProspect.UpdateAt = now;
                _context.Prospects.Update(existingProspect);

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return CommandResult.Ok("Prospecto convertido a cliente exitosamente.", new
                {
                    customer.CustomerId,
                    existingProspect.ProspectId
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return CommandResult.Fail($"Error al convertir el prospecto a cliente: {BuildErrorMessage(ex)}");
            }
        }

        private static string FirstValue(params string?[] values)
        {
            return values
                .Select(value => value?.Trim())
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
        }

        private async Task<int?> ResolveAreaId(string? zone, CancellationToken cancellationToken)
        {
            var normalizedZone = zone?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedZone))
                return null;

            return await _context.Areas
                .AsNoTracking()
                .Where(a => a.Status && EF.Functions.ILike(a.Name, normalizedZone))
                .Select(a => (int?)a.AreaId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static DateTime ToUtc(DateTime value)
        {
            return value.Kind switch
            {
                DateTimeKind.Utc => value,
                DateTimeKind.Local => value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
            };
        }

        private static DateTime DefaultDate()
        {
            return DateTime.SpecifyKind(new DateTime(1900, 1, 1), DateTimeKind.Utc);
        }

        private static List<string> BuildPhoneNumbers(string? prospectPhone)
        {
            return new[] { prospectPhone }
                .Select(phone => phone?.Trim())
                .Where(phone => !string.IsNullOrWhiteSpace(phone))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Cast<string>()
                .ToList();
        }

        private static string BuildErrorMessage(Exception ex)
        {
            return ex.InnerException == null
                ? ex.Message
                : $"{ex.Message} {ex.InnerException.Message}";
        }
    }
}
