namespace Eboro_api.Shared.BaseModels;

public class QualitativeAnalysisDetail
{
    public int QualitativeAnalysisDetailId { get; set; }

    public int QualitativeAnalysisId { get; set; }

    public long MacroCriterionQuestionId { get; set; }

    public int EquivalenceScaleId { get; set; }

    public virtual QualitativeAnalysis QualitativeAnalysis { get; set; } = null!;

    public virtual Questions Question { get; set; } = null!;

    public virtual Answers Answers { get; set; } = null!;
}
