namespace Eboro_api.Features.RiskEvaluation.Models
{
    public class ProspectRiskEvaluationResponseDto
    {
        public int EvaluationId { get; set; }
        public int ProspectId { get; set; }
        public DateTime EvaluationDate { get; set; }
        public int TotalScore { get; set; }
        public int RiskLevelId { get; set; }
        public string RiskLevelName { get; set; } = string.Empty;
        public string DueDiligenceName { get; set; } = string.Empty;
        public string? Observations { get; set; }
        public int? RegisteredByEmployeeId { get; set; }
        public string RegisterByEmployeeName { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; }
        public List<ProspectRiskEvaluationDetailResponseDto> Details { get; set; } = new();
    }

    public class ProspectRiskEvaluationDetailResponseDto
    {
        public int ParameterId { get; set; }
        public string ParameterName { get; set; } = string.Empty;
        public int OptionId { get; set; }
        public string OptionName { get; set; } = string.Empty;
        public int Score { get; set; }
    }
}
