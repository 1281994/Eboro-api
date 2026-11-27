namespace Eboro_api.Shared.BaseModels;

public class MacroCriterion
{
    public int MacroCriterionId { get; set; }

    public string Name { get; set; } = null!;

    public string VariableType { get; set; } = null!;

    public string? Observation { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public short? EvaluationFunction { get; set; }

    public virtual ICollection<QualitativeAnalysis> QualitativeAnalyses { get; set; } = new List<QualitativeAnalysis>();

    public virtual ICollection<QuantitativeEvaluationDetail> QuantitativeEvaluationDetails { get; set; } = new List<QuantitativeEvaluationDetail>();

    // Preguntas asociadas al criterio (antes a través de la tabla intermedia)
    public virtual ICollection<Questions> Questions { get; set; } = new List<Questions>();

    public virtual ICollection<MacroCriterionWeight> MacroCriterionWeights { get; set; } = new List<MacroCriterionWeight>();
}
