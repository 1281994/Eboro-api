using Eboro_api.Features.Customer.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Customer.Services.Queries.GetByEmployee
{
    public class GetCustomerByEmployeeQueryHandler : IQueryHandler<GetCustomerByEmployeeQuery, CustomersByEmployeeResponse>
    {
        private readonly BoroContext _context;

        public GetCustomerByEmployeeQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CustomersByEmployeeResponse> Handle(GetCustomerByEmployeeQuery query, CancellationToken cancellationToken = default)
        {
            if (query.PageNumber <= 0 || query.PageSize <= 0)
            {
                throw new ArgumentException("Page number and page size must be greater than zero.");
            }

            // Obtener el rol del empleado
            var employeeRole = await _context.UserRoles
                .Where(ur => ur.User.Employee.EmployeeId == query.EmployeeId)
                .Include(ur => ur.Rol)
                .Select(ur => ur.Rol.Name)
                .FirstOrDefaultAsync(cancellationToken);

            // Roles con acceso a todos los clientes
            var privilegedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "GERENTE",
                "SUPERVISOR",
                "ANALISTA DE RIESGO",
                "ADMINISTRADOR",
                "SOPORTE",
                "PROMOTOR"
            };

            var hasFullAccess = !string.IsNullOrEmpty(employeeRole) && privilegedRoles.Contains(employeeRole);

            // Construir la consulta base (SIN JOIN a Prospects)
            var customerQuery = _context.Customers
                .Include(c => c.Employee)
                .Include(c => c.Branch)
                .Include(c => c.Area)
                .Include(c => c.MaritalStatus)
                .Include(c => c.CustomerClassification)
                .Where(c => c.Active == 1)
                .AsQueryable();

            // Si el empleado NO tiene acceso completo, filtrar por su EmployeeId
            if (!hasFullAccess)
            {
                customerQuery = customerQuery.Where(c => c.EmployeeId == query.EmployeeId);
            }

            var filter = query.Filter?.Trim();
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var tokens = filter
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                foreach (var token in tokens)
                {
                    var like = $"%{token}%";
                    customerQuery = customerQuery.Where(c =>
                        (c.IdentCardnumber != null && EF.Functions.ILike(c.IdentCardnumber, like)) ||
                        (c.PhoneNumbers != null && c.PhoneNumbers.Any(phone => EF.Functions.ILike(phone, like))) ||
                        EF.Functions.ILike((c.Employee.Names + " " + c.Employee.Surname).Trim(), like) ||
                        EF.Functions.ILike(c.Names, like) ||
                        EF.Functions.ILike((c.Names + " " + c.Surnames).Trim(), like) ||
                        EF.Functions.ILike(c.Surnames, like) ||
                        (c.Email != null && EF.Functions.ILike(c.Email, like)) ||
                        EF.Functions.ILike(c.Address, like)
                    );
                }
            }

            if (!string.IsNullOrWhiteSpace(query.Address))
            {
                var like = $"%{query.Address.Trim()}%";
                customerQuery = customerQuery.Where(c => EF.Functions.ILike(c.Address, like));
            }

            if (!string.IsNullOrWhiteSpace(query.Zone))
            {
                var like = $"%{query.Zone.Trim()}%";
                // Filter based on related Prospect's Zone via IdentCardnumber
                customerQuery = customerQuery.Where(c => _context.Prospects.Any(p => p.IdentCardnumber == c.IdentCardnumber && EF.Functions.ILike(p.Zone, like)));
            }

            if (!string.IsNullOrWhiteSpace(query.PhoneNumber))
            {
                var like = $"%{query.PhoneNumber.Trim()}%";
                customerQuery = customerQuery.Where(c => c.PhoneNumbers != null && c.PhoneNumbers.Any(phone => EF.Functions.ILike(phone, like)));
            }

            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                var like = $"%{query.Name.Trim()}%";
                customerQuery = customerQuery.Where(c =>
                    EF.Functions.ILike(c.Names, like) ||
                    EF.Functions.ILike(c.Surnames, like) ||
                    EF.Functions.ILike((c.Names + " " + c.Surnames).Trim(), like)
                );
            }

            // Aplicar ordenamiento
            var orderedQuery = customerQuery.OrderByDescending(c => c.CustomerId);

            var totalCustomers = await orderedQuery.CountAsync(cancellationToken);

            // Ejecutar la paginación
            var customersRaw = await orderedQuery
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            // Obtener Zones (Lógica antigua: consulta separada)
            var idents = customersRaw
                .Select(c => c.IdentCardnumber)
                .Where(ic => ic != null)
                .Distinct()
                .ToList();

            var zonesByIdent = await _context.Prospects
                .Where(p => idents.Contains(p.IdentCardnumber))
                .Select(p => new { p.IdentCardnumber, p.Zone })
                .ToListAsync(cancellationToken);

            var zonesMap = zonesByIdent
                .GroupBy(x => x.IdentCardnumber)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Zone).FirstOrDefault());

            var customerIds = customersRaw
                .Select(c => c.CustomerId)
                .ToList();

            var customerIdsWithActiveProfile = await _context.CustomerProfiles
                .Where(cp => cp.Status && customerIds.Contains(cp.CustomerId))
                .Select(cp => cp.CustomerId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var customerProfileMap = customerIdsWithActiveProfile.ToHashSet();

            // Obtener Archivos (Lógica optimizada mantenida o simplificada, pero basada en idents de memoria)
             var customerFilesRaw = await _context.CustomerFiles
                .Join(_context.Prospects,
                    cf => cf.ProspectId,
                    p => p.ProspectId,
                    (cf, p) => new { cf, p })
                .Where(x => idents.Contains(x.p.IdentCardnumber))
                .Select(x => new 
                { 
                    IdentCardnumber = x.p.IdentCardnumber,
                    File = x.cf 
                })
                .ToListAsync(cancellationToken);

            var filesByIdent = customerFilesRaw
                .GroupBy(x => x.IdentCardnumber)
                .ToDictionary(g => g.Key, g => g.Select(x => new CustomerFileDto
                {
                    IdentCardnumber = x.IdentCardnumber ?? "N/A",
                    UrlFrontCardnumber = x.File.UrlFrontCardnumber,
                    UrlBackCardnumber = x.File.UrlBackCardnumber,
                    UrlDocEvidencia = x.File.UrlDocEvidencia,
                    CreateAt = x.File.CreateAt,
                    UpdateAt = x.File.UpdateAt
                }).ToList());

            // Obtener RequestedAmount por ident en una sola consulta (evita N+1)
            var amountsByIdent = await _context.Prospects
                .AsNoTracking()
                .Where(p => idents.Contains(p.IdentCardnumber))
                .GroupBy(p => p.IdentCardnumber)
                .Select(g => new { Ident = g.Key, RequestedAmount = g.Select(p => p.RequestedAmount).FirstOrDefault() })
                .ToListAsync(cancellationToken);

            var amountsMap = amountsByIdent
                .Where(x => x.Ident != null)
                .ToDictionary(x => x.Ident!, x => x.RequestedAmount);

            // Mapear respuesta final
            var customers = customersRaw.Select(c => new CustomerInfoResponse
            {
                CustomerId = c.CustomerId,
                EmployeeId = c.EmployeeId,
                isPicAlreadyRegistered = customerProfileMap.Contains(c.CustomerId),
                EmployeeName = $"{c.Employee.Names} {c.Employee.Surname}",
                BranchId = c.BranchId,
                BranchName = c.Branch?.BranchName ?? "PENDIENTE",
                AreaId = c.AreaId,
                AreaName = c.Area?.Name ?? "PENDIENTE",
                MaritalStatusId = c.MaritalStatusId,
                MaritalStatusName = c.MaritalStatus?.Description ?? "PENDIENTE",
                CustomerClassificationId = c.CustomerClassificationId,
                CustomerClassificationName = c.CustomerClassification?.CustomerType ?? "PENDIENTE",
                IdentCardnumber = c.IdentCardnumber ?? "N/A",
                DocumentType = c.DocumentType,
                IssueDate = c.IssueDate,
                ExpirationDate = c.ExpirationDate,
                Names = c.Names,
                Surnames = c.Surnames,
                Email = c.Email,
                Nationality = c.Nationality,
                AmountRequested = (c.IdentCardnumber != null && amountsMap.TryGetValue(c.IdentCardnumber, out var requestedAmount)) ? requestedAmount : 0m,
                BirthDate = c.BirthDate,
                Age = c.Age,
                Profession = c.Profession,
                PersonType = c.PersonType,
                Address = c.Address,
                Neighborhood = c.Neighborhood,
                Latitude = c.Latitude,
                Longitude = c.Longitude,
                Zone = (c.IdentCardnumber != null && zonesMap.TryGetValue(c.IdentCardnumber, out var z)) ? z : null,
                PhoneNumbers = c.PhoneNumbers,
                CreatedAt = c.CreatedAt,
                UpdateAt = c.UpdateAt,
                Active = c.Active,
                CustomerFiles = (c.IdentCardnumber != null && filesByIdent.ContainsKey(c.IdentCardnumber)) 
                                ? filesByIdent[c.IdentCardnumber] 
                                : new List<CustomerFileDto>()
            }).ToList();

            var totalPages = (int)Math.Ceiling(totalCustomers / (double)query.PageSize);

            return new CustomersByEmployeeResponse
            {
                TotalCustomers = totalCustomers,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalPages = totalPages,
                Customers = customers
            };
        }
    }
}
