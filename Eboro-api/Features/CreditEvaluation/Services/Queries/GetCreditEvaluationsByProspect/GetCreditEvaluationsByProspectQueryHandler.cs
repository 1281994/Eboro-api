using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.CreditEvaluation.Services.Queries.GetCreditEvaluationsByProspect
{
    public class GetCreditEvaluationsByProspectQueryHandler
        : IQueryHandler<GetCreditEvaluationsByProspectQuery, CreditEvaluationsByCustomerResponse>
    {
        private readonly BoroContext _context;

        public GetCreditEvaluationsByProspectQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CreditEvaluationsByCustomerResponse> Handle(
            GetCreditEvaluationsByProspectQuery query,
            CancellationToken cancellationToken = default)
        {
            // Traer todas las evaluaciones del prospecto con todos sus niveles anidados
            var evaluations = await _context.QualitativeEvaluations
                .AsNoTracking()
                .Where(e => e.CustomerId == query.CustomerId)
                .OrderByDescending(e => e.QualitativeEvaluationId)
                // Nivel 1: evaluation_details → analysis
                .Include(e => e.QualitativeEvaluationDetails)
                .ThenInclude(d => d.QualitativeAnalysis)
                .ThenInclude(a => a.MacroCriterion)
                // Nivel 2: evaluation_details → analysis → questionnaire
                .Include(e => e.QualitativeEvaluationDetails)
                .ThenInclude(d => d.QualitativeAnalysis)
                .ThenInclude(a => a.Questionnaire)
                // Nivel 3: evaluation_details → analysis → analysis_details → pregunta
                .Include(e => e.QualitativeEvaluationDetails)
                .ThenInclude(d => d.QualitativeAnalysis)
                .ThenInclude(a => a.QualitativeAnalysisDetails)
                .ThenInclude(ad => ad.Question).ThenInclude(questions => questions.ConsultedSource)
                // Nivel 4: evaluation_details → analysis → analysis_details → escala
                .Include(e => e.QualitativeEvaluationDetails)
                .ThenInclude(d => d.QualitativeAnalysis)
                .ThenInclude(a => a.QualitativeAnalysisDetails)
                .ThenInclude(ad => ad.Answers)
                .ToListAsync(cancellationToken);

            var mappedQualitative = evaluations.Select(e => new QualitativeEvaluationFullResponse
            {
                QualitativeEvaluationId = e.QualitativeEvaluationId,
                ProspectId = e.CustomerId,
                EvaluationDate = e.EvaluationDate,
                TotalWeight = e.TotalWeight,
                TotalRating = e.TotalRating,
                Assessment = e.Assessment,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt,
                IsActive = e.IsActive,

                // Reagrupar la información por fuente consultada: SourcesAnalyses -> MacroCriterions -> Details
                SourcesAnalyses = e.QualitativeEvaluationDetails
                    // Expandir todos los detalles de análisis asociados a esta evaluación
                    .SelectMany(d => d.QualitativeAnalysis.QualitativeAnalysisDetails.Select(ad => new
                    {
                        SourceId = ad.Question.ConsultedSourceId,
                        SourceName = ad.Question.ConsultedSource != null ? ad.Question.ConsultedSource.Source : string.Empty,
                        MacroCriterionId = d.QualitativeAnalysis.MacroCriterionId,
                        MacroCriterionName = d.QualitativeAnalysis.MacroCriterion.Name,
                        QuestionnaireId = d.QualitativeAnalysis.QuestionnaireId,
                        AnalysisCode = d.QualitativeAnalysis.AnalysisCode,
                        QuestionNumber = ad.Question.Number,
                        MacroCriterionQuestionId = ad.MacroCriterionQuestionId,
                        QuestionText = ad.Question.Question,
                        EquivalenceScaleId = ad.EquivalenceScaleId,
                        AnswerLegend = ad.Answers.Legend,
                        DetailOrder = ad.QualitativeAnalysisDetailId
                    }))
                    // Agrupar por fuente
                    .GroupBy(x => new { x.SourceId, x.SourceName })
                    .OrderBy(g => g.Key.SourceId)
                    .Select(g => new QualitativeAnalysisBySourceFullResponse
                    {
                        ConsultedSourceId = g.Key.SourceId,
                        SourceName = g.Key.SourceName,
                        MacroCriterions = g
                            // Para cada fuente agrupar por macro criterio (análisis)
                            .GroupBy(x => new { x.MacroCriterionId, x.MacroCriterionName, x.QuestionnaireId, x.AnalysisCode })
                            .OrderBy(mg => mg.Key.MacroCriterionId)
                            .Select(mg => new MacroCriterionBySourceResponse
                            {
                                MacroCriterionId = mg.Key.MacroCriterionId,
                                MacroCriterionName = mg.Key.MacroCriterionName,
                                QuestionnaireId = mg.Key.QuestionnaireId,
                                AnalysisCode = mg.Key.AnalysisCode,
                                Details = mg.OrderBy(x => x.QuestionNumber).ThenBy(x => x.DetailOrder)
                                    .Select(x => new MacroCriterionDetailBySourceResponse
                                    {
                                        MacroCriterionQuestionId = x.MacroCriterionQuestionId,
                                        MacroCriterionQuestion = x.QuestionText,
                                        EquivalenceScaleId = x.EquivalenceScaleId,
                                        EquivalenceScaleLegend = x.AnswerLegend
                                    }).ToList()
                            }).ToList()
                    }).ToList()
            }).ToList();

            // ─── Traer evaluaciones cuantitativas ────────────────────────────────
            var quantEvaluations = await _context.QuantitativeEvaluations
                .AsNoTracking()
                .Where(e => e.CustomerId == query.CustomerId)
                .OrderByDescending(e => e.QuantitativeEvaluationId)
                .Include(e => e.QuantitativeEvaluationDetails)
                .ThenInclude(d => d.MacroCriterion)
                .ToListAsync(cancellationToken);

            var mappedQuantitative = quantEvaluations.Select(e => new QuantitativeEvaluationFullResponse
            {
                QuantitativeEvaluationId = e.QuantitativeEvaluationId,
                ProspectId = e.CustomerId,
                EvaluationDate = e.EvaluationDate,
                TotalPositive = e.TotalPositive,
                TotalNegative = e.TotalNegative,
                NetCashFlow = e.NetCashFlow,
                PaymentCapacity = e.PaymentCapacity,
                AnalystAssessment = e.AnalystAssessment,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt,
                IsActive = e.IsActive,

                Details = e.QuantitativeEvaluationDetails.Select(d => new QuantitativeEvaluationDetailFullResponse
                {
                    QuantitativeEvaluationDetailId = d.QuantitativeEvaluationDetailId,
                    MacroCriterionId = d.MacroCriterionId,
                    MacroCriterionName = d.MacroCriterion?.Name ?? string.Empty,
                    ReceivedValue = d.ReceivedValue
                }).ToList()
            }).ToList();

            var creditEvaluations = mappedQualitative
                .Select(q => new CreditEvaluationFullResponse
                {
                    EvaluationDate = q.EvaluationDate,
                    CreatedAt = q.CreatedAt,
                    Qualitative = q
                })
                .Concat(mappedQuantitative.Select(q => new CreditEvaluationFullResponse
                {
                    EvaluationDate = q.EvaluationDate,
                    CreatedAt = q.CreatedAt,
                    Quantitative = q
                }))
                .GroupBy(e => new EvaluationGroupKey(e.EvaluationDate, e.CreatedAt))
                .Select(g => new CreditEvaluationFullResponse
                {
                    EvaluationDate = g.Key.EvaluationDate,
                    CreatedAt = g.Key.CreatedAt,
                    Qualitative = g.Select(e => e.Qualitative).FirstOrDefault(e => e != null),
                    Quantitative = g.Select(e => e.Quantitative).FirstOrDefault(e => e != null)
                })
                .OrderByDescending(e => e.CreatedAt ?? DateTime.MinValue)
                .ThenByDescending(e => e.EvaluationDate)
                .ThenByDescending(e => e.Qualitative?.QualitativeEvaluationId ?? 0)
                .ThenByDescending(e => e.Quantitative?.QuantitativeEvaluationId ?? 0)
                .ToList();

            return new CreditEvaluationsByCustomerResponse
            {
                LatestEvaluation = creditEvaluations.FirstOrDefault(),
                PreviousEvaluations = creditEvaluations.Skip(1).ToList()
            };
        }

        private sealed record EvaluationGroupKey(DateOnly EvaluationDate, DateTime? CreatedAt);
    }
}
