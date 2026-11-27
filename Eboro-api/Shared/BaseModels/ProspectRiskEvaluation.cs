namespace Eboro_api.Shared.BaseModels;

public class ProspectRiskEvaluation
{
    public int Id { get; set; }

    public int ProspectId { get; set; }

    public DateTime EvaluationDate { get; set; }

    public int TotalScore { get; set; }

    public int RiskLevelId { get; set; }

    public string? Observations { get; set; }

    public int? RegisteredByEmployeeId { get; set; }

    public DateTime RegisteredAt { get; set; }

    public virtual Employee? RegisteredByEmployee { get; set; }

    public virtual Prospect Prospect { get; set; } = null!;

    public virtual RiskLevelCatalog RiskLevel { get; set; } = null!;

    public virtual ICollection<ProspectRiskEvaluationDetail> Details { get; set; } = new List<ProspectRiskEvaluationDetail>();
}
