namespace Eboro_api.Features.Login.Services.Commands.Logout
{
    public class LogoutCommand
    {
        public int UserId { get; set; }
        public required string deviceId { get; set; }
    }
}
