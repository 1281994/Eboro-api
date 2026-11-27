using Eboro_api.Features.DashboardWeb.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsApprovedVsRejected
{
    public class ProspectsApprovedVsRejectedQueryHandler : IQueryHandler<ProspectsApprovedVsRejectedQuery, Responses>
    {
        private readonly BoroContext _context;
        public ProspectsApprovedVsRejectedQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<Responses> Handle(ProspectsApprovedVsRejectedQuery query, CancellationToken cancellationToken = default)
        {
            var aprobados = await _context.Prospects.CountAsync(p => p.ProspectStatus == "Aprobado".ToUpper(), cancellationToken);
            var rechazados = await _context.Prospects.CountAsync(p => p.ProspectStatus == "Rechazado".ToUpper(), cancellationToken);

            return new Responses
            {
                Aprobados = aprobados,
                Rechazados = rechazados
            };
        }
    }
}
