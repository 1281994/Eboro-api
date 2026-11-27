using System.Net.WebSockets;

namespace Eboro_api.Features.Tracking.Commands.ConnectClient
{
    public record ConnectClientCommand(string Role, WebSocket Socket, string? UserId = null);
}