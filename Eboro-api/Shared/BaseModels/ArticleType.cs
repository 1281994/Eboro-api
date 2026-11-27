namespace Eboro_api.Shared.BaseModels;

public class ArticleType
{
    public int ArticleTypeId { get; set; }
    public string ItemName { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public ICollection<ListAsset> ListAssets { get; set; } = new List<ListAsset>();
}