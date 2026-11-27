namespace Eboro_api.Shared.BaseModels;

public class CommerceCategory
{
    public int CommerceCategoryId { get; set; }
    public int Code { get; set; }
    public string CategoryName { get; set; } = null!;
    public string? Note { get; set; }
    public bool Status { get; set; }
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }

    public virtual ICollection<EconomicActivity> Commerces { get; set; } = new List<EconomicActivity>();
}