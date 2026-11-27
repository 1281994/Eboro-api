namespace Eboro_api.Shared.BaseModels;

public class RiskLevelCatalog
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int MinimumScore { get; set; }

    public int MaximumScore { get; set; }

    public string? DueDiligenceType { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual ICollection<ProspectRiskEvaluation> ProspectRiskEvaluations { get; set; } = new List<ProspectRiskEvaluation>();
}
