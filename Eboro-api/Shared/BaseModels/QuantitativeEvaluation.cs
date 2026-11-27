namespace Eboro_api.Shared.BaseModels;

public class QuantitativeEvaluation
{
    public int QuantitativeEvaluationId { get; set; }

    public int CustomerId { get; set; }

    public DateOnly EvaluationDate { get; set; }

    public decimal TotalPositive { get; set; }

    public decimal TotalNegative { get; set; }

    public decimal NetCashFlow { get; set; }

    public decimal PaymentCapacity { get; set; }

    public string? AnalystAssessment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<QuantitativeEvaluationDetail> QuantitativeEvaluationDetails { get; set; } = new List<QuantitativeEvaluationDetail>();
}

