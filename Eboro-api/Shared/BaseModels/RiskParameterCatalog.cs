namespace Eboro_api.Shared.BaseModels;

public class RiskParameterCatalog
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<RiskOptionCatalog> Options { get; set; } = new List<RiskOptionCatalog>();

    public virtual ICollection<ProspectRiskEvaluationDetail> ProspectRiskEvaluationDetails { get; set; } = new List<ProspectRiskEvaluationDetail>();
}
