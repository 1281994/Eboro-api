using Eboro_api.Features.RiskEvaluation.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.RiskEvaluation.Services.Queries.GetRiskEvaluationsByProspect
{
    public class GetRiskEvaluationsByProspectQueryHandler
        : IQueryHandler<GetRiskEvaluationsByProspectQuery, ProspectRiskEvaluationsByProspectResponse>
    {
        private readonly BoroContext _context;

        public GetRiskEvaluationsByProspectQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<ProspectRiskEvaluationsByProspectResponse> Handle(
            GetRiskEvaluationsByProspectQuery query,
            CancellationToken cancellationToken = default)
        {
            var evaluations = await _context.ProspectRiskEvaluations
                .AsNoTracking()
                .Where(e => e.ProspectId == query.ProspectId)
                .OrderByDescending(e => e.RegisteredAt)
                .ThenByDescending(e => e.EvaluationDate)
                .ThenByDescending(e => e.Id)
                .Include(e => e.RiskLevel)
                .Include(e => e.Details)
                .ThenInclude(d => d.Parameter)
                .Include(e => e.Details)
                .ThenInclude(d => d.Option)
                .Include(prospectRiskEvaluation => prospectRiskEvaluation.RegisteredByEmployee)
                .ToListAsync(cancellationToken);

            var mappedEvaluations = evaluations.Select(e => new ProspectRiskEvaluationResponseDto
            {
                EvaluationId = e.Id,
                ProspectId = e.ProspectId,
                EvaluationDate = e.EvaluationDate,
                TotalScore = e.TotalScore,
                RiskLevelId = e.RiskLevelId,
                RiskLevelName = e.RiskLevel.Name,
                DueDiligenceName = e.RiskLevel.DueDiligenceType ?? "DESCONOCIDO",
                Observations = e.Observations,
                RegisteredByEmployeeId = e.RegisteredByEmployeeId,
                RegisterByEmployeeName = e.RegisteredByEmployee != null
                    ? $"{e.RegisteredByEmployee.Names} {e.RegisteredByEmployee.Surname}"
                    : "DESCONOCIDO",
                RegisteredAt = e.RegisteredAt,
                Details = e.Details
                    .OrderBy(d => d.ParameterId)
                    .Select(d => new ProspectRiskEvaluationDetailResponseDto
                    {
                        ParameterId = d.ParameterId,
                        ParameterName = d.Parameter.Name,
                        OptionId = d.OptionId,
                        OptionName = d.Option.Name,
                        Score = d.Score
                    })
                    .ToList()
            }).ToList();

            return new ProspectRiskEvaluationsByProspectResponse
            {
                LatestEvaluation = mappedEvaluations.FirstOrDefault(),
                PreviousEvaluations = mappedEvaluations.Skip(1).ToList()
            };
        }
    }
}
