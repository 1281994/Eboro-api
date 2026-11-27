namespace Eboro_api.Shared.BaseModels;

public class SourceIncome
{
    public int SourceIncomeId { get; set; }
    public string SecondarySource { get; set; }
    public decimal MonthlyIncome { get; set; }
    public decimal OtherIncomes { get; set; }
    public decimal TotalIncome { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public int CustomerProfileId { get; set; }
    public CustomerProfile CustomerProfile { get; set; }
}