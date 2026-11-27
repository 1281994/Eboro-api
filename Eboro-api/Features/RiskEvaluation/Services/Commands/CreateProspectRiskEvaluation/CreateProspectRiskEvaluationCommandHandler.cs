using Eboro_api.Features.Prospect.Services.Commands.ConvertToCustomer;
using Eboro_api.Features.RiskEvaluation.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.RiskEvaluation.Services.Commands.CreateProspectRiskEvaluation
{
    public class CreateProspectRiskEvaluationCommandHandler : ICommandHandler<CreateProspectRiskEvaluationCommand>
    {
        private readonly BoroContext _context;
        private readonly ICommandHandler<ConvertToCustomerCommand> _convertToCustomerHandler;

        public CreateProspectRiskEvaluationCommandHandler(
            BoroContext context,
            ICommandHandler<ConvertToCustomerCommand> convertToCustomerHandler)
        {
            _context = context;
            _convertToCustomerHandler = convertToCustomerHandler;
        }

        public async Task<CommandResult> Handle(CreateProspectRiskEvaluationCommand command,
            CancellationToken cancellationToken = default)
        {
            var dto = command.Evaluation;

            if (dto == null)
                return CommandResult.Fail("Datos de evaluacion de riesgo no validos.");

            if (dto.ProspectId <= 0)
                return CommandResult.Fail("ProspectId es requerido.");

            if (dto.RiskLevelId <= 0)
                return CommandResult.Fail("RiskLevelId es requerido.");

            if (dto.SelectedOptions.Count == 0)
                return CommandResult.Fail("Debe enviar al menos una opcion seleccionada.");

            if (dto.SelectedOptions.Any(o => o.ParameterId <= 0 || o.OptionId <= 0))
                return CommandResult.Fail("ParameterId y OptionId son requeridos en cada opcion.");

            var duplicatedParameters = dto.SelectedOptions
                .GroupBy(o => o.ParameterId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicatedParameters.Count > 0)
                return CommandResult.Fail(
                    $"No puede seleccionar mas de una opcion para el mismo parametro: {string.Join(", ", duplicatedParameters)}.");

            var prospectExists = await _context.Prospects
                .AnyAsync(p => p.ProspectId == dto.ProspectId, cancellationToken);

            if (!prospectExists)
                return CommandResult.Fail($"Prospecto con ID {dto.ProspectId} no encontrado.");

            if (dto.RegisteredByEmployeeId.HasValue)
            {
                var employeeExists = await _context.Employees
                    .AnyAsync(e => e.EmployeeId == dto.RegisteredByEmployeeId.Value, cancellationToken);

                if (!employeeExists)
                    return CommandResult.Fail($"Empleado con ID {dto.RegisteredByEmployeeId.Value} no encontrado.");
            }

            var riskLevel = await _context.RiskLevelCatalogs
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.IsActive && r.Id == dto.RiskLevelId, cancellationToken);

            if (riskLevel == null)
                return CommandResult.Fail($"Nivel de riesgo con ID {dto.RiskLevelId} no encontrado o inactivo.");

            var parameterIds = dto.SelectedOptions.Select(o => o.ParameterId).ToList();
            var optionIds = dto.SelectedOptions.Select(o => o.OptionId).ToList();

            var catalogOptions = await _context.RiskOptionCatalogs
                .AsNoTracking()
                .Include(o => o.Parameter)
                .Where(o =>
                    o.IsActive &&
                    o.Parameter.IsActive &&
                    parameterIds.Contains(o.ParameterId) &&
                    optionIds.Contains(o.Id))
                .ToListAsync(cancellationToken);

            var details = dto.SelectedOptions
                .Select(input => new
                {
                    Input = input,
                    CatalogOption = catalogOptions.FirstOrDefault(o =>
                        o.ParameterId == input.ParameterId &&
                        o.Id == input.OptionId)
                })
                .ToList();

            var missingOptions = details
                .Where(d => d.CatalogOption == null)
                .Select(d => $"ParameterId {d.Input.ParameterId}: OptionId {d.Input.OptionId}")
                .ToList();

            if (missingOptions.Count > 0)
                return CommandResult.Fail(
                    $"Opciones de riesgo no encontradas o inactivas: {string.Join(", ", missingOptions)}.");

            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var evaluationDate = dto.EvaluationDate?.UtcDateTime ?? DateTime.UtcNow;

                var evaluation = new ProspectRiskEvaluation
                {
                    ProspectId = dto.ProspectId,
                    EvaluationDate = evaluationDate,
                    TotalScore = dto.TotalScore,
                    RiskLevelId = dto.RiskLevelId,
                    Observations = dto.Observations,
                    RegisteredByEmployeeId = dto.RegisteredByEmployeeId,
                    RegisteredAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc)
                };

                _context.ProspectRiskEvaluations.Add(evaluation);
                await _context.SaveChangesAsync(cancellationToken);

                var evaluationDetails = details.Select(d => new ProspectRiskEvaluationDetail
                {
                    EvaluationId = evaluation.Id,
                    ParameterId = d.Input.ParameterId,
                    OptionId = d.Input.OptionId,
                    Score = d.Input.Score
                }).ToList();

                _context.ProspectRiskEvaluationDetails.AddRange(evaluationDetails);
                await _context.SaveChangesAsync(cancellationToken);

                await tx.CommitAsync(cancellationToken);

                var response = new ProspectRiskEvaluationResponseDto
                {
                    EvaluationId = evaluation.Id,
                    ProspectId = evaluation.ProspectId,
                    EvaluationDate = evaluation.EvaluationDate,
                    TotalScore = evaluation.TotalScore,
                    RiskLevelId = riskLevel.Id,
                    RiskLevelName = riskLevel.Name,
                    Observations = evaluation.Observations,
                    RegisteredByEmployeeId = evaluation.RegisteredByEmployeeId,
                    RegisteredAt = evaluation.RegisteredAt,
                    Details = details.Select(d => new ProspectRiskEvaluationDetailResponseDto
                    {
                        ParameterId = d.CatalogOption!.ParameterId,
                        ParameterName = d.CatalogOption.Parameter.Name,
                        OptionId = d.CatalogOption.Id,
                        OptionName = d.CatalogOption.Name,
                        Score = d.Input.Score
                    }).ToList()
                };

                // Verificar si el prospecto tiene evaluaciones de riesgo previas
                var previousEvaluationsCount = await _context.ProspectRiskEvaluations
                    .AsNoTracking()
                    .CountAsync(e => e.ProspectId == dto.ProspectId && e.Id != evaluation.Id, cancellationToken);

                // Si el riesgo es "Alto", no se realiza conversión automática
                if (response.RiskLevelName == "Alto")
                {
                    return CommandResult.Ok(
                        "Evaluacion de riesgo creada exitosamente. Prospecto con riesgo Alto, no se convirtió a cliente automáticamente.", response);
                }

                // Intentar conversión automática solo si es la primera evaluación (no hay evaluaciones previas)
                // y hay empleado registrado
                if (previousEvaluationsCount == 0 && response.RegisteredByEmployeeId != null)
                {
                    var toCustomerCommand = new ConvertToCustomerCommand
                    {
                        ProspectId = response.ProspectId,
                        EmployeeId = response.RegisteredByEmployeeId.Value
                    };
                    var result = await _convertToCustomerHandler.Handle(toCustomerCommand, cancellationToken);
                    if (result.Success)
                    {
                        return CommandResult.Ok(
                            "Evaluacion de riesgo creada exitosamente y prospecto convertido a cliente.", response);
                    }
                    // La conversión falló pero la evaluación se creó
                    return CommandResult.Ok(
                        "Evaluacion de riesgo creada exitosamente. La conversión a cliente falló, revisar detalles.", response);
                }

                // Si hay evaluaciones previas o sin empleado registrado, solo retornar éxito de evaluación
                if (previousEvaluationsCount > 0)
                {
                    return CommandResult.Ok(
                        "Evaluacion de riesgo creada exitosamente. Prospecto ya tiene evaluaciones previas, no se realizó conversión automática.", response);
                }

                return CommandResult.Ok(
                    "Evaluacion de riesgo creada exitosamente. No se realizó conversión automática (sin empleado registrado).", response);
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

                return CommandResult.Fail($"Error al crear la evaluacion de riesgo: {errorMsg}");
            }
        }
    }
}