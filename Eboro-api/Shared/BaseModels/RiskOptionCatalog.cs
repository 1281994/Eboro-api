namespace Eboro_api.Shared.BaseModels;

public class RiskOptionCatalog
{
    public int Id { get; set; }

    public int ParameterId { get; set; }

    public string Name { get; set; } = null!;

    public int Value { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual RiskParameterCatalog Parameter { get; set; } = null!;

    public virtual ICollection<ProspectRiskEvaluationDetail> ProspectRiskEvaluationDetails { get; set; } =
        new List<ProspectRiskEvaluationDetail>();
}