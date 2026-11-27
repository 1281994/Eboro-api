
namespace Eboro_api.Shared.BaseModels;

public class Questionnaire
{
    public long QuestionnaireId { get; set; }

    public long QuestionnaireCode { get; set; }

    public short QuestionnaireType { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public virtual ICollection<QualitativeAnalysis> QualitativeAnalyses { get; set; } = new List<QualitativeAnalysis>();
}

