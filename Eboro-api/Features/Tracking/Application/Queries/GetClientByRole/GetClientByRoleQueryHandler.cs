using System.Net.WebSockets;
using Eboro_api.Features.Tracking.Domain.Contracts;
using Eboro_api.Shared.Abstractions;

namespace Eboro_api.Features.Tracking.Application.Queries.GetClientByRole
{
    public class GetClientByRoleQueryHandler : IQueryHandler<GetClientByRoleQuery, bool>
    {
        private readonly IWebSocketRegistry _registry;

        public GetClientByRoleQueryHandler(IWebSocketRegistry registry)
        {
            _registry = registry;
        }

        public async Task<bool> Handle(GetClientByRoleQuery query, CancellationToken cancellationToken = default)
        {
            var ws = await _registry.GetAsync(query.Role);
            return ws != null && ws.State == WebSocketState.Open;
        }
    }
}
