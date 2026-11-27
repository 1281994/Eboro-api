using Eboro_api.Features.PIC.Models;
using Eboro_api.Features.PIC.Services;
using Eboro_api.Features.PIC.Services.Commands.CreatePic;
using Eboro_api.Features.PIC.Services.Queries.GetCustomerPic;
using Eboro_api.Features.PIC.Services.Queries.GetPicCatalogs;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.PIC.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class PicController : ControllerBase
    {
        private readonly ICommandHandler<CreatePicCommand> _createPicHandler;
        private readonly IQueryHandler<GetPicCatalogsQuery, PicCatalogsResponse> _getPicCatalogsHandler;
        private readonly IQueryHandler<GetCustomerPicQuery, CustomerPicResponse?> _getCustomerPicHandler;

        public PicController(
            ICommandHandler<CreatePicCommand> createPicHandler,
            IQueryHandler<GetPicCatalogsQuery, PicCatalogsResponse> getPicCatalogsHandler,
            IQueryHandler<GetCustomerPicQuery, CustomerPicResponse?> getCustomerPicHandler)
        {
            _createPicHandler = createPicHandler;
            _getPicCatalogsHandler = getPicCatalogsHandler;
            _getCustomerPicHandler = getCustomerPicHandler;
        }

        [HttpPost("create")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(100 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary = "Crear PIC",
            Description = "Registra un cliente con perfil, actividad económica, patrimonio, referencias, beneficiarios y evaluación crediticia opcional.")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreatePicResponseDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromForm] CreatePicDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _createPicHandler.Handle(new CreatePicCommand { Pic = dto });
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("catalogs")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary = "Obtener catálogos para registrar PIC",
            Description = "Devuelve las opciones de catálogos requeridas por el formulario de registro PIC. Si se envía requestedAmount, incluye opciones cualitativas filtradas por rango.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCatalogs(
            [FromQuery] bool onlyActive = true,
            [FromQuery] int? requestedAmount = null)
        {
            if (requestedAmount < 0)
                return BadRequest(new { message = "El parámetro requestedAmount no puede ser negativo." });

            var result = await _getPicCatalogsHandler.Handle(new GetPicCatalogsQuery
            {
                OnlyActive = onlyActive,
                RequestedAmount = requestedAmount
            });

            return Ok(result);
        }

        [HttpGet("customer/{customerId}")]
        [Produces("application/json")]
        [SwaggerOperation(
            Summary = "Obtener PIC de cliente",
            Description = "Devuelve la información base del cliente junto con los detalles del PIC registrado.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCustomerPic([FromRoute] int customerId)
        {
            var result = await _getCustomerPicHandler.Handle(new GetCustomerPicQuery
            {
                CustomerId = customerId
            });

            if (result == null)
                return NotFound(new { message = "No se encontró un PIC activo para el cliente indicado." });

            return Ok(result);
        }
    }
}
