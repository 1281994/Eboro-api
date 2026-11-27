using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Shared.Abstractions;

namespace Eboro_api.Features.Tracking.Application.Queries.GetConnectedClients
{
    public class GetConnectedClientsQueryHandler
        : IQueryHandler<GetConnectedClientsQuery, IReadOnlyCollection<string>>
    {
        private readonly IWebSocketRegistry _registry;

        public GetConnectedClientsQueryHandler(IWebSocketRegistry registry)
        {
            _registry = registry;
        }

        public async Task<IReadOnlyCollection<string>> Handle(GetConnectedClientsQuery query, CancellationToken cancellationToken = default)
        {
            var dict = await _registry.GetAllAsync();
            return dict.Keys.ToArray();
        }
    }
}