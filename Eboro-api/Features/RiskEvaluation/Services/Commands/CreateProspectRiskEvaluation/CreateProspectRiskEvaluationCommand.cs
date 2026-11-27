using Eboro_api.Features.RiskEvaluation.Models;

namespace Eboro_api.Features.RiskEvaluation.Services.Commands.CreateProspectRiskEvaluation
{
    public class CreateProspectRiskEvaluationCommand
    {
        public CreateProspectRiskEvaluationDto Evaluation { get; set; } = null!;
    }
}
