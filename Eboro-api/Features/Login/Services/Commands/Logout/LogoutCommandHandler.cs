using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Login.Services.Commands.Logout
{
    public class LogoutCommandHandler : ICommandHandler<LogoutCommand>
    {
        private readonly BoroContext _context;

        public LogoutCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<CommandResult> Handle(LogoutCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                UserDevice? userDevice = _context.UserDevices.FirstOrDefault(ud => ud.UserId == command.UserId && ud.DeviceId == command.deviceId);
                if (userDevice != null)
                {
                    userDevice.IsActive = false;
                    _context.UserDevices.Update(userDevice);
                    await _context.SaveChangesAsync();
                    return CommandResult.Ok("Logged out successfully.");
                }
                else
                {
                    return CommandResult.Fail("User device not found.");
                }
            }
            catch (Exception ex)
            {
                return CommandResult.Fail($"An error occurred while logging out: {ex.Message}");
            }
        }
    }
}
