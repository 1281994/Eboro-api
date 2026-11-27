namespace Eboro_api.Features.Login.Models
{
    public class LoginDto
    {
        public required string deviceId { get; set; }
        public required string Email { get;  set; }
        public required string Password { get;  set; }
    }
}