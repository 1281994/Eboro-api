using Eboro_api.Features.Authentication.Models;
using Eboro_api.Features.Authentication.Services;
using Eboro_api.Shared.BaseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.Authentication.Controllers
{
    /// <summary>
    /// Provides authentication endpoints such as token refresh.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticateController : Controller
    {
        private readonly IJwtAuthenticationManager _jwtAuthenticationManager;

        public AuthenticateController(IJwtAuthenticationManager jwtAuthenticationManager)
        {
            _jwtAuthenticationManager = jwtAuthenticationManager;
        }

        /// <summary>
        /// Refreshes an access token using the provided refresh token and device information.
        /// </summary>
        /// <param name="request">Payload containing the current access token, refresh token, and device id.</param>
        /// <returns>Newly issued access and refresh tokens.</returns>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Refresh access token", Description = "Issues a new JWT pair when the provided refresh token is valid.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshAsync([FromBody] RefreshTokenRequest request)
        {
            var token = await _jwtAuthenticationManager.RefreshAsync(request.AccessToken, request.RefreshToken, request.DeviceId);
            if (token == null)
            {
                return Unauthorized();
            }
            else
            {
                if (token.AccessToken == request.AccessToken)
                {
                    return BadRequest("Token is still valid, no need to refresh.");
                }
                else
                {
                    return Ok(token);
                }
            }
        }
    }
}
