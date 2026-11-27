using Eboro_api.Features.Customer.Models;
using Eboro_api.Features.Prospect.Models;
using Eboro_api.Features.Prospect.Services;
using Eboro_api.Features.Prospect.Services.Commands.AddProspect;
using Eboro_api.Features.Prospect.Services.Commands.ConvertToCustomer;
using Eboro_api.Features.Prospect.Services.Commands.DeleteProspect;
using Eboro_api.Features.Prospect.Services.Commands.RegisterFirstProspection;
using Eboro_api.Features.Prospect.Services.Commands.RejectProspect;
using Eboro_api.Features.Prospect.Services.Commands.UpdateProspect;
using Eboro_api.Features.Prospect.Services.Queries.GetProspects;
using Eboro_api.Features.Prospect.Services.Queries.GetProspectsByEmployee;
using Eboro_api.Infrastructure.Providers.Storage;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.Prospect.Controllers
{
    /// <summary>
    /// Provides CRUD and workflow endpoints for managing prospects.
    /// </summary>
    [ApiController]
    //[Authorize]
    [Route("api/[controller]")]
    public class ProspectsController : ControllerBase
    {
        private readonly IQueryHandler<GetProspectsQuery, List<ProspectsInfoResponse>> _getProspectsInfoHandler;

        private readonly IQueryHandler<GetProspectsByEmployeeQuery, ProspectsByEmployeeResponse>
            _getProspectsByEmployeeHandler;

        private readonly ICommandHandler<AddProspectCommand> _addProspectHandler;
        private readonly ICommandHandler<UpdateProspectCommand> _updateProspectHandler;
        private readonly ICommandHandler<RegisterFirstProspectionCommand> _registerFirstProspectionHandler;
        private readonly ICommandHandler<ConvertToCustomerCommand> _convertToCustomerHandler;
        private readonly ICommandHandler<RejectProspectCommand> _rejectProspectHandler;
        private readonly IStorageProvider _storage_provider;
        private readonly ICommandHandler<DeleteProspectCommand> _deleteProspectHandler;

        public ProspectsController(
            IQueryHandler<GetProspectsQuery, List<ProspectsInfoResponse>> getProspectsQueryHandler,
            IQueryHandler<GetProspectsByEmployeeQuery, ProspectsByEmployeeResponse> getProspectsByEmployeeHandler,
            ICommandHandler<AddProspectCommand> addProspectHandler,
            ICommandHandler<UpdateProspectCommand> updateProspectHandler,
            ICommandHandler<RegisterFirstProspectionCommand> registerFirstProspectionHandler,
            ICommandHandler<ConvertToCustomerCommand> convertToCustomerHandler,
            ICommandHandler<RejectProspectCommand> rejectProspectHandler,
            IStorageProvider storageProvider,
            ICommandHandler<DeleteProspectCommand> deleteProspectHandler
        )
        {
            _getProspectsInfoHandler = getProspectsQueryHandler;
            _getProspectsByEmployeeHandler = getProspectsByEmployeeHandler;
            _addProspectHandler = addProspectHandler;
            _updateProspectHandler = updateProspectHandler;
            _registerFirstProspectionHandler = registerFirstProspectionHandler;
            _convertToCustomerHandler = convertToCustomerHandler;
            _rejectProspectHandler = rejectProspectHandler;
            _storage_provider = storageProvider;
            _deleteProspectHandler = deleteProspectHandler;
        }

        /// <summary>
        /// Registers the first prospection data and uploads the signature image.
        /// </summary>
        /// <param name="dto">First prospection payload sent as multipart/form-data.</param>
        /// <response code="200">First prospection registered successfully.</response>
        /// <response code="400">If validation fails or saving the prospect fails.</response>
        [HttpPost("register-first-prospection")]
        [RequestSizeLimit(20 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 20 * 1024 * 1024)]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Register first prospection",
            Description = "Registers the first prospection fields and uploads the signature image.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterFirstProspection([FromForm] FirstProspectionUploadDto dto)
        {
            try
            {
                var command = new RegisterFirstProspectionCommand
                {
                    Prospect = dto
                };

                var result = await _registerFirstProspectionHandler.Handle(command);

                return result.Success
                    ? Ok(new { message = result.Message, data = result.Data })
                    : BadRequest(new { message = result.Message });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while registering the first prospection." });
            }
        }

        /// <summary>
        /// Returns the most recent prospects (default top 20).
        /// </summary>
        /// <response code="200">Prospects returned successfully.</response>
        /// <response code="400">If the query fails.</response>
        [HttpGet("get-prospects")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get prospects", Description = "Returns the latest prospect records.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspects()
        {
            try
            {
                var result = await _getProspectsInfoHandler.Handle(new GetProspectsQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving prospect information." });
            }
        }

        /// <summary>
        /// Returns a paginated list of prospects assigned to an employee.
        /// </summary>
        /// <param name="employeeId">Employee identifier.</param>
        /// <param name="pageNumber">Requested page number.</param>
        /// <param name="pageSize">Requested page size.</param>
        /// <response code="200">Prospects returned successfully.</response>
        /// <response code="400">If the query fails.</response>
        [HttpGet("get-prospects-paginated-by-employee/{employeeId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get prospects by employee",
            Description = "Returns paginated prospects for the selected employee.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspectsPaginated(
            int employeeId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? filter = null,
            [FromQuery] string? employeeName = null,
            [FromQuery] string? prospectStatus = null,
            [FromQuery] string? phone = null,
            [FromQuery] string? name = null)
        {
            try
            {
                var query = new GetProspectsByEmployeeQuery
                {
                    EmployeeId = employeeId,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Filter = filter,
                    EmployeeName = employeeName,
                    ProspectStatus = prospectStatus,
                    Phone = phone,
                    Name = name
                };
                var result = await _getProspectsByEmployeeHandler.Handle(query);
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(
                    new { message = "An error occurred while retrieving paginated prospect information." });
            }
        }

        /// <summary>
        /// Registers full prospection data into an existing prospect and uploads supporting files.
        /// </summary>
        /// <param name="prospectId">Prospect identifier.</param>
        /// <param name="dto">Full prospection payload sent as multipart/form-data.</param>
        /// <response code="200">Full prospection registered successfully.</response>
        /// <response code="400">If validation fails or saving the prospect fails.</response>
        [HttpPut("complete_prospection/{prospectId}")]
        [RequestSizeLimit(100 * 1024 * 1024)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)] // 100 MB
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Add full prospection",
            Description = "Registers full prospection fields into an existing prospect and uploads supporting files.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddProspect(int prospectId, [FromForm] FullProspectionUploadDto dto)
        {
            try
            {
                if (prospectId <= 0)
                {
                    return BadRequest("ProspectId is required.");
                }

                if (dto.EmployeeId <= 0)
                {
                    return BadRequest("EmployeeId is required.");
                }

                if (!dto.WeekIncome.HasValue)
                {
                    return BadRequest("WeekIncome is required.");
                }

                // Collect raw files to pass to handler
                var files = new List<IFormFile>();
                if (dto.UrlFrontCardnumber != null) files.Add(dto.UrlFrontCardnumber);
                if (dto.UrlBackCardnumber != null) files.Add(dto.UrlBackCardnumber);
                if (dto.UrlDocEvidencia != null) files.Add(dto.UrlDocEvidencia);

                var command = new AddProspectCommand
                {
                    ProspectId = prospectId,
                    Prospect = dto,
                    Files = files
                };
                var result = await _addProspectHandler.Handle(command);

                return result.Success
                    ? Ok(result.Message)
                    : BadRequest(result.Message);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while adding the prospect." });
            }
        }

        /// <summary>
        /// Updates a prospect record and optional files.
        /// </summary>
        /// <param name="prospectId">Prospect identifier.</param>
        /// <param name="dto">Prospect payload sent as multipart/form-data.</param>
        /// <response code="200">Prospect updated successfully.</response>
        /// <response code="400">If validation fails or the update operation fails.</response>
        /// <summary>
        /// Updates a prospect record and optional files.
        /// </summary>
        /// <param name="prospectId">Prospect identifier.</param>
        /// <param name="dto">Prospect payload sent as multipart/form-data.</param>
        /// <response code="200">Prospect updated successfully.</response>
        /// <response code="400">If validation fails or the update operation fails.</response>
        [HttpPut("update/{prospectId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Update prospect",
            Description = "Updates prospect data and re-uploads files when provided.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateProspect(int prospectId, [FromForm] ProspectUploadDto dto)
        {
            try
            {
                var cedula = dto.IdentCardnumber;
                var filesToUpload = new List<(IFormFile file, string folder, string cedula)>();
                if (dto.UrlFrontCardnumber != null)
                {
                    if (string.IsNullOrWhiteSpace(cedula))
                    {
                        return BadRequest("IdentCardnumber is required when uploading files.");
                    }

                    filesToUpload.Add((dto.UrlFrontCardnumber, "cedula/frente", cedula));
                }

                if (dto.UrlBackCardnumber != null)
                {
                    if (string.IsNullOrWhiteSpace(cedula))
                    {
                        return BadRequest("IdentCardnumber is required when uploading files.");
                    }

                    filesToUpload.Add((dto.UrlBackCardnumber, "cedula/reverso", cedula));
                }

                if (dto.UrlDocEvidencia != null)
                {
                    if (string.IsNullOrWhiteSpace(cedula))
                    {
                        return BadRequest("IdentCardnumber is required when uploading files.");
                    }

                    filesToUpload.Add((dto.UrlDocEvidencia, "evidencias/negocio", cedula));
                }

                if (filesToUpload.Count > 0)
                {
                    foreach (var file in filesToUpload)
                    {
                        if (file.file == null)
                        {
                            return BadRequest("One of the files to upload is null.");
                        }
                    }
                }

                // Use UpdateFilesAsync to update (or skip) files and obtain URLs.
                List<string> urls = new();
                if (filesToUpload.Count > 0)
                {
                    urls = await _storage_provider.UpdateFilesAsync(filesToUpload);
                }

                CustomerFileDto? customerFile = null;
                if (urls.Count > 0)
                {
                    customerFile = new CustomerFileDto
                    {
                        IdentCardnumber = cedula ?? string.Empty,
                        UrlFrontCardnumber = urls.ElementAtOrDefault(0),
                        UrlBackCardnumber = urls.ElementAtOrDefault(1),
                        UrlDocEvidencia = urls.ElementAtOrDefault(2),
                        CreateAt = dto.CreateAt ?? DateTime.UtcNow
                    };
                }

                var prospectDto = new ProspectUpdateDto
                {
                    EmployeeId = dto.EmployeeId,
                    IdentCardnumber = dto.IdentCardnumber,
                    Names = dto.Names,
                    Surname = dto.Surname,
                    Zone = dto.Zone,
                    Phone = dto.Phone,
                    Amount = dto.Amount,
                    Income = dto.Income,
                    BussinesType = dto.BussinesType,
                    ProspectStatus = dto.ProspectStatus,
                    Comments = dto.Comments,
                    DateVisit = dto.DateVisit,
                    UpdateAt = dto.UpdateAt,
                    Active = dto.Active,
                    CustomerFiles = customerFile != null ? new List<CustomerFileDto> { customerFile } : null
                };
                var command = new UpdateProspectCommand
                {
                    ProspectId = prospectId,
                    Prospect = prospectDto
                };
                var result = await _updateProspectHandler.Handle(command);
                return result.Success
                    ? Ok(result.Message)
                    : BadRequest(result.Message);
            }
            catch (Exception e)
            {
                return BadRequest(new
                    { message = "An error occurred while updating the prospect.", details = e.Message });
            }
        }

        /// <summary>
        /// Converts a prospect into a customer record.
        /// </summary>
        /// <param name="prospectId">Prospect identifier.</param>
        /// <param name="dto">Conversion payload.</param>
        /// <response code="200">Prospect converted successfully.</response>
        /// <response code="400">If the conversion fails.</response>
        [HttpPost("convert-to-customer/{prospectId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Convert to customer",
            Description = "Creates a customer from an existing prospect.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ConvertToCustomer(int prospectId, [FromQuery] int employeeId)
        {
            try
            {
                var command = new ConvertToCustomerCommand
                {
                    ProspectId = prospectId,
                    EmployeeId = employeeId
                };
                var result = await _convertToCustomerHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = result.Message, data = result.Data });
                }

                return BadRequest(new { message = result.Message });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while converting the prospect to a customer." });
            }
        }

        /// <summary>
        /// Rejects a prospect with a provided reason.
        /// </summary>
        /// <param name="prospectId">Prospect identifier.</param>
        /// <param name="message">Reason payload.</param>
        /// <response code="200">Prospect rejected successfully.</response>
        /// <response code="400">If the rejection fails.</response>
        [HttpPost("reject-prospect/{prospectId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Reject prospect",
            Description = "Marks a prospect as rejected with a textual reason.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RejectProspect(int prospectId, [FromBody] RejectReasonDto message)
        {
            try
            {
                var command = new RejectProspectCommand
                {
                    ProspectId = prospectId,
                    Reason = message.reason ?? string.Empty
                };
                var result = await _rejectProspectHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Prospecto rechazado exitosamente." });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while rejecting the prospect." });
            }
        }

        /// <summary>
        /// Performs a logical delete on a prospect record.
        /// </summary>
        /// <param name="prospectId">Prospect identifier.</param>
        /// <response code="200">Prospect deleted successfully.</response>
        /// <response code="400">If the delete operation fails.</response>
        [HttpPost("delete/{prospectId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Delete prospect",
            Description = "Soft deletes the specified prospect (Active = 0).")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteProspect(int prospectId)
        {
            try
            {
                var command = new DeleteProspectCommand
                {
                    ProspectId = prospectId
                };
                var result = await _deleteProspectHandler.Handle(command);
                if (result.Success)
                {
                    return Ok(new { message = "Prospecto eliminado exitosamente." });
                }
                else
                {
                    return BadRequest(new { message = result.Message });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while deleting the prospect." });
            }
        }
    }
}
