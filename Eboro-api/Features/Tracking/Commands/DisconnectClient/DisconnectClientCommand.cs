using System.Net.WebSockets;

namespace Eboro_api.Features.Tracking.Commands.DisconnectClient
{
    // Added optional UserId to allow notifying which user disconnected
    public record DisconnectClientCommand(string Role, WebSocket? Socket = null, string? UserId = null);
}
