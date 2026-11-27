namespace Eboro_api.Shared.BaseModels;

public class Questions
{
    public long QuestionId { get; set; }
    public int ConsultedSourceId { get; set; }

    public int Number { get; set; }

    public string Question { get; set; } = null!;

    public short Level { get; set; }

    public int MacroCriterionId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public virtual ConsultedSource ConsultedSource { get; set; } = null!;

    public virtual MacroCriterion MacroCriterion { get; set; } = null!;

    // Opciones / respuestas asociadas a la pregunta
    public virtual ICollection<Answers> Answers { get; set; } = new List<Answers>();
}

