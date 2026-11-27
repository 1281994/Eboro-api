using Eboro_api.Features.Reporting.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Reporting.Services.Queries.GetCustomersApprovedByZoneQuery
{
    public class GetCustomersApprovedByZoneQueryHandler : IQueryHandler<GetCustomersApprovedByZoneQuery, CustomersApprovedByZoneResponse>
    {
        private readonly BoroContext _context;

        public GetCustomersApprovedByZoneQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CustomersApprovedByZoneResponse> Handle(GetCustomersApprovedByZoneQuery query, CancellationToken cancellationToken = default)
        {
            try
            {
                var noDates = query.StartDate == default && query.EndDate == default;

                DateTime startDate = default;
                DateTime endDate = default;

                if (!noDates)
                {
                    startDate = query.StartDate.Date;
                    endDate = query.EndDate.Date;

                    if (endDate < startDate)
                        return new CustomersApprovedByZoneResponse();
                }

                // Role names to include (normalize to upper for comparison)
                var wantedRoles = new[] { "PROMOTOR", "OFICIAL DE CREDITO" };

                // Get distinct employees that have any of the wanted roles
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
                    return new CustomersApprovedByZoneResponse();

                var employeeIds = employees.Select(e => e.EmployeeId).ToList();

                // Build UTC range [startUtc, endUtcExclusive) for comparing against timestamptz columns when dates provided
                DateTime startUtc = DateTime.MinValue;
                DateTime endUtcExclusive = DateTime.MinValue;

                if (!noDates)
                {
                    startUtc = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
                    endUtcExclusive = DateTime.SpecifyKind(endDate.AddDays(1), DateTimeKind.Utc);
                }

                // Prepare DB-side normalized ident function using Replace to remove dashes/spaces then ToUpper
                // Build base query for approved prospects
                var baseQuery = _context.Prospects.Where(p => p.Active == 1
                                                             && p.ProspectStatus != null
                                                             && (p.ProspectStatus == "APROBADO" || p.ProspectStatus == "Aprobado" || p.ProspectStatus == "APROBADO")
                                                             && p.EmployeeId != 0
                                                             && employeeIds.Contains(p.EmployeeId));

                if (!noDates)
                {
                    baseQuery = baseQuery.Where(p => p.UpdateAt >= startUtc && p.UpdateAt < endUtcExclusive);
                }

                var approvedProspectsQuery =
                    from p in baseQuery
                    join c in _context.Customers
                        on (p.IdentCardnumber.Replace("-", "").Replace(" ", "").ToUpper()) equals c.IdentCardnumber.Replace("-", "").Replace(" ", "").ToUpper()
                    select p;

                var validProspects = await approvedProspectsQuery.ToListAsync(cancellationToken);

                if (validProspects.Count == 0)
                    return new CustomersApprovedByZoneResponse();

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

                // Deduplicate prospects by normalized IdentCardnumber per employee and zone to avoid counting the same customer multiple times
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

                // Group and aggregate in-memory on deduplicated set so counts are unique per IdentCardnumber
                var aggregatesInMemory = dedupedProspects
                    .GroupBy(p => new { p.EmployeeId, p.Zone })
                    .Select(g => new
                    {
                        EmployeeId = g.Key.EmployeeId,
                        Zona = g.Key.Zone ?? "",
                        TotalClientesAprobados = g.Count(),
                        TotalMontoSolicitado = g.Sum(x => x.Amount)
                    })
                    .ToList();

                var rows = new List<CustomersApprovedByZoneRow>();

                foreach (var emp in employees.OrderBy(e => e.EmployeeName))
                {
                    var empAgg = aggregatesInMemory.Where(a => a.EmployeeId == emp.EmployeeId).ToList();
                    if (empAgg.Count == 0)
                    {
                        // include employee with zero values and empty zone
                        rows.Add(new CustomersApprovedByZoneRow
                        {
                            Empleado = emp.EmployeeName,
                            Zona = string.Empty,
                            Total_clientes_aprobados = 0,
                            Total_monto_solicitado = 0m
                        });
                    }
                    else
                    {
                        foreach (var a in empAgg.OrderBy(x => x.Zona))
                        {
                            rows.Add(new CustomersApprovedByZoneRow
                            {
                                Empleado = emp.EmployeeName,
                                Zona = a.Zona ?? string.Empty,
                                Total_clientes_aprobados = a.TotalClientesAprobados,
                                Total_monto_solicitado = a.TotalMontoSolicitado
                            });
                        }
                    }
                }

                return new CustomersApprovedByZoneResponse { Rows = rows };
            }
            catch (Exception)
            {
                return new CustomersApprovedByZoneResponse();
            }
        }
    }
}
