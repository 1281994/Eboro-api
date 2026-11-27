using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAttendedByPromoter
{
    public class ProspectsAttendedByPromoterQueryHandler : IQueryHandler<ProspectsAttendedByPromoterQuery, List<ProspectsByPromoterResponse>>
    {
        private readonly BoroContext _context;

        public ProspectsAttendedByPromoterQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<ProspectsByPromoterResponse>> Handle(ProspectsAttendedByPromoterQuery query, CancellationToken cancellationToken = default)
        {
            var results = await _context.Prospects
                .Where(p => p.ProspectStatus == "Pendiente".ToUpper() && p.Active == 1 && p.Employee.Active == 1)
                .GroupBy(p => new { p.Employee.Names, p.Employee.Surname })
                .Select(g => new ProspectsByPromoterResponse
                {
                    Promotor = g.Key.Names + " " + g.Key.Surname,
                    Cantidad = g.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToListAsync(cancellationToken);

            return results;
        }
    }

    public class ProspectsByPromoterResponse
    {
        public string Promotor { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}
