namespace Eboro_api.Features.Authentication.Models
{
    public class TokenModel
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required DateTime ValidUptoUtc { get; set; }
        public int EmployeeId { get; set; }
        public int Userid { get; set; }
    }
}
