namespace Eboro_api.Shared.BaseModels;

public class TransactionProfile
{
    public int TransactionProfileId { get; set; }
    public decimal AverageSales { get; set; }
    public short OperationType { get; set; }
    public int CustomerProfileId { get; set; }
    public CustomerProfile CustomerProfile { get; set; }
}