namespace Eboro_api.Shared.BaseModels;

public class HeritageEvaluation
{
    public int HeritageEvaluationId { get; set; }

    public long EvaluationNumber { get; set; }

    public DateTime EvaluationDate { get; set; }

    public string? Observation { get; set; }

    public decimal TotalAssets { get; set; }

    public decimal TotalLiabilities { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public ICollection<HeritageDetail> HeritageDetails { get; set; } = new List<HeritageDetail>();
}