namespace Eboro_api.Features.Authentication.Models
{
    public class UserLoginData
    {
        public required string Username { get; set; }
        public required string RefreshToken { get; set; }
        public required DateTime ValidUptoUtc { get; set; }

    }
}
