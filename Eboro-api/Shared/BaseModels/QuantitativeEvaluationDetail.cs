namespace Eboro_api.Shared.BaseModels;

public class QuantitativeEvaluationDetail
{
    public int QuantitativeEvaluationDetailId { get; set; }

    public int QuantitativeEvaluationId { get; set; }

    public int MacroCriterionId { get; set; }

    public decimal ReceivedValue { get; set; }


    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual QuantitativeEvaluation QuantitativeEvaluation { get; set; } = null!;

    public virtual MacroCriterion MacroCriterion { get; set; } = null!;
}

