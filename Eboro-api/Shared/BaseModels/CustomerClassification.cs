namespace Eboro_api.Shared.BaseModels;

public class CustomerClassification
{
    public int CustomerClassificationId { get; set; }

    public string CustomerType { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}