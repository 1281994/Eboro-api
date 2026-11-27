namespace Eboro_api.Shared.BaseModels;

public class Answers
{
    public int EquivalenceScaleId { get; set; }

    public string Legend { get; set; } = null!;

    public short NumericValue { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    // Ahora Answers contiene la referencia a la pregunta (antes estaba en la tabla intermedia)
    public long MacroCriterionQuestionId { get; set; }

    public virtual Questions Question { get; set; } = null!;
}
