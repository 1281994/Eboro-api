namespace Eboro_api.Shared.BaseModels;

public class QualitativeAnalysis
{
    public int QualitativeAnalysisId { get; set; }

    public int MacroCriterionId { get; set; }

    public long QuestionnaireId { get; set; }

    public string AnalysisCode { get; set; } = null!;

    public DateOnly AnalysisDate { get; set; }

    public double PercentageWeight { get; set; }

    public double AverageScore { get; set; }

    public bool Status { get; set; }

    public virtual MacroCriterion MacroCriterion { get; set; } = null!;

    public virtual Questionnaire Questionnaire { get; set; } = null!;

    public virtual ICollection<QualitativeEvaluationDetail> QualitativeEvaluationDetails { get; set; } = new List<QualitativeEvaluationDetail>();

    public virtual ICollection<QualitativeAnalysisDetail> QualitativeAnalysisDetails { get; set; } = new List<QualitativeAnalysisDetail>();
}

