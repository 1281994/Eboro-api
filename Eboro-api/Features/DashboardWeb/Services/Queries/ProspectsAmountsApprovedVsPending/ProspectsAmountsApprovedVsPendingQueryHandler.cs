using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Eboro_api.Features.DashboardWeb.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAmountsApprovedVsPending
{
    public class ProspectsAmountsApprovedVsPendingQueryHandler : IQueryHandler<ProspectsAmountsApprovedVsPendingQuery, ProspectsAmountsResponse>
    {
        private readonly BoroContext _context;

        public ProspectsAmountsApprovedVsPendingQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<ProspectsAmountsResponse> Handle(ProspectsAmountsApprovedVsPendingQuery query, CancellationToken cancellationToken = default)
        {
            var baseQuery = _context.Prospects
                .Where(p => p.Active == 1 && (p.ProspectStatus == "Aprobado".ToUpper() || p.ProspectStatus == "Pendiente".ToUpper()));

            var desembolsosAprobados = await baseQuery
                .Where(p => p.ProspectStatus == "Aprobado".ToUpper())
                .SumAsync(p => p.RequestedAmount, cancellationToken);

            var desembolsosPendientes = await baseQuery
                .Where(p => p.ProspectStatus == "Pendiente".ToUpper())
                .SumAsync(p => p.RequestedAmount, cancellationToken);

            return new ProspectsAmountsResponse
            {
                DesembolsosAprobados = desembolsosAprobados,
                DesembolsosPendientes = desembolsosPendientes
            };
        }
    }
}
