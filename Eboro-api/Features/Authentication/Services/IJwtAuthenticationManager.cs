using Eboro_api.Features.Authentication.Models;

namespace Eboro_api.Features.Authentication.Services
{
    public interface IJwtAuthenticationManager
    {
        Task<TokenModel?> AuthenticateAsync(string username, string password, string deviceId);
        Task<TokenModel?> RefreshAsync(string accessToken, string refreshToken, string deviceId);
    }
}
