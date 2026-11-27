using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.CreditEvaluation.Services.Commands.AssignMacroCriterionQuestionOptions;

public class AssignMacroCriterionQuestionOptionsCommandHandler
    : ICommandHandler<AssignMacroCriterionQuestionOptionsCommand>
{
    private const int RequiredOptionsPerQuestion = 5;
    private readonly BoroContext _context;

    public AssignMacroCriterionQuestionOptionsCommandHandler(BoroContext context)
    {
        _context = context;
    }

    public async Task<CommandResult> Handle(
        AssignMacroCriterionQuestionOptionsCommand command,
        CancellationToken cancellationToken = default)
    {
        var payload = command.Payload;

        if (payload.Assignments.Count == 0)
            return CommandResult.Fail("Debe enviar al menos una asignación.");

        var duplicateQuestionIds = payload.Assignments
            .GroupBy(a => a.MacroCriterionQuestionId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateQuestionIds.Count > 0)
            return CommandResult.Fail($"No se permite repetir preguntas en el payload: {string.Join(", ", duplicateQuestionIds)}.");

        foreach (var assignment in payload.Assignments)
        {
            if (assignment.MacroCriterionQuestionId <= 0)
                return CommandResult.Fail("Todos los MacroCriterionQuestionId deben ser mayores que cero.");

            if (assignment.MacroCriterionQuestionOptionIds.Count != RequiredOptionsPerQuestion)
                return CommandResult.Fail(
                    $"La pregunta {assignment.MacroCriterionQuestionId} debe tener exactamente {RequiredOptionsPerQuestion} respuestas.");

            var duplicatedOptionIds = assignment.MacroCriterionQuestionOptionIds
                .GroupBy(id => id)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicatedOptionIds.Count > 0)
                return CommandResult.Fail(
                    $"La pregunta {assignment.MacroCriterionQuestionId} contiene respuestas repetidas: {string.Join(", ", duplicatedOptionIds)}.");

            if (assignment.MacroCriterionQuestionOptionIds.Any(id => id <= 0))
                return CommandResult.Fail(
                    $"La pregunta {assignment.MacroCriterionQuestionId} contiene IDs de respuesta inválidos.");
        }

        var questionIds = payload.Assignments
            .Select(a => a.MacroCriterionQuestionId)
            .ToList();

        var duplicatedOptionIdsAcrossPayload = payload.Assignments
            .SelectMany(a => a.MacroCriterionQuestionOptionIds)
            .GroupBy(id => id)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicatedOptionIdsAcrossPayload.Count > 0)
            return CommandResult.Fail(
                $"No se permite reutilizar la misma respuesta en varias preguntas del payload: {string.Join(", ", duplicatedOptionIdsAcrossPayload)}.");

        List<int> optionIds = payload.Assignments
            .SelectMany(a => a.MacroCriterionQuestionOptionIds)
            .Distinct()
            .ToList();

        var existingQuestionIds = await _context.Questions
            .Where(q => questionIds.Contains(q.QuestionId))
            .Select(q => q.QuestionId)
            .ToListAsync(cancellationToken);

        var missingQuestionIds = questionIds.Except(existingQuestionIds).ToList();
        if (missingQuestionIds.Count > 0)
            return CommandResult.Fail($"Preguntas no encontradas: {string.Join(", ", missingQuestionIds)}.");

        // ahora las respuestas están en Answers
        var options = await _context.Answers
            .Where(o => optionIds.Contains(o.EquivalenceScaleId))
            .ToListAsync(cancellationToken);

        List<int> foundOptionIds = options
            .Select(o => o.EquivalenceScaleId)
            .ToList();

        List<int> missingOptionIds = optionIds.Except(foundOptionIds).ToList();
        if (missingOptionIds.Count > 0)
            return CommandResult.Fail($"Respuestas no encontradas: {string.Join(", ", missingOptionIds.Select(i => i.ToString()))}.");

        var currentOptionsInTargetQuestions = await _context.Answers
            .Where(o => questionIds.Contains(o.MacroCriterionQuestionId))
            .Select(o => new
            {
                o.MacroCriterionQuestionId,
                o.EquivalenceScaleId
            })
            .ToListAsync(cancellationToken);

        foreach (var assignment in payload.Assignments)
        {
                var assignmentOptions = options
                    .Where(o => assignment.MacroCriterionQuestionOptionIds.Contains(o.EquivalenceScaleId))
                    .ToList();

            if (assignmentOptions.Count != RequiredOptionsPerQuestion)
                return CommandResult.Fail(
                    $"No fue posible recuperar las {RequiredOptionsPerQuestion} respuestas para la pregunta {assignment.MacroCriterionQuestionId}.");

                var currentForeignOptions = currentOptionsInTargetQuestions
                    .Where(o => o.MacroCriterionQuestionId == assignment.MacroCriterionQuestionId)
                    .Select(o => o.EquivalenceScaleId)
                    .Except(assignment.MacroCriterionQuestionOptionIds)
                    .ToList();

            if (currentForeignOptions.Count > 0)
                return CommandResult.Fail(
                    $"La pregunta {assignment.MacroCriterionQuestionId} ya tiene respuestas distintas a las enviadas: {string.Join(", ", currentForeignOptions)}.");

                var duplicatedEquivalenceScales = assignmentOptions
                    .GroupBy(o => o.EquivalenceScaleId)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .ToList();

            if (duplicatedEquivalenceScales.Count > 0)
                return CommandResult.Fail(
                    $"Las respuestas asignadas a la pregunta {assignment.MacroCriterionQuestionId} repiten equivalenceScaleId: {string.Join(", ", duplicatedEquivalenceScales)}.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            foreach (var assignment in payload.Assignments)
            {
                var assignmentOptionIds = assignment.MacroCriterionQuestionOptionIds.ToHashSet();

                var assignmentOptions = options
                    .Where(o => assignmentOptionIds.Contains(o.EquivalenceScaleId))
                    .ToList();

                foreach (var option in assignmentOptions)
                    option.MacroCriterionQuestionId = assignment.MacroCriterionQuestionId;
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return CommandResult.Ok(
                "Respuestas asignadas correctamente a las preguntas.",
                new
                {
                    assignedQuestions = payload.Assignments.Count,
                    assignedOptions = optionIds.Count
                });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return CommandResult.Fail($"Error al asignar respuestas: {ex.Message}");
        }
    }
}
