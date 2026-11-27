using Eboro_api.Features.CreditEvaluation.Models;

namespace Eboro_api.Features.CreditEvaluation.Services.Commands.CreateCreditEvaluation
{
    public class CreateCreditEvaluationCommand
    {
        public CreateCreditEvaluationDto Evaluation { get; set; } = null!;
    }
}
