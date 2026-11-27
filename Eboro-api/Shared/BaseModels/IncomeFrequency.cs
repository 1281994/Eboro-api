namespace Eboro_api.Shared.BaseModels;

public class IncomeFrequency
{
    public int IncomeFrequencyId { get; set; }
    public string? Frequency { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public ICollection<CustomerProfile> CustomerProfiles { get; set; } = new List<CustomerProfile>();
}