namespace Eboro_api.Shared.BaseModels;

public class QualitativeEvaluationDetail
{
    public long QualitativeEvaluationDetailId { get; set; }

    public int QualitativeEvaluationId { get; set; }

    public int QualitativeAnalysisId { get; set; }

    public double Rating { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public virtual QualitativeEvaluation QualitativeEvaluation { get; set; } = null!;

    public virtual QualitativeAnalysis QualitativeAnalysis { get; set; } = null!;
}

