using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;

namespace Eboro_api.Features.FastSearch.Services.Queries
{
    public class FastSearchQueryHandler : IQueryHandler<FastSearchQuery, FastSearchResponse>
    {
        private readonly BoroContext _context;
        public FastSearchQueryHandler(BoroContext context)
        {
            _context = context;
        }
        public Task<FastSearchResponse> Handle(FastSearchQuery query, CancellationToken cancellationToken = default)
        {
            var result = _context.Prospects
                .Where(p => p.IdentCardnumber == query.IdentCardNumber.ToUpper())
                .Select(p => new FastSearchResponse
                {
                    FullName = $"{p.Names} {p.Surname}",
                    IdentCardNumber = p.IdentCardnumber,
                    PhoneNumber = p.Phone,
                    status = p.ProspectStatus,
                    zone = p.Zone,
                    BusinessType = p.BussinesType ?? "N/A",
                    AmountRequested = p.RequestedAmount,
                    Income = p.WeekIncome
                })
                .FirstOrDefault();

            if (result == null)
            {
                return Task.FromResult(new FastSearchResponse());
            }

            return Task.FromResult(result);
        }
    }
}
