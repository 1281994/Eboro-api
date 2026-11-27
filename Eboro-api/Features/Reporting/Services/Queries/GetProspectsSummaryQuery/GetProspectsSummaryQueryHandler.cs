using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;
using Eboro_api.Features.Reporting.Services;

namespace Eboro_api.Features.Reporting.Services.Queries.GetProspectsSummaryQuery
{
    public class GetProspectsSummaryQueryHandler : IQueryHandler<GetProspectsSummaryQuery, ProspectsSummaryResponse>
    {
        private readonly BoroContext _context;

        public GetProspectsSummaryQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<ProspectsSummaryResponse> Handle(GetProspectsSummaryQuery query, CancellationToken cancellationToken = default)
        {
            try
            {
                DateTime startDate;
                DateTime endDate;

                // If both dates are not provided (default DateTime), use the min and max UpdateAt from active prospects
                if (query.StartDate == default && query.EndDate == default)
                {
                    var activeProspects = _context.Prospects.Where(p => p.Active == 1);

                    var any = await activeProspects.AnyAsync(cancellationToken);
                    if (!any)
                        return new ProspectsSummaryResponse();

                    var minUpdate = (await activeProspects.MinAsync(p => p.UpdateAt, cancellationToken)).Date;
                    var maxUpdate = (await activeProspects.MaxAsync(p => p.UpdateAt, cancellationToken)).Date;

                    startDate = minUpdate;
                    endDate = maxUpdate;
                }
                else
                {
                    startDate = query.StartDate.Date;
                    endDate = query.EndDate.Date;
                }

                if (endDate < startDate)
                    return new ProspectsSummaryResponse();

                // number of calendar days in the inclusive range
                var totalDays = (int)((endDate - startDate).TotalDays) + 1;

                // Build UTC range [startUtc, endUtcExclusive) to compare against timestamptz columns
                var startUtc = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
                var endUtcExclusive = DateTime.SpecifyKind(endDate.AddDays(1), DateTimeKind.Utc);

                // Filter prospects active and whose UpdateAt is within the inclusive date range
                var grouped = await _context.Prospects
                    .Where(p => p.Active == 1 && p.UpdateAt >= startUtc && p.UpdateAt < endUtcExclusive)
                    .Include(p => p.Employee)
                    .GroupBy(p => p.Employee.Names)
                    .Select(g => new
                    {
                        Empleado = g.Key,
                        TotalAsignados = g.Count(),
                        TotalAprobados = g.Count(p => p.ProspectStatus == "APROBADO"),
                        TotalRechazados = g.Count(p => p.ProspectStatus == "RECHAZADO")
                    })
                    .OrderBy(x => x.Empleado)
                    .ToListAsync(cancellationToken);

                var rows = grouped.Select(g => new ProspectsSummaryRow
                {
                    Empleado = g.Empleado ?? string.Empty,
                    Total_asignados = g.TotalAsignados,
                    Total_aprobados = g.TotalAprobados,
                    Total_rechazados = g.TotalRechazados,
                    Promedio_por_dia_calendario = totalDays == 0 ? 0 : Math.Round((decimal)g.TotalAsignados / totalDays, 2)
                }).ToList();

                return new ProspectsSummaryResponse { Rows = rows };
            }
            catch (Exception)
            {
                return new ProspectsSummaryResponse();
            }
        }
    }
}
