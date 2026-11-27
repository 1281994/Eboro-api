using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Customer.Services.Commands.TransferCustomer;

public class TransferCustomerCommandHandler : ICommandHandler<TransferCustomerCommand>
{
    private readonly BoroContext _context;
    public TransferCustomerCommandHandler(BoroContext context)
    {
        _context = context;
    }
    public async Task<CommandResult> Handle(TransferCustomerCommand command, CancellationToken cancellationToken = default)
    {
        // verify if CurrentEmployeeId and NewEmployeeId are more than 0
        if (command.CurrentEmployeeId <= 0 || command.NewEmployeeId <= 0)
            return CommandResult.Fail("Los IDs de empleado deben ser mayores que cero.");
        // Always perform a batch transfer from CurrentEmployeeId -> NewEmployeeId
        if (command.CurrentEmployeeId == command.NewEmployeeId)
            return CommandResult.Fail("El empleado actual y el nuevo son el mismo; no hay transferencias que realizar.");

        var customersToTransfer = await _context.Customers
            .Where(c => c.EmployeeId == command.CurrentEmployeeId)
            .ToListAsync(cancellationToken);

        if (customersToTransfer.Count == 0)
        {
            return CommandResult.Fail("No customers found for the current employee.");
        }

        foreach (var c in customersToTransfer)
        {
            c.EmployeeId = command.NewEmployeeId;
            c.UpdateAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
        }

        _context.Customers.UpdateRange(customersToTransfer);

        // Log the bulk transfer in employee_react
        var bulkReact = new Shared.BaseModels.EmployeeReact
        {
            EmployeeIdCurrent = command.CurrentEmployeeId,
            EmployeeIdNew = command.NewEmployeeId,
            DateReact = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
            Reason = command.Reason,
            State = 1
        };
        _context.EmployeeReacts.Add(bulkReact);

        await _context.SaveChangesAsync(cancellationToken);

        return CommandResult.Ok($"Transferred {customersToTransfer.Count} customers from employee {command.CurrentEmployeeId} to {command.NewEmployeeId}.");
    }
}