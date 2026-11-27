namespace Eboro_api.Shared.BaseModels;

public class CustomerItems
{
    public int CustomerItemsId { get; set; }
    public int CustomerId { get; set; }
    public int HeritageAssetId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public virtual Customer Customer { get; set; } = null!;
    public virtual ListAsset HeritageAssets { get; set; } = null!;
}