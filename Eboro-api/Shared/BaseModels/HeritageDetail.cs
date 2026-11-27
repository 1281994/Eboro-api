namespace Eboro_api.Shared.BaseModels;

public class HeritageDetail
{
    public int DetailId { get; set; }

    public int EvaluationId { get; set; }

    public int AssetId { get; set; }

    public decimal EstimatedValue { get; set; }

    public decimal AmountOwed { get; set; }

    public decimal NetAssetValue { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public HeritageEvaluation Evaluation { get; set; } = null!;

    public ListAsset ListAsset { get; set; } = null!;
}