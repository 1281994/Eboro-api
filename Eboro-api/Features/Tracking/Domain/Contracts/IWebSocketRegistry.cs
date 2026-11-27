using System.Net.WebSockets;

namespace Eboro_api.Features.Tracking.Domain.Contracts
{
    public interface IWebSocketRegistry
    {
        Task<bool> RegisterAsync(string role, WebSocket socket, CancellationToken ct);
        Task<WebSocket?> GetAsync(string role);
        Task<IReadOnlyDictionary<string, WebSocket>> GetAllAsync();
        // Allow removing either a specific socket (when provided) or the whole role
        Task<bool> RemoveAsync(string role, WebSocket? socket = null);
        Task<bool> SendAsync(string toRole, string message, CancellationToken ct);
        Task<int> CountAsync();
    }
}
