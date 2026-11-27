using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.CreditEvaluation.Models;

public class AssignMacroCriterionQuestionOptionsDto
{
    [Required]
    [MinLength(1, ErrorMessage = "Debe incluir al menos una asignación.")]
    public List<MacroCriterionQuestionOptionAssignmentDto> Assignments { get; set; } = new();
}

public class MacroCriterionQuestionOptionAssignmentDto
{
    [Required]
    public long MacroCriterionQuestionId { get; set; }

    [Required]
    [MinLength(5, ErrorMessage = "Cada pregunta debe recibir exactamente 5 respuestas.")]
    [MaxLength(5, ErrorMessage = "Cada pregunta debe recibir exactamente 5 respuestas.")]
    public List<int> MacroCriterionQuestionOptionIds { get; set; } = new();
}
