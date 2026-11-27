namespace Eboro_api.Shared.BaseModels;

public class Area
{
    public int AreaId { get; set; }

    public short AreaCode { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateAt { get; set; }

    public bool Status { get; set; }

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}