using Eboro_api.Features.CreditEvaluation.Models;
using Eboro_api.Features.CreditEvaluation.Services;
using Eboro_api.Features.CreditEvaluation.Services.Commands.AssignMacroCriterionQuestionOptions;
using Eboro_api.Features.CreditEvaluation.Services.Commands.CreateCreditEvaluation;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetCreditEvaluationsByProspect;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetQualitativeEvaluationOptions;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetQuestionnaires;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetMacroCriteria;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.CreditEvaluation.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class CreditEvaluationController : ControllerBase
    {
        private readonly ICommandHandler<CreateCreditEvaluationCommand> _createEvaluationHandler;
        private readonly ICommandHandler<AssignMacroCriterionQuestionOptionsCommand> _assignQuestionOptionsHandler;
        private readonly IQueryHandler<GetCreditEvaluationsByProspectQuery, CreditEvaluationsByCustomerResponse> _byCustomerHandler;
        private readonly IQueryHandler<GetQualitativeEvaluationOptionsQuery, List<EvaluationOptionConsultedSourceResponse>> _optionsHandler;
        private readonly IQueryHandler<GetQuestionnairesQuery, List<QuestionnaireResponse>> _questionnairesHandler;
        private readonly IQueryHandler<GetMacroCriteriaQuery, List<MacroCriterionResponse>> _macroCriteriaHandler;

        public CreditEvaluationController(
            ICommandHandler<CreateCreditEvaluationCommand> createEvaluationHandler,
            ICommandHandler<AssignMacroCriterionQuestionOptionsCommand> assignQuestionOptionsHandler,
            IQueryHandler<GetCreditEvaluationsByProspectQuery, CreditEvaluationsByCustomerResponse> byCustomerHandler,
            IQueryHandler<GetQualitativeEvaluationOptionsQuery, List<EvaluationOptionConsultedSourceResponse>> optionsHandler,
            IQueryHandler<GetQuestionnairesQuery, List<QuestionnaireResponse>> questionnairesHandler,
            IQueryHandler<GetMacroCriteriaQuery, List<MacroCriterionResponse>> macroCriteriaHandler)
        {
            _createEvaluationHandler = createEvaluationHandler;
            _assignQuestionOptionsHandler = assignQuestionOptionsHandler;
            _byCustomerHandler       = byCustomerHandler;
            _optionsHandler          = optionsHandler;
            _questionnairesHandler   = questionnairesHandler;
            _macroCriteriaHandler    = macroCriteriaHandler;
        }

        /// <summary>
        /// Crea una evaluación crediticia para un prospecto en un solo request.
        /// Puede incluir la evaluación Cualitativa, Cuantitativa, o ambas juntas.
        /// El frontend es responsable de enviar todos los datos calculados (fechas, pesos, ratings, totales, etc.).
        /// </summary>
        [HttpPost("create_evaluation")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary     = "Crear evaluación crediticia (cualitativa y/o cuantitativa)",
            Description = "Recibe en un solo JSON la evaluación cualitativa y/o cuantitativa de un prospecto. " +
                          "Inserta en una sola transacción todas las tablas correspondientes según los datos enviados.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateCreditEvaluation(
            [FromBody] CreateCreditEvaluationDto dto)
        {
            try
            {
                var result = await _createEvaluationHandler.Handle(
                    new CreateCreditEvaluationCommand { Evaluation = dto });

                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Ocurrió un error al crear la evaluación cualitativa." });
            }
        }

        /// <summary>
        /// Asigna respuestas predefinidas a preguntas de macro criterio.
        /// </summary>
        [HttpPost("assign-question-options")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary = "Asignar respuestas a preguntas",
            Description = "Recibe una lista de preguntas con sus 5 respuestas predefinidas y actualiza la relación entre MacroCriterionQuestion y MacroCriterionQuestionOption.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AssignQuestionOptions(
            [FromBody] AssignMacroCriterionQuestionOptionsDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _assignQuestionOptionsHandler.Handle(
                    new AssignMacroCriterionQuestionOptionsCommand { Payload = dto });

                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Ocurrió un error al asignar respuestas a las preguntas." });
            }
        }

        /// <summary>
        /// Devuelve las evaluaciones registradas para un prospecto.
        /// </summary>
        [HttpGet("by-customer/{customerId}")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary     = "Evaluaciones por prospecto",
            Description = "Devuelve todas las evaluaciones registradas para el prospecto indicado.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByProspect(int customerId)
        {
            try
            {
                var result = await _byCustomerHandler.Handle(
                    new GetCreditEvaluationsByProspectQuery { CustomerId = customerId });

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Ocurrió un error al consultar las evaluaciones." });
            }
        }

       [HttpGet("get_options_to_create_evaluation")]
       [Produces("application/json")]
       [SwaggerOperation(
           Summary     = "Obtiene las opciones para crear una evaluación cualitativa",
           Description = "Devuelve las opciones para crear una evaluación cualitativa " +
                         "filtradas por el rango de pesos según el monto solicitado del prospecto asociado al cliente.")]
       [ProducesResponseType(StatusCodes.Status200OK)]
       [ProducesResponseType(StatusCodes.Status400BadRequest)]
       public async Task<IActionResult> GetOptionsToCreateEvaluation([FromQuery] int customerId = 0)
       {
           try
           {
                if (customerId == 0)
                    return BadRequest(new { message = "El parámetro customerId es requerido." });

                if (customerId < 0)
                    return BadRequest(new { message = "El parámetro customerId no puede ser negativo." });

                var result = await _optionsHandler.Handle(new GetQualitativeEvaluationOptionsQuery
                {
                    CustomerId = customerId
                });

               return Ok(result);
           }
           catch (Exception)
           {
               return BadRequest(new { message = "Ocurrió un error al obtener las opciones para crear una evaluación cualitativa." });
           }
       }

       /// <summary>
       /// Obtiene la lista de cuestionarios disponibles.
       /// </summary>
       [HttpGet("questionnaires")]
       [Produces("application/json")]
       [SwaggerOperation(
           Summary     = "Obtener cuestionarios",
           Description = "Devuelve una lista de todos los cuestionarios registrados en el sistema.")]
       [ProducesResponseType(StatusCodes.Status200OK)]
       [ProducesResponseType(StatusCodes.Status400BadRequest)]
       public async Task<IActionResult> GetQuestionnaires([FromQuery] bool onlyActive = true)
       {
           try
           {
               var result = await _questionnairesHandler.Handle(new GetQuestionnairesQuery { OnlyActive = onlyActive });
               return Ok(result);
           }
           catch (Exception)
           {
               return BadRequest(new { message = "Ocurrió un error al obtener los cuestionarios." });
           }
       }

        /// <summary>
        /// Obtiene todos los macro criterios (variables) registrados en el sistema.
        /// Se puede filtrar por tipo de variable usando el parámetro <c>variableType</c>
        /// y por cantidad solicitada usando <c>requestedAmount</c>.
        /// </summary>
        [HttpGet("macro-criteria")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary     = "Obtener las variables macro criterios",
            Description = "Devuelve todos los macro criterios. " +
                          "Opcionalmente filtra por 'variable_type' (ej. 'Cualitativa', 'Cuantitativa') " +
                          "y aplica los pesos por rango según 'requestedAmount' cuando se envía.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetMacroCriteria(
            [FromQuery] string? variableType = null,
            [FromQuery] int? requestedAmount = null)
        {
            try
            {
                if (requestedAmount < 0)
                    return BadRequest(new { message = "El parámetro requestedAmount no puede ser negativo." });

                var result = await _macroCriteriaHandler.Handle(
                    new GetMacroCriteriaQuery
                    {
                        VariableType = variableType,
                        RequestedAmount = requestedAmount
                    });

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Ocurrió un error al obtener los macro criterios." });
            }
        }

    }
}
