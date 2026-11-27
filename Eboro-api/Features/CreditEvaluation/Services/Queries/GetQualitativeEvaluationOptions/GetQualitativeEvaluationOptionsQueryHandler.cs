using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.CreditEvaluation.Services.Queries.GetQualitativeEvaluationOptions
{
    public class GetQualitativeEvaluationOptionsQueryHandler : IQueryHandler<GetQualitativeEvaluationOptionsQuery, List<EvaluationOptionConsultedSourceResponse>>
    {
        private readonly BoroContext _context;

        public GetQualitativeEvaluationOptionsQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<EvaluationOptionConsultedSourceResponse>> Handle(GetQualitativeEvaluationOptionsQuery query, CancellationToken cancellationToken = default)
        {
            var customerIdentCardnumber = await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerId == query.CustomerId)
                .Select(c => c.IdentCardnumber)
                .FirstOrDefaultAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(customerIdentCardnumber))
                return new List<EvaluationOptionConsultedSourceResponse>();

            var normalizedIdentCardnumber = NormalizeIdentCardnumber(customerIdentCardnumber);
            var requestedAmount = await GetRequestedAmountByIdentCardnumber(
                normalizedIdentCardnumber,
                cancellationToken);

            if (!requestedAmount.HasValue)
                return new List<EvaluationOptionConsultedSourceResponse>();

            var requestedAmountForRange = ToMacroCriterionWeightAmount(requestedAmount.Value);

            var macroCriteria = await _context.MacroCriteria
                .AsNoTracking()
                .Where(m => m.Status)
                .Where(m => m.MacroCriterionWeights.Any(w =>
                    w.State &&
                    requestedAmountForRange >= w.MinAmount &&
                    requestedAmountForRange <= w.MaxAmount))
                .Include(m => m.MacroCriterionWeights)
                .Include(m => m.Questions)
                    .ThenInclude(q => q.ConsultedSource)
                .Include(m => m.Questions)
                    .ThenInclude(q => q.Answers)
                .ToListAsync(cancellationToken);

            var consultedSources = macroCriteria
                .SelectMany(m => m.Questions
                    .Where(q => q.Status)
                    .Select(q => new
                    {
                        q.ConsultedSourceId,
                        Fuente = q.ConsultedSource.Source
                    }))
                .Distinct()
                .OrderBy(s => s.ConsultedSourceId)
                .ToList();

            var response = consultedSources
                .Select(source => new EvaluationOptionConsultedSourceResponse
                {
                    ConsultedSourceId = source.ConsultedSourceId,
                    Fuente = source.Fuente,
                    MacroCriteria = macroCriteria
                        .Select(m => new EvaluationOptionMacroCriterionResponse
                        {
                            MacroCriterionId = m.MacroCriterionId,
                            Variable = m.Name,
                            PesoGlobal = m.MacroCriterionWeights
                                .Where(w =>
                                    w.State &&
                                    requestedAmountForRange >= w.MinAmount &&
                                    requestedAmountForRange <= w.MaxAmount)
                                .OrderByDescending(w => w.CreatedAt)
                                .ThenByDescending(w => w.WeightId)
                                .Select(w => (decimal?)w.PercentageWeight)
                                .FirstOrDefault(),
                            Niveles = m.Questions
                                .Where(q => q.Status && q.ConsultedSourceId == source.ConsultedSourceId)
                                .GroupBy(q => q.Level)
                                .Select(g => new EvaluationOptionLevelResponse
                                {
                                    Nivel = g.Key,
                                    Descripcion = string.Empty, // No hay descripción de nivel en la base de datos
                                    Preguntas = g.Select(q => new EvaluationOptionQuestionResponse
                                    {
                                        MacroQuestionCriterionId = q.QuestionId,
                                        Pregunta = q.Question,
                                        ConsultedSourceId = q.ConsultedSourceId,
                                        Fuente = q.ConsultedSource.Source,
                                        Respuestas = q.Answers
                                            .OrderBy(a => a.NumericValue)
                                            .ThenBy(a => a.EquivalenceScaleId)
                                            .Select(a => new EvaluationOptionAnswerResponse
                                            {
                                                EquivalenceScaleId = a.EquivalenceScaleId,
                                                Opcion = a.Legend,
                                                Puntos = a.NumericValue
                                            }).ToList()
                                    }).ToList()
                                })
                                .OrderBy(n => n.Nivel)
                                .ToList()
                        })
                        .Where(m => m.Niveles.Any())
                        .ToList()
                })
                .Where(s => s.MacroCriteria.Any())
                .ToList();

            return response;
        }

        private static decimal ToMacroCriterionWeightAmount(decimal requestedAmount)
        {
            return requestedAmount * 1000m;
        }

        private async Task<decimal?> GetRequestedAmountByIdentCardnumber(
            string normalizedIdentCardnumber,
            CancellationToken cancellationToken)
        {
            var requestedAmount = await _context.Prospects
                .AsNoTracking()
                .Where(p =>
                    p.IdentCardnumber
                        .Trim()
                        .Replace("-", "")
                        .Replace(" ", "")
                        .ToUpper() == normalizedIdentCardnumber)
                .OrderByDescending(p => p.UpdateAt)
                .ThenByDescending(p => p.ProspectId)
                .Select(p => (decimal?)p.RequestedAmount)
                .FirstOrDefaultAsync(cancellationToken);

            if (requestedAmount.HasValue)
                return requestedAmount;

            var prospectMatches = await _context.Prospects
                .AsNoTracking()
                .Select(p => new
                {
                    p.ProspectId,
                    p.IdentCardnumber,
                    p.RequestedAmount,
                    p.UpdateAt
                })
                .ToListAsync(cancellationToken);

            return prospectMatches
                .Where(p => NormalizeIdentCardnumber(p.IdentCardnumber) == normalizedIdentCardnumber)
                .OrderByDescending(p => p.UpdateAt)
                .ThenByDescending(p => p.ProspectId)
                .Select(p => (decimal?)p.RequestedAmount)
                .FirstOrDefault();
        }

        private static string NormalizeIdentCardnumber(string identCardnumber)
        {
            return new string(identCardnumber
                .Where(char.IsLetterOrDigit)
                .Select(char.ToUpperInvariant)
                .ToArray());
        }
    }
}
