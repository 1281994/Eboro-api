namespace Eboro_api.Shared.BaseModels;

public class ListAsset
{
    public int AssetId { get; set; }

    public int BrandId { get; set; }

    public int ArticleTypeId { get; set; }

    public string Code { get; set; } = null!;

    public string? Model { get; set; }

    public string? SerialNumber { get; set; }

    public string Color { get; set; }

    public string ItemConditions { get; set; }

    public decimal PurchasePrice { get; set; }

    public bool Availability { get; set; }

    public string Observation { get; set; }

    public string ItemEvidenceUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public Brand Brand { get; set; } = null!;

    public virtual ICollection<CustomerItems> CustomerItems { get; set; } = new List<CustomerItems>();

    public ICollection<HeritageDetail> HeritageDetails { get; set; } = new List<HeritageDetail>();

    public ICollection<Warranty> Warranties { get; set; } = new List<Warranty>();

    public ArticleType ArticleType { get; set; } = null!;
}