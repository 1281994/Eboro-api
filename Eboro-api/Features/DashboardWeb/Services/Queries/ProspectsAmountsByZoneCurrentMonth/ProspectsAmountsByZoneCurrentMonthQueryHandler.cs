using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Eboro_api.Features.DashboardWeb.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAmountsByZoneCurrentMonth
{
    public class ProspectsAmountsByZoneCurrentMonthQueryHandler : IQueryHandler<ProspectsAmountsByZoneCurrentMonthQuery, List<ProspectsAmountsByZoneResponse>>
    {
        private readonly BoroContext _context;

        public ProspectsAmountsByZoneCurrentMonthQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<ProspectsAmountsByZoneResponse>> Handle(ProspectsAmountsByZoneCurrentMonthQuery query, CancellationToken cancellationToken = default)
        {
            var nowUtc = DateTime.UtcNow;
            var startOfMonth = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var startOfNextMonth = startOfMonth.AddMonths(1);

            var results = await _context.Prospects
                .Where(p => p.ProspectStatus == "Aprobado".ToUpper()
                            && p.Active == 1
                            && p.DateVisit >= startOfMonth
                            && p.DateVisit < startOfNextMonth)
                .GroupBy(p => p.Zone)
                .Select(g => new ProspectsAmountsByZoneResponse
                {
                    Zone = g.Key,
                    TotalAmount = g.Sum(p => p.RequestedAmount)
                })
                .OrderByDescending(x => x.TotalAmount)
                .Take(10)
                .ToListAsync(cancellationToken);

            return results;
        }
    }
}
