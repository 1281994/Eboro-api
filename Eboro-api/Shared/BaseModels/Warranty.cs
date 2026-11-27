namespace Eboro_api.Shared.BaseModels;

public class Warranty
{
    public int WarrantiesId { get; set; }

    public int AssetId { get; set; }

    public string GuaranteeType { get; set; } = null!;

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public virtual ListAsset Asset { get; set; } = null!;
}