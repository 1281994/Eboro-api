namespace Eboro_api.Features.Customer.Models;

public class TransferCustomerDto
{
    public int FromEmployeeId { get; set; }
    public int ToEmployeeId { get; set; }
    public string Reason { get; set; } = null!;
}