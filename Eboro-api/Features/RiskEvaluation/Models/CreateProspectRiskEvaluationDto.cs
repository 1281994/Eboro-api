using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.RiskEvaluation.Models
{
    public class CreateProspectRiskEvaluationDto
    {
        [Required]
        public int ProspectId { get; set; }

        public int? RegisteredByEmployeeId { get; set; }

        public DateTimeOffset? EvaluationDate { get; set; }

        [MaxLength(1024)]
        public string? Observations { get; set; }

        [Required]
        public int TotalScore { get; set; }

        [Required]
        public int RiskLevelId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos una opcion de riesgo.")]
        public List<SelectedRiskOptionDto> SelectedOptions { get; set; } = new();
    }

    public class SelectedRiskOptionDto
    {
        [Required]
        public int ParameterId { get; set; }

        [Required]
        public int OptionId { get; set; }

        [Required]
        public int Score { get; set; }
    }
}
