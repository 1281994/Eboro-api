namespace Eboro_api.Features.Authentication.Models
{
    public class UserCredential
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string DeviceId { get; set; }
    }
}
