using System;

namespace Eboro_api.Shared.BaseModels;

public partial class QualitativeEvaluation
{
    public int QualitativeEvaluationId { get; set; }

    public int CustomerId { get; set; }

    public DateOnly EvaluationDate { get; set; }

    public short? TotalWeight { get; set; }

    public double? TotalRating { get; set; }

    public string? Assessment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<QualitativeEvaluationDetail> QualitativeEvaluationDetails { get; set; } = new List<QualitativeEvaluationDetail>();
}

