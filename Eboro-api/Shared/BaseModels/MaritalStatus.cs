namespace Eboro_api.Shared.BaseModels;

public class MaritalStatus
{
    public int MaritalStatusId { get; set; }

    public string Description { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}