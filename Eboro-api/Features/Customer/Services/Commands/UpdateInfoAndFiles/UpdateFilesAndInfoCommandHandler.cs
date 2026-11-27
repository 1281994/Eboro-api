using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Infrastructure.Providers.Storage;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Features.Customer.Models;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Customer.Services.Commands.UpdateInfoAndFiles
{
    public class UpdateFilesAndInfoCommandHandler : ICommandHandler<UpdateFilesAndInfoCommand>
    {
        private readonly BoroContext _boroContext;
        public UpdateFilesAndInfoCommandHandler(IStorageProvider storageProvider, BoroContext boroContext)
        {
            _boroContext = boroContext;
        }

        public async Task<CommandResult> Handle(UpdateFilesAndInfoCommand command, CancellationToken cancellationToken = default)
        {
            // Find ProspectId by IdentCardnumber early (used as link between prospect files and client files)
            int? prospectId = null;
            Shared.BaseModels.Prospect? prospect = null;
            if (!string.IsNullOrWhiteSpace(command.IdentCardnumber))
            {
                prospect = await _boroContext.Prospects
                    .FirstOrDefaultAsync(p => p.IdentCardnumber == command.IdentCardnumber, cancellationToken);
                if (prospect != null)
                    prospectId = prospect.ProspectId;
            }

            // update customer info (only fields provided in the command)
            var customer = await _boroContext.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == command.CustomerId, cancellationToken);

            // If customer missing but there are history-only files and we have a prospect linkage, allow inserting history without failing
            var hasHistoryOnlyFiles = command.Files != null && command.Files.Any(f => f != null && f.IsHistory && !string.IsNullOrWhiteSpace(f.UrlDocEvidencia));
            if (customer == null && !(hasHistoryOnlyFiles && prospectId.HasValue))
            {
                return CommandResult.Fail("Customer not found");
            }

            if (customer != null)
            {
                if (command.EmployeeId != 0) customer.EmployeeId = command.EmployeeId;
                if (command.Names is not null) customer.Names = command.Names;
                if (command.Surnames is not null) customer.Surnames = command.Surnames.ToUpper();
                if (command.Email is not null) customer.Email = NormalizeEmail(command.Email);
                if (command.Address is not null) customer.Address = command.Address.ToUpper();
                if (command.Neighborhood is not null) customer.Neighborhood = command.Neighborhood.ToUpper();
                if (command.Latitude is not null) customer.Latitude = command.Latitude;
                if (command.Longitude is not null) customer.Longitude = command.Longitude;
                if (command.PhoneNumbers is not null) customer.PhoneNumbers = command.PhoneNumbers;
                customer.UpdateAt = command.UpdateAt ?? DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                if (command.Active is not null) customer.Active = command.Active.Value;

                // Update additional customer fields
                if (command.DocumentType is not null) customer.DocumentType = command.DocumentType;
                if (command.IssueDate.HasValue) customer.IssueDate = command.IssueDate.Value;
                if (command.ExpirationDate.HasValue) customer.ExpirationDate = command.ExpirationDate.Value;
                if (command.PersonType is not null) customer.PersonType = command.PersonType;
                if (command.Nationality is not null) customer.Nationality = command.Nationality;
                if (command.Profession is not null) customer.Profession = command.Profession;
                if (command.BirthDate.HasValue) customer.BirthDate = command.BirthDate.Value;
                if (command.BranchId.HasValue) customer.BranchId = command.BranchId.Value;
                if (command.AreaId.HasValue) customer.AreaId = command.AreaId.Value;
                if (command.MaritalStatusId.HasValue) customer.MaritalStatusId = command.MaritalStatusId.Value;
                if (command.CustomerClassificationId.HasValue) customer.CustomerClassificationId = command.CustomerClassificationId.Value;

                _boroContext.Customers.Update(customer);
            }

            // Update Zone in the associated Prospect if provided
            if (prospect != null && !string.IsNullOrWhiteSpace(command.Zone))
            {
                prospect.Zone = command.Zone.ToUpper();
                prospect.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                _boroContext.Prospects.Update(prospect);
            }

            // Update customer files (the command carries the final URLs to persist)
            if (command.Files != null && command.Files.Any())
            {
                foreach (var incoming in command.Files)
                {
                    if (incoming == null)
                    {
                        // skip null entries to avoid NRE
                        continue;
                    }

                    // Handle history-only entries: only create when UrlDocEvidencia is provided
                    if (incoming.IsHistory)
                    {
                        if (string.IsNullOrWhiteSpace(incoming.UrlDocEvidencia))
                        {
                            // nothing to do for this history item
                            continue;
                        }

                        if (!prospectId.HasValue)
                        {
                            // Cannot create history entry without a prospect linkage; skip
                            Console.WriteLine("Warning: cannot determine ProspectId to insert history customer file; skipping insert.");
                            continue;
                        }

                        // Try to get the latest existing file to copy front/back values if available
                        var latest = await _boroContext.CustomerFiles
                            .Where(cf => cf.ProspectId == prospectId.Value)
                            .OrderByDescending(cf => cf.CreateAt)
                            .FirstOrDefaultAsync(cancellationToken);

                        var newHistoryFile = new CustomerFile
                        {
                            ProspectId = prospectId.Value,
                            UrlFrontCardnumber = latest?.UrlFrontCardnumber ?? string.Empty,
                            UrlBackCardnumber = latest?.UrlBackCardnumber,
                            UrlDocEvidencia = incoming.UrlDocEvidencia,
                            CreateAt = DateTime.SpecifyKind(incoming.CreateAt == default ? DateTime.UtcNow : incoming.CreateAt, DateTimeKind.Utc),
                            UpdateAt = incoming.UpdateAt.HasValue ? DateTime.SpecifyKind(incoming.UpdateAt.Value, DateTimeKind.Utc) : null
                        };

                        _boroContext.CustomerFiles.Add(newHistoryFile);

                        continue; // process next incoming file
                    }

                    // non-history logic: update existing or add
                    CustomerFile? existingFile = null;

                    if (prospectId.HasValue)
                    {
                        existingFile = await _boroContext.CustomerFiles
                            .Where(cf => cf.ProspectId == prospectId.Value)
                            .OrderByDescending(cf => cf.CreateAt)
                            .FirstOrDefaultAsync(cancellationToken);
                    }
                    else
                    {
                        existingFile = await _boroContext.CustomerFiles
                            .Where(cf => cf.UrlFrontCardnumber == incoming.UrlFrontCardnumber
                                         || cf.UrlBackCardnumber == incoming.UrlBackCardnumber
                                         || cf.UrlDocEvidencia == incoming.UrlDocEvidencia)
                            .OrderByDescending(cf => cf.CreateAt)
                            .FirstOrDefaultAsync(cancellationToken);
                    }

                    if (existingFile != null)
                    {
                        if (!string.IsNullOrWhiteSpace(incoming.UrlFrontCardnumber))
                            existingFile.UrlFrontCardnumber = incoming.UrlFrontCardnumber;
                        if (!string.IsNullOrWhiteSpace(incoming.UrlBackCardnumber))
                            existingFile.UrlBackCardnumber = incoming.UrlBackCardnumber;
                        if (!string.IsNullOrWhiteSpace(incoming.UrlDocEvidencia))
                            existingFile.UrlDocEvidencia = incoming.UrlDocEvidencia;

                        existingFile.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                        _boroContext.CustomerFiles.Update(existingFile);
                    }
                    else if (prospectId.HasValue)
                    {
                        var newFile = new CustomerFile
                        {
                            ProspectId = prospectId.Value,
                            UrlFrontCardnumber = incoming.UrlFrontCardnumber ?? string.Empty,
                            UrlBackCardnumber = incoming.UrlBackCardnumber,
                            UrlDocEvidencia = incoming.UrlDocEvidencia,
                            CreateAt = DateTime.SpecifyKind(incoming.CreateAt == default ? DateTime.UtcNow : incoming.CreateAt, DateTimeKind.Utc),
                            UpdateAt = incoming.UpdateAt.HasValue ? DateTime.SpecifyKind(incoming.UpdateAt.Value, DateTimeKind.Utc) : null
                        };
                        _boroContext.CustomerFiles.Add(newFile);
                    }
                    else
                    {
                        Console.WriteLine("Warning: cannot determine ProspectId to link customer file; skipping insert.");
                    }
                }
            }

            await _boroContext.SaveChangesAsync(cancellationToken);
            return CommandResult.Ok("Customer info and files updated successfully.");
        }

        private static string? NormalizeEmail(string email)
        {
            var normalizedEmail = email.Trim();
            return string.IsNullOrWhiteSpace(normalizedEmail) ? null : normalizedEmail.ToLowerInvariant();
        }
    }
}
