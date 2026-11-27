using System;

namespace Eboro_api.Features.Tracking.Domain.Contracts
{
    /// <summary>
    /// Lightweight metadata describing a connected WebSocket client.
    /// </summary>
    public record ConnectedClientSnapshot(string ConnectionId, string Role, string? UserId, DateTime ConnectedAtUtc);
}
