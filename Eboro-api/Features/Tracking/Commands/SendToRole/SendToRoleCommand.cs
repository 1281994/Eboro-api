namespace Eboro_api.Features.Tracking.Commands.SendToRole
{
    public record SendToRoleCommand(string ToRole, string Message, string? FromRole = null);
}
