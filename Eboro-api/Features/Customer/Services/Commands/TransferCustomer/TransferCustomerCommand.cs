namespace Eboro_api.Features.Customer.Services.Commands.TransferCustomer;

public class TransferCustomerCommand
{
    public int CurrentEmployeeId { get; set; }
    public int NewEmployeeId { get; set; }
    public string Reason { get; set; } = null!;
}