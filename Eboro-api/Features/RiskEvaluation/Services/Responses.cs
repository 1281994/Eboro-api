using Eboro_api.Features.RiskEvaluation.Models;

namespace Eboro_api.Features.RiskEvaluation.Services
{
    public class ProspectRiskEvaluationsByProspectResponse
    {
        public ProspectRiskEvaluationResponseDto? LatestEvaluation { get; set; }
        public List<ProspectRiskEvaluationResponseDto> PreviousEvaluations { get; set; } = new();
    }

    public class RiskEvaluationCatalogResponse
    {
        public List<RiskEvaluationParameterCatalogResponse> Parameters { get; set; } = new();
        public List<RiskEvaluationLevelCatalogResponse> RiskLevels { get; set; } = new();
    }

    public class RiskEvaluationParameterCatalogResponse
    {
        public int ParameterId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<RiskEvaluationOptionCatalogResponse> Options { get; set; } = new();
    }

    public class RiskEvaluationOptionCatalogResponse
    {
        public int OptionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    public class RiskEvaluationLevelCatalogResponse
    {
        public int RiskLevelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MinimumScore { get; set; }
        public int MaximumScore { get; set; }
        public string? DueDiligenceType { get; set; }
    }
}
