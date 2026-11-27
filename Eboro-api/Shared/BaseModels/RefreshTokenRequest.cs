namespace Eboro_api.Shared.BaseModels
{
    public class RefreshTokenRequest
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required string DeviceId { get; set; }
        }
}
