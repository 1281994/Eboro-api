namespace Eboro_api.Shared.BaseModels;

public class Branch
{
    public int BranchId { get; set; }

    public int AreaId { get; set; }

    public string Code { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Address { get; set; } = null!;

    public DateTime OpeningDate { get; set; }

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateAt { get; set; }

    public bool Status { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}