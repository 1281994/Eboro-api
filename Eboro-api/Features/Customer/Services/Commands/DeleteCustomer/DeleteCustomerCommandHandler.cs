using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Customer.Services.Commands.DeleteCustomer
{
    public class DeleteCustomerCommandHandler : ICommandHandler<DeleteCustomerCommand>
    {
        private readonly BoroContext _context;
        public DeleteCustomerCommandHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CommandResult> Handle(DeleteCustomerCommand command, CancellationToken cancellationToken = default)
        {
            var existingCustomer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == command.CustomerId, cancellationToken);

            if (existingCustomer == null)
                return CommandResult.Fail($"Cliente con ID {command.CustomerId} no encontrado.");

            existingCustomer.Active = 0;
            existingCustomer.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
            _context.Customers.Update(existingCustomer);
            await _context.SaveChangesAsync(cancellationToken);

            return CommandResult.Ok("Cliente eliminado lógicamente (Active = 0).");
        }
    }
}
