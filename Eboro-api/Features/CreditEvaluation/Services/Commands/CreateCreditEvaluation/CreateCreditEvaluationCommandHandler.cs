using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.CreditEvaluation.Services.Commands.CreateCreditEvaluation
{
    public class CreateCreditEvaluationCommandHandler : ICommandHandler<CreateCreditEvaluationCommand>
    {
        private readonly BoroContext _context;

        public CreateCreditEvaluationCommandHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<CommandResult> Handle(CreateCreditEvaluationCommand command, CancellationToken cancellationToken = default)
        {
            var dto = command.Evaluation;

            if (dto == null)
                return CommandResult.Fail("Datos de evaluación no válidos.");

            if (dto.CustomerId <= 0)
                return CommandResult.Fail("ProspectId es requerido.");

            if (dto.Qualitative == null && dto.Quantitative == null)
                return CommandResult.Fail("Debe enviar al menos datos para evaluación Cualitativa o Cuantitativa.");

            var prospectExists = await _context.Prospects
                .AnyAsync(p => p.ProspectId == dto.CustomerId, cancellationToken);
            if (!prospectExists)
                return CommandResult.Fail($"Prospecto con ID {dto.CustomerId} no encontrado.");

            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                int? qualEvalId = null;
                int? quantEvalId = null;

                // ─── EVALUACIÓN CUALITATIVA ──────────────────────────────────────────
                if (dto.Qualitative != null)
                {
                    var qualDto = dto.Qualitative;

                    // Validar macro criterios cualitativos
                    var qualMacroIds = qualDto.Analyses.Select(a => a.MacroCriterionId).Distinct().ToList();
                    var existingQualMacros = await _context.MacroCriteria
                        .Where(m => qualMacroIds.Contains(m.MacroCriterionId))
                        .Select(m => m.MacroCriterionId)
                        .ToListAsync(cancellationToken);
                    
                    var missingQualMacros = qualMacroIds.Except(existingQualMacros).ToList();
                    if (missingQualMacros.Count > 0)
                        return CommandResult.Fail($"MacroCriterionId cualitativos no encontrados: {string.Join(", ", missingQualMacros)}.");

                    // Validar cuestionarios
                    var questionnaireIds = qualDto.Analyses.Select(a => a.QuestionnaireId).Distinct().ToList();
                    var existingQuestionnaires = await _context.Questionnaires
                        .Where(q => questionnaireIds.Contains(q.QuestionnaireId))
                        .Select(q => q.QuestionnaireId)
                        .ToListAsync(cancellationToken);

                    var missingQuestionnaires = questionnaireIds.Except(existingQuestionnaires).ToList();
                    if (missingQuestionnaires.Count > 0)
                        return CommandResult.Fail($"QuestionnaireId no encontrados: {string.Join(", ", missingQuestionnaires)}.");

                    // Insertar qualitative_analyses (una por variable)
                    var analysisEntities = qualDto.Analyses.Select(a => new QualitativeAnalysis
                    {
                        MacroCriterionId  = a.MacroCriterionId,
                        QuestionnaireId   = a.QuestionnaireId,
                        AnalysisCode      = a.AnalysisCode,
                        AnalysisDate      = a.AnalysisDate,
                        PercentageWeight  = a.PercentageWeight,
                        AverageScore      = a.AverageScore,
                        Status            = true
                    }).ToList();

                    _context.QualitativeAnalyses.AddRange(analysisEntities);
                    await _context.SaveChangesAsync(cancellationToken);

                    // Insertar qualitative_analysis_details
                    // Ahora se aceptan respuestas agrupadas por fuente (solicitante, referentes).
                    var analysisDetails = new List<QualitativeAnalysisDetail>();
                    for (int i = 0; i < qualDto.Analyses.Count; i++)
                    {
                        var inputAnalysis = qualDto.Analyses[i];
                        var savedAnalysis = analysisEntities[i];

                        // inputAnalysis.Details ahora es una lista por fuente
                        foreach (var sourceAnswers in inputAnalysis.Details)
                        {
                            // Cada sourceAnswers.Details contiene las respuestas (MacroCriterionQuestionId + EquivalenceScaleId)
                            foreach (var detail in sourceAnswers.Details)
                            {
                                analysisDetails.Add(new QualitativeAnalysisDetail
                                {
                                    QualitativeAnalysisId     = savedAnalysis.QualitativeAnalysisId,
                                    MacroCriterionQuestionId  = detail.MacroCriterionQuestionId,
                                    EquivalenceScaleId        = detail.EquivalenceScaleId
                                });
                            }
                        }
                    }

                    _context.QualitativeAnalysisDetails.AddRange(analysisDetails);
                    await _context.SaveChangesAsync(cancellationToken);

                    // Crear qualitative_evaluations
                    var qualEval = new QualitativeEvaluation
                    {
                        CustomerId      = dto.CustomerId,
                        EvaluationDate  = dto.EvaluationDate,
                        TotalWeight     = qualDto.TotalWeight,
                        TotalRating     = qualDto.TotalRating,
                        Assessment      = qualDto.Assessment,
                        CreatedAt       = now,
                        UpdatedAt       = now,
                        IsActive        = true
                    };

                    _context.QualitativeEvaluations.Add(qualEval);
                    await _context.SaveChangesAsync(cancellationToken);
                    qualEvalId = qualEval.QualitativeEvaluationId;

                    // Insertar qualitative_evaluation_details
                    var qualEvalDetails = new List<QualitativeEvaluationDetail>();
                    for (int i = 0; i < qualDto.Analyses.Count; i++)
                    {
                        qualEvalDetails.Add(new QualitativeEvaluationDetail
                        {
                            QualitativeEvaluationId  = qualEval.QualitativeEvaluationId,
                            QualitativeAnalysisId    = analysisEntities[i].QualitativeAnalysisId,
                            Rating                   = qualDto.Analyses[i].Rating,
                            CreatedAt                = now,
                            UpdatedAt                = now,
                            Status                   = true
                        });
                    }

                    _context.QualitativeEvaluationDetails.AddRange(qualEvalDetails);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                // ─── EVALUACIÓN CUANTITATIVA ─────────────────────────────────────────
                if (dto.Quantitative != null)
                {
                    var quantDto = dto.Quantitative;

                    // Validar macro criterios cuantitativos
                    if (quantDto.Details.Count > 0)
                    {
                        var quantMacroIds = quantDto.Details.Select(d => d.MacroCriterionId).Distinct().ToList();
                        var existingQuantMacros = await _context.MacroCriteria
                            .Where(m => quantMacroIds.Contains(m.MacroCriterionId))
                            .Select(m => m.MacroCriterionId)
                            .ToListAsync(cancellationToken);
                        
                        var missingQuantMacros = quantMacroIds.Except(existingQuantMacros).ToList();
                        if (missingQuantMacros.Count > 0)
                            return CommandResult.Fail($"MacroCriterionId cuantitativos no encontrados: {string.Join(", ", missingQuantMacros)}.");
                    }

                    // Insertar quantitative_evaluations
                    var quantEval = new QuantitativeEvaluation
                    {
                        CustomerId        = dto.CustomerId,
                        EvaluationDate    = dto.EvaluationDate,
                        TotalPositive     = quantDto.TotalPositive,
                        TotalNegative     = quantDto.TotalNegative,
                        NetCashFlow       = quantDto.NetCashFlow,
                        PaymentCapacity   = quantDto.PaymentCapacity,
                        AnalystAssessment = quantDto.AnalystAssessment,
                        CreatedAt         = now,
                        UpdatedAt         = now,
                        IsActive          = true
                    };

                    _context.QuantitativeEvaluations.Add(quantEval);
                    await _context.SaveChangesAsync(cancellationToken);
                    quantEvalId = quantEval.QuantitativeEvaluationId;

                    // Insertar quantitative_evaluation_details
                    if (quantDto.Details.Count > 0)
                    {
                        var quantEvalDetails = quantDto.Details.Select(d => new QuantitativeEvaluationDetail
                        {
                            QuantitativeEvaluationId = quantEval.QuantitativeEvaluationId,
                            MacroCriterionId         = d.MacroCriterionId,
                            ReceivedValue            = d.ReceivedValue,
                            CreatedAt                = now,
                            UpdatedAt                = now,
                            IsActive                 = true
                        }).ToList();

                        _context.QuantitativeEvaluationDetails.AddRange(quantEvalDetails);
                        await _context.SaveChangesAsync(cancellationToken);
                    }
                }

                await tx.CommitAsync(cancellationToken);

                return CommandResult.Ok(
                    "Evaluación crediticia creada exitosamente.",
                    new
                    {
                        qualitativeEvaluationId = qualEvalId,
                        quantitativeEvaluationId = quantEvalId
                    }
                );
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(cancellationToken);

                var errorMsg = ex.Message;
                var inner = ex.InnerException;
                while (inner != null)
                {
                    errorMsg += $" | InnerException: {inner.Message}";
                    inner = inner.InnerException;
                }

                return CommandResult.Fail($"Error al crear la evaluación: {errorMsg}");
            }
        }
    }
}
