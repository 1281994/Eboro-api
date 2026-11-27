using Eboro_api.Features.Reporting.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Reporting.Services.Queries.GetProspectsRejectedByZoneQuery
{
    public class GetProspectsRejectedByZoneQueryHandler : IQueryHandler<GetProspectsRejectedByZoneQuery, CustomersRejectedByZoneResponse>
    {
        private readonly BoroContext _context;

        public GetProspectsRejectedByZoneQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CustomersRejectedByZoneResponse> Handle(GetProspectsRejectedByZoneQuery query, CancellationToken cancellationToken = default)
        {
            try
            {
                var startDate = query.StartDate.Date;
                var endDate = query.EndDate.Date;

                if (endDate < startDate && !(query.StartDate == default && query.EndDate == default))
                    return new CustomersRejectedByZoneResponse();

                var wantedRoles = new[] { "PROMOTOR", "OFICIAL DE CREDITO" };

                var employees = await _context.UserRoles
                    .Where(ur => wantedRoles.Contains(ur.Rol.Name.ToUpper()))
                    .Select(ur => new
                    {
                        EmployeeId = ur.User.Employee.EmployeeId,
                        EmployeeName = (ur.User.Employee.Names + " " + ur.User.Employee.Surname).Trim()
                    })
                    .Distinct()
                    .ToListAsync(cancellationToken);

                if (employees.Count == 0)
                    return new CustomersRejectedByZoneResponse();

                var employeeIds = employees.Select(e => e.EmployeeId).ToList();

                var noDates = query.StartDate == default && query.EndDate == default;

                DateTime startUtc = DateTime.MinValue;
                DateTime endUtcExclusive = DateTime.MinValue;

                if (!noDates)
                {
                    startUtc = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
                    endUtcExclusive = DateTime.SpecifyKind(endDate.AddDays(1), DateTimeKind.Utc);
                }

                // Build base query for rejected prospects
                var baseQuery = _context.Prospects.Where(p => p.Active == 1
                                                             && p.ProspectStatus != null
                                                             && (p.ProspectStatus == "RECHAZADO")
                                                             && p.EmployeeId != 0
                                                             && employeeIds.Contains(p.EmployeeId));

                if (!noDates)
                {
                    baseQuery = baseQuery.Where(p => p.UpdateAt >= startUtc && p.UpdateAt < endUtcExclusive);
                }

                // Left join with customers to ensure rejected prospects were NOT converted to customers
                var rejectedProspectsQuery =
                    from p in baseQuery
                    join c in _context.Customers
                        on (p.IdentCardnumber.Replace("-", "").Replace(" ", "").ToUpper()) equals (c.IdentCardnumber.Replace("-", "").Replace(" ", "").ToUpper()) into cj
                    from c in cj.DefaultIfEmpty()
                    where c == null
                    select p;

                var validProspects = await rejectedProspectsQuery.ToListAsync(cancellationToken);

                // Get distinct zones for these employees so we can show zones even when there are no rejected prospects
                var zonesForEmployees = await _context.Prospects
                    .Where(p => employeeIds.Contains(p.EmployeeId))
                    .Select(p => (p.Zone ?? string.Empty))
                    .Distinct()
                    .ToListAsync(cancellationToken);

                if (zonesForEmployees == null || zonesForEmployees.Count == 0)
                {
                    zonesForEmployees = new List<string> { string.Empty };
                }

                if (validProspects.Count == 0)
                {
                    var rowsEmpty = new List<CustomersRejectedByZoneRow>();

                    foreach (var emp in employees.OrderBy(e => e.EmployeeName))
                    {
                        foreach (var z in zonesForEmployees.OrderBy(z => z))
                        {
                            rowsEmpty.Add(new CustomersRejectedByZoneRow
                            {
                                Empleado = emp.EmployeeName,
                                Zona = z ?? string.Empty,
                                Total_clientes_rechazados = 0,
                                Total_monto_solicitado = 0m
                            });
                        }
                    }

                    return new CustomersRejectedByZoneResponse { Rows = rowsEmpty };
                }

                // Determine totalDays: if no dates were provided, use min/max UpdateAt from the resulting records
                int totalDays;
                if (noDates)
                {
                    var minUpdate = validProspects.Min(p => p.UpdateAt).Date;
                    var maxUpdate = validProspects.Max(p => p.UpdateAt).Date;
                    totalDays = (int)((maxUpdate - minUpdate).TotalDays) + 1;
                }
                else
                {
                    totalDays = (int)((endDate - startDate).TotalDays) + 1;
                }

                // Deduplicate rejected prospects by normalized IdentCardnumber per employee and zone, keeping the row with the highest Amount
                var dedupedProspects = validProspects
                    .Select(p => new
                    {
                        p.EmployeeId,
                        Zone = p.Zone ?? string.Empty,
                        NormalizedIdent = (p.IdentCardnumber ?? string.Empty).Replace("-", "").Replace(" ", "").ToUpper(),
                        Amount = p.RequestedAmount
                    })
                    .GroupBy(x => new { x.EmployeeId, x.Zone, x.NormalizedIdent })
                    .Select(g => g.OrderByDescending(x => x.Amount).First())
                    .ToList();

                // Aggregates are computed in-memory from the deduplicated set
                var aggregatesInMemory = dedupedProspects
                    .GroupBy(p => new { p.EmployeeId, p.Zone })
                    .Select(g => new
                    {
                        EmployeeId = g.Key.EmployeeId,
                        Zona = g.Key.Zone ?? string.Empty,
                        TotalClientesRechazados = g.Count(),
                        TotalMontoSolicitado = g.Sum(x => x.Amount)
                    })
                    .ToList();

                var rows = new List<CustomersRejectedByZoneRow>();

                foreach (var emp in employees.OrderBy(e => e.EmployeeName))
                {
                    var empAgg = aggregatesInMemory.Where(a => a.EmployeeId == emp.EmployeeId).ToList();
                    if (empAgg.Count == 0)
                    {
                        rows.Add(new CustomersRejectedByZoneRow
                        {
                            Empleado = emp.EmployeeName,
                            Zona = string.Empty,
                            Total_clientes_rechazados = 0,
                            Total_monto_solicitado = 0m
                        });
                    }
                    else
                    {
                        foreach (var a in empAgg.OrderBy(x => x.Zona))
                        {
                            rows.Add(new CustomersRejectedByZoneRow
                            {
                                Empleado = emp.EmployeeName,
                                Zona = a.Zona ?? string.Empty,
                                Total_clientes_rechazados = a.TotalClientesRechazados,
                                Total_monto_solicitado = a.TotalMontoSolicitado
                            });
                        }
                    }
                }

                return new CustomersRejectedByZoneResponse { Rows = rows };
            }
            catch (Exception)
            {
                return new CustomersRejectedByZoneResponse();
            }
        }
    }
}
