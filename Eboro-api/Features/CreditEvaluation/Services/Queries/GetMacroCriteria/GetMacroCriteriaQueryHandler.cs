using Eboro_api.Features.CreditEvaluation.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.CreditEvaluation.Services.Queries.GetMacroCriteria
{
    public class GetMacroCriteriaQueryHandler : IQueryHandler<GetMacroCriteriaQuery, List<MacroCriterionResponse>>
    {
        private readonly BoroContext _context;

        public GetMacroCriteriaQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<MacroCriterionResponse>> Handle(GetMacroCriteriaQuery query, CancellationToken cancellationToken = default)
        {
            var q = _context.MacroCriteria
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.VariableType))
                q = q.Where(m => m.VariableType == query.VariableType);

            if (query.RequestedAmount.HasValue)
            {
                var requestedAmount = query.RequestedAmount.Value;

                q = q.Where(m =>
                    !m.MacroCriterionWeights.Any(w => w.State) ||
                    m.MacroCriterionWeights.Any(w =>
                        w.State &&
                        requestedAmount >= w.MinAmount &&
                        requestedAmount <= w.MaxAmount));
            }

            return await q
                .OrderBy(m => m.Name)
                .Select(m => new MacroCriterionResponse
                {
                    MacroCriterionId   = m.MacroCriterionId,
                    Name               = m.Name,
                    VariableType       = m.VariableType,
                    Observation        = m.Observation,
                    PercentageWeight   = query.RequestedAmount.HasValue
                        ? m.MacroCriterionWeights
                            .Where(w =>
                                w.State &&
                                query.RequestedAmount.Value >= w.MinAmount &&
                                query.RequestedAmount.Value <= w.MaxAmount)
                            .OrderByDescending(w => w.CreatedAt)
                            .ThenByDescending(w => w.WeightId)
                            .Select(w => (decimal?)w.PercentageWeight)
                            .FirstOrDefault()
                        : m.MacroCriterionWeights
                            .Where(w => w.State)
                            .OrderByDescending(w => w.CreatedAt)
                            .ThenByDescending(w => w.WeightId)
                            .Select(w => (decimal?)w.PercentageWeight)
                            .FirstOrDefault(),
                    EvaluationFunction = m.EvaluationFunction,
                    Status             = m.Status,
                    CreatedAt          = m.CreatedAt,
                    UpdatedAt          = m.UpdatedAt
                })
                .ToListAsync(cancellationToken);
        }
    }
}
