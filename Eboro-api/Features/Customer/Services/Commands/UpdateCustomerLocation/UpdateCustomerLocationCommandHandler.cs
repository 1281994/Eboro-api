using Eboro_api.Features.Customer.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;

namespace Eboro_api.Features.Customer.Services.Commands.UpdateCustomerLocation
{
    public class UpdateCustomerLocationCommandHandler : ICommandHandler<UpdateCustomerLocationCommand>
    {
        private readonly BoroContext _context;

        public UpdateCustomerLocationCommandHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CommandResult> Handle(UpdateCustomerLocationCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(command.CustomerId);
                if (customer == null)
                {
                    return CommandResult.Fail("Customer not found");
                }
                customer.Latitude = command.Latitude;
                customer.Longitude = command.Longitude;
                customer.UpdateAt = DateTime.SpecifyKind(command.UpdateAt, DateTimeKind.Utc);
                await _context.SaveChangesAsync();
                return CommandResult.Ok("Customer location updated successfully");
            }
            catch (Exception ex)
            {
                return CommandResult.Fail($"An error ocurred while updating customer location: {ex.Message}");
            }
        }
    }
}
