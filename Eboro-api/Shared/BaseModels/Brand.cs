namespace Eboro_api.Shared.BaseModels;

public class Brand
{
    public int BrandId { get; set; }
    public string BrandName { get; set; } = null!;
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public ICollection<ListAsset> ListAssets { get; set; } = new List<ListAsset>();
}