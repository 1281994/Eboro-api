namespace Eboro_api.Features.Login.Models
{
    public class saveDeviceTokenDto
    {
        public int UserId { get; set; }
        public required string DeviceId { get; set; }
        public required string Token { get; set; }
    }
}
