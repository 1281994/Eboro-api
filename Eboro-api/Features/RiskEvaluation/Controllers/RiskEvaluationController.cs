using Eboro_api.Features.RiskEvaluation.Models;
using Eboro_api.Features.RiskEvaluation.Services;
using Eboro_api.Features.RiskEvaluation.Services.Commands.CreateProspectRiskEvaluation;
using Eboro_api.Features.RiskEvaluation.Services.Queries.GetRiskEvaluationCatalog;
using Eboro_api.Features.RiskEvaluation.Services.Queries.GetRiskEvaluationsByProspect;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.RiskEvaluation.Controllers
{
    [ApiController]
   // [Authorize]
    [Route("api/[controller]")]
    public class RiskEvaluationController : ControllerBase
    {
        private readonly ICommandHandler<CreateProspectRiskEvaluationCommand> _createRiskEvaluationHandler;
        private readonly IQueryHandler<GetRiskEvaluationsByProspectQuery, ProspectRiskEvaluationsByProspectResponse> _getRiskEvaluationsByProspectHandler;
        private readonly IQueryHandler<GetRiskEvaluationCatalogQuery, RiskEvaluationCatalogResponse> _getRiskEvaluationCatalogHandler;

        public RiskEvaluationController(
            ICommandHandler<CreateProspectRiskEvaluationCommand> createRiskEvaluationHandler,
            IQueryHandler<GetRiskEvaluationsByProspectQuery, ProspectRiskEvaluationsByProspectResponse> getRiskEvaluationsByProspectHandler,
            IQueryHandler<GetRiskEvaluationCatalogQuery, RiskEvaluationCatalogResponse> getRiskEvaluationCatalogHandler)
        {
            _createRiskEvaluationHandler = createRiskEvaluationHandler;
            _getRiskEvaluationsByProspectHandler = getRiskEvaluationsByProspectHandler;
            _getRiskEvaluationCatalogHandler = getRiskEvaluationCatalogHandler;
        }

        /// <summary>
        /// Obtiene el catalogo necesario para crear una evaluacion de riesgo.
        /// </summary>
        [HttpGet("catalog")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary = "Catalogo para evaluacion de riesgo",
            Description = "Devuelve los parametros, opciones activas y niveles de riesgo activos requeridos para crear una evaluacion de riesgo desde el frontend.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCatalog()
        {
            try
            {
                var result = await _getRiskEvaluationCatalogHandler.Handle(new GetRiskEvaluationCatalogQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Ocurrio un error al obtener el catalogo de evaluacion de riesgo." });
            }
        }

        /// <summary>
        /// Crea una evaluacion de riesgo para un prospecto.
        /// </summary>
        [HttpPost("create")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary = "Crear evaluacion de riesgo",
            Description = "Registra la evaluacion de riesgo enviada por el frontend, incluyendo puntaje total, nivel de riesgo y detalle.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateProspectRiskEvaluationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _createRiskEvaluationHandler.Handle(
                    new CreateProspectRiskEvaluationCommand { Evaluation = dto });

                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Ocurrio un error al crear la evaluacion de riesgo." });
            }
        }

        /// <summary>
        /// Obtiene las evaluaciones de riesgo registradas para un prospecto.
        /// </summary>
        [HttpGet("by-prospect/{prospectId}")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary = "Evaluaciones de riesgo por prospecto",
            Description = "Devuelve la evaluacion de riesgo mas reciente y el historico anterior del prospecto indicado.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByProspect(int prospectId)
        {
            if (prospectId <= 0)
                return BadRequest(new { message = "ProspectId es requerido." });

            try
            {
                var result = await _getRiskEvaluationsByProspectHandler.Handle(
                    new GetRiskEvaluationsByProspectQuery { ProspectId = prospectId });

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Ocurrio un error al consultar las evaluaciones de riesgo." });
            }
        }
    }
}
