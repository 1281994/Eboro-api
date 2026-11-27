using Eboro_api.Features.Authentication.Services;
using Eboro_api.Features.Login.Models;
using Eboro_api.Features.Login.Services.Commands.Logout;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.Login.Controllers
{
    /// <summary>
    /// Handles login and logout flows for API clients.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController: ControllerBase
    {
        private readonly IJwtAuthenticationManager _jwtManager;
        private readonly ICommandHandler<LogoutCommand> _logoutCommandHandler;

        public LoginController(
            IJwtAuthenticationManager jwtManager,
            ICommandHandler<LogoutCommand> logoutCommandHandler
            )
        {
            _jwtManager = jwtManager;
            _logoutCommandHandler = logoutCommandHandler;
        }

        /// <summary>
        /// Authenticates the user credentials and issues tokens.
        /// </summary>
        /// <param name="request">Login payload.</param>
        /// <response code="200">Authentication succeeded and tokens returned.</response>
        /// <response code="401">If the credentials are invalid.</response>
        [HttpPost()]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Login", Description = "Authenticates a user and returns JWT plus refresh tokens.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto request)
        {
            // Authenticate the user
            var token = await _jwtManager.AuthenticateAsync(request.Email, request.Password, request.deviceId);

            if (token == null)
            {
                return Unauthorized();
            }

            return Ok(token);
        }

        /// <summary>
        /// Revokes refresh tokens for the specified user/device pair.
        /// </summary>
        /// <param name="userId">User identifier.</param>
        /// <param name="deviceId">Device identifier whose session should be revoked.</param>
        /// <response code="200">Logout completed successfully.</response>
        /// <response code="400">If the payload is invalid or revocation fails.</response>
        [Authorize]
        [AllowAnonymous]
        [HttpPost("logout/{userId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Logout", Description = "Revokes the active session for a given user/device.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> LogoutAsync(int userId, [FromBody] string deviceId)
        {
            try
            {
                if (userId == 0 || deviceId == null)
                {
                    return BadRequest(new { message = "Required fields." });
                }
                var command = new LogoutCommand
                {
                    UserId = userId,
                    deviceId = deviceId
                };
                var result = await _logoutCommandHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Logged out successfully." });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"An error occurred while logging out: {ex.Message}" });
            }

        }

    }
}
