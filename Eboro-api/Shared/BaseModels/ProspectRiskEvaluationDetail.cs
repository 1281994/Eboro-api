namespace Eboro_api.Shared.BaseModels;

public class ProspectRiskEvaluationDetail
{
    public int Id { get; set; }

    public int EvaluationId { get; set; }

    public int ParameterId { get; set; }

    public int OptionId { get; set; }

    public int Score { get; set; }

    public virtual ProspectRiskEvaluation Evaluation { get; set; } = null!;

    public virtual RiskParameterCatalog Parameter { get; set; } = null!;

    public virtual RiskOptionCatalog Option { get; set; } = null!;
}
