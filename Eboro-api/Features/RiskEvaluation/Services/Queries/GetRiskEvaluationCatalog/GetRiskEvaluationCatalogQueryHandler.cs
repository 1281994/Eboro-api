using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.RiskEvaluation.Services.Queries.GetRiskEvaluationCatalog
{
    public class GetRiskEvaluationCatalogQueryHandler
        : IQueryHandler<GetRiskEvaluationCatalogQuery, RiskEvaluationCatalogResponse>
    {
        private readonly BoroContext _context;

        public GetRiskEvaluationCatalogQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<RiskEvaluationCatalogResponse> Handle(
            GetRiskEvaluationCatalogQuery query,
            CancellationToken cancellationToken = default)
        {
            var parameters = await _context.RiskParameterCatalogs
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Select(p => new RiskEvaluationParameterCatalogResponse
                {
                    ParameterId = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Options = p.Options
                        .Where(o => o.IsActive)
                        .OrderBy(o => o.Value)
                        .ThenBy(o => o.Id)
                        .Select(o => new RiskEvaluationOptionCatalogResponse
                        {
                            OptionId = o.Id,
                            Name = o.Name,
                            Value = o.Value
                        })
                        .ToList()
                })
                .OrderBy(p => p.ParameterId)
                .ToListAsync(cancellationToken);

            var riskLevels = await _context.RiskLevelCatalogs
                .AsNoTracking()
                .Where(r => r.IsActive)
                .OrderBy(r => r.MinimumScore)
                .ThenBy(r => r.MaximumScore)
                .ThenBy(r => r.Id)
                .Select(r => new RiskEvaluationLevelCatalogResponse
                {
                    RiskLevelId = r.Id,
                    Name = r.Name,
                    MinimumScore = r.MinimumScore,
                    MaximumScore = r.MaximumScore,
                    DueDiligenceType = r.DueDiligenceType
                })
                .ToListAsync(cancellationToken);

            return new RiskEvaluationCatalogResponse
            {
                Parameters = parameters.Where(p => p.Options.Count > 0).ToList(),
                RiskLevels = riskLevels
            };
        }
    }
}
