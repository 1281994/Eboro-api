using Eboro_api.Features.Customer.Models;
using Eboro_api.Features.Customer.Services.Commands.DeleteCustomer;
using Eboro_api.Features.Customer.Services.Commands.RegisterVisit;
using Eboro_api.Features.Customer.Services.Commands.TransferCustomer;
using Eboro_api.Features.Customer.Services.Commands.UpdateCustomerLocation;
using Eboro_api.Features.Customer.Services.Commands.UpdateInfoAndFiles;
using Eboro_api.Features.Customer.Services.Queries;
using Eboro_api.Features.Customer.Services.Queries.GetByEmployee;
using Eboro_api.Features.Customer.Services.Queries.getCustomerInfo;
using Eboro_api.Infrastructure.Providers.Storage;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.Customer.Controllers
{
    /// <summary>
    /// Exposes customer management endpoints such as listing, location updates, file uploads, visits, and deletions.
    /// </summary>
    [ApiController]
    //[Authorize] // Protect all endpoints
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICommandHandler<UpdateCustomerLocationCommand> _updateCustomerLocationCommandHandler;

        private readonly IQueryHandler<GetCustomerByEmployeeQuery, CustomersByEmployeeResponse>
            _getCustomerByEmployeeQueryHandler;

        private readonly IQueryHandler<GetCustomerInfoQuery, List<CustomerInfoResponse>> _getCustomerInfoQueryHandler;
        private readonly ICommandHandler<RegisterVisitCommand> _registerVisitCommandHandler;
        private readonly ICommandHandler<DeleteCustomerCommand> _deleteCustomerCommandHandler;
        private readonly ICommandHandler<TransferCustomerCommand> _transferCustomerCommandHandler;

        // use handler for persisting files/info and provider for uploads
        private readonly IStorageProvider _storageProvider;
        private readonly ICommandHandler<UpdateFilesAndInfoCommand> _updateFilesAndInfoCommandHandler;

        public CustomerController(
            ICommandHandler<UpdateCustomerLocationCommand> updateCustomerLocationCommandHandler,
            IQueryHandler<GetCustomerByEmployeeQuery, CustomersByEmployeeResponse> getCustomerByEmployeeQueryHandler,
            IQueryHandler<GetCustomerInfoQuery, List<CustomerInfoResponse>> getCustomerInfoQueryHandler,
            ICommandHandler<RegisterVisitCommand> registerVisitCommandHandler,
            ICommandHandler<DeleteCustomerCommand> deleteCustomerCommandHandler,
            ICommandHandler<UpdateFilesAndInfoCommand> updateFilesAndInfoCommandHandler,
            ICommandHandler<TransferCustomerCommand> transferCustomerCommandHandler,
            IStorageProvider storageProvider
        )
        {
            _updateCustomerLocationCommandHandler = updateCustomerLocationCommandHandler;
            _getCustomerByEmployeeQueryHandler = getCustomerByEmployeeQueryHandler;
            _getCustomerInfoQueryHandler = getCustomerInfoQueryHandler;
            _registerVisitCommandHandler = registerVisitCommandHandler;
            _deleteCustomerCommandHandler = deleteCustomerCommandHandler;
            _updateFilesAndInfoCommandHandler = updateFilesAndInfoCommandHandler;
            _transferCustomerCommandHandler = transferCustomerCommandHandler;
            _storageProvider = storageProvider;
        }

        /// <summary>
        /// Returns a paginated list of customers assigned to the specified employee.
        /// </summary>
        /// <param name="employeeId">Employee identifier.</param>
        /// <param name="pageNumber">Page index to retrieve.</param>
        /// <param name="pageSize">Page size to use.</param>
        /// <response code="200">Returns the paginated list of customers.</response>
        /// <response code="400">If the request parameters are invalid.</response>
        [HttpGet("list-customers-paginated-by-employee/{employeeId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "List customers by employee",
            Description = "Returns paginated customers for a specific employee.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ListCustomers(
            int employeeId,
            int pageNumber = 1,
            int pageSize = 20,
            string? filter = null,
            [FromQuery] string? address = null,
            [FromQuery] string? zone = null,
            [FromQuery] string? phoneNumber = null,
            [FromQuery] string? name = null)
        {
            var query = new GetCustomerByEmployeeQuery
            {
                EmployeeId = employeeId,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Filter = filter,
                Address = address,
                Zone = zone,
                PhoneNumber = phoneNumber,
                Name = name
            };

            var result = await _getCustomerByEmployeeQueryHandler.Handle(query);

            return Ok(result);
        }

        /// <summary>
        /// Retrieves all customer information, including location data.
        /// </summary>
        /// <response code="200">Returns the complete list of customers with their location details.</response>
        /// <response code="400">If an error occurs while retrieving customer information.</response>
        [HttpGet("get-customer-info")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Get customers info",
            Description = "Returns the complete list of customers with their location details.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllCustomerInfo()
        {
            try
            {
                var result = await _getCustomerInfoQueryHandler.Handle(new GetCustomerInfoQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while retrieving customer information." });
            }
        }

        /// <summary>
        /// Updates the latitude and longitude for a given customer.
        /// </summary>
        /// <param name="customerId">Identifier of the customer to update.</param>
        /// <param name="request">Payload containing the new coordinates.</param>
        /// <response code="200">If the customer location is updated successfully.</response>
        /// <response code="400">If the provided data is invalid or update fails.</response>
        /// <response code="404">If the customer is not found.</response>
        [HttpPut("update-customer-location/{customerId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Update customer location",
            Description = "Updates the coordinates for the specified customer.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCustomerLocation(int customerId,
            [FromBody] LocationUpdateRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var command = new UpdateCustomerLocationCommand
                {
                    CustomerId = customerId,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    UpdateAt = request.UpdateAt
                };

                var result = await _updateCustomerLocationCommandHandler.Handle(command);

                if (result.Success) return Ok(new { message = "Customer location updated successfully." });

                if (result.Message.Contains("not found")) return NotFound(new { message = "Customer not found." });
                return BadRequest(ModelState);
            }
            catch (Exception)
            {
                return BadRequest(ModelState);
            }
        }

        /// <summary>
        /// Uploads and persists customer files as well as contact information.
        /// </summary>
        /// <param name="customerId">Customer identifier.</param>
        /// <param name="dto">Form-data payload containing optional files and data.</param>
        /// <response code="200">If the files and info are processed successfully.</response>
        /// <response code="400">If the provided data is invalid or an error occurs during processing.</response>
        [HttpPut("Update-filesAndInfo/{customerId}")]
        [RequestSizeLimit(100 * 1024 * 1024)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)] // 100 MB
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Upload customer files",
            Description = "Uploads files using multipart/form-data and updates customer info.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UploadClientFiles(int customerId, [FromForm] CustomerUpdateDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Request body is required (form-data)." });

            // identCardnumber is required to compose storage keys; if not provided we cannot upload files.
            if (string.IsNullOrWhiteSpace(dto.IdentCardnumber) && (dto.UrlFrontCardnumber != null ||
                                                                   dto.UrlBackCardnumber != null ||
                                                                   dto.UrlDocEvidencia != null ||
                                                                   (dto.FilesHistory != null &&
                                                                    dto.FilesHistory.Count != 0)))
            {
                return BadRequest(
                    new { message = "identCardnumber is required in the form body when uploading files." });
            }

            try
            {
                // Prepare files to upload only when present (if null -> no upload, no storage change)
                var filesToUpload = new List<(IFormFile file, string folder, string cedula)>();
                var order = new List<string>();
                if (dto.UrlFrontCardnumber != null)
                {
                    filesToUpload.Add((dto.UrlFrontCardnumber, "cedula/frente", dto.IdentCardnumber!));
                    order.Add("front");
                }

                if (dto.UrlBackCardnumber != null)
                {
                    filesToUpload.Add((dto.UrlBackCardnumber, "cedula/reverso", dto.IdentCardnumber!));
                    order.Add("back");
                }

                if (dto.UrlDocEvidencia != null)
                {
                    filesToUpload.Add((dto.UrlDocEvidencia, "evidencias/negocio", dto.IdentCardnumber!));
                    order.Add("evidence");
                }

                // Prepare history files separately
                var historyFilesToUpload = new List<(IFormFile file, string folder, string cedula)>();
                if (dto.FilesHistory != null && dto.FilesHistory.Count != 0)
                {
                    foreach (var file in dto.FilesHistory)
                    {
                        if (file != null)
                        {
                            historyFilesToUpload.Add((file, "historial", dto.IdentCardnumber!));
                        }
                    }
                }

                // Resulting URL mapping
                string? frontUrl = null, backUrl = null, evidenceUrl = null;
                var historyUrls = new List<string>();

                if (filesToUpload.Count != 0)
                {
                    List<string> resultingUrls;
                    try
                    {
                        resultingUrls = await _storageProvider.UpdateFilesAsync(filesToUpload);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { message = "Error uploading primary files.", detail = ex.Message });
                    }

                    if (resultingUrls != null && resultingUrls.Count != 0)
                    {
                        // map resulting urls back to named fields according to order
                        for (int i = 0; i < order.Count && i < resultingUrls.Count; i++)
                        {
                            var key = order[i];
                            var url = resultingUrls[i];
                            if (key == "front") frontUrl = url;
                            else if (key == "back") backUrl = url;
                            else if (key == "evidence") evidenceUrl = url;
                        }
                    }
                }

                if (historyFilesToUpload.Count != 0)
                {
                    // Use UploadFilesAsync for history items to always create new objects (new keys)
                    // ensure cedula is non-null to avoid provider issues
                    var safeHistoryFiles = historyFilesToUpload
                        .Where(t => t.file != null)
                        .Select(t => (t.file, t.folder, t.cedula ?? string.Empty));

                    historyUrls = await _storageProvider.UploadFilesAsync(safeHistoryFiles);
                }

                // Build command to persist info & files. Only include CustomerFiles if we actually got some URLs.
                var cmd = new UpdateFilesAndInfoCommand
                {
                    CustomerId = customerId,
                    EmployeeId = dto.EmployeeId,
                    IdentCardnumber = dto.IdentCardnumber,
                    Names = dto.Names ?? "N/A",
                    Surnames = dto.Surnames ?? "N/A",
                    Email = dto.Email,
                    Address = dto.Address ?? "N/A",
                    Neighborhood = dto.Neighborhood ?? "N/A",
                    Zone = dto.Zone,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    PhoneNumbers = dto.PhoneNumbers,
                    CreatedAt = dto.CreatedAt,
                    UpdateAt = dto.UpdateAt,
                    DocumentType = dto.DocumentType,
                    IssueDate = dto.IssueDate,
                    ExpirationDate = dto.ExpirationDate,
                    PersonType = dto.PersonType,
                    Nationality = dto.Nationality,
                    Profession = dto.Profession,
                    BirthDate = dto.BirthDate,
                    BranchId = dto.BranchId,
                    AreaId = dto.AreaId,
                    MaritalStatusId = dto.MaritalStatusId,
                    CustomerClassificationId = dto.CustomerClassificationId,
                    Active = dto.Active
                };

                var filesList = new List<CustomerFileDto>();

                if (frontUrl != null || backUrl != null || evidenceUrl != null)
                {
                    filesList.Add(new CustomerFileDto
                    {
                        IdentCardnumber = dto.IdentCardnumber ?? string.Empty,
                        UrlFrontCardnumber = frontUrl,
                        UrlBackCardnumber = backUrl,
                        UrlDocEvidencia = evidenceUrl,
                        CreateAt = dto.CreateAt ?? DateTime.UtcNow,
                        IsHistory = false
                    });
                }

                // Add each history URL as its own CustomerFileDto entry; mark IsHistory = true so handler always inserts a new record
                if (historyUrls.Count != 0)
                {
                    foreach (var url in historyUrls)
                    {
                        if (string.IsNullOrWhiteSpace(url)) continue;

                        filesList.Add(new CustomerFileDto
                        {
                            IdentCardnumber = dto.IdentCardnumber ?? string.Empty,
                            UrlFrontCardnumber = null,
                            UrlBackCardnumber = null,
                            UrlDocEvidencia = url,
                            CreateAt = dto.CreateAt ?? DateTime.UtcNow,
                            IsHistory = true
                        });
                    }
                }

                if (filesList.Count != 0)
                {
                    cmd.Files = filesList;
                }

                var handlerResult = await _updateFilesAndInfoCommandHandler.Handle(cmd);
                if (!handlerResult.Success) return BadRequest(new { message = handlerResult.Message });

                return Ok(new
                {
                    message = "Info and files processed successfully.",
                    urls = new { front = frontUrl, back = backUrl, evidence = evidenceUrl, history = historyUrls }
                });
            }
            catch (Exception ex)
            {
                // return a bit more context to help debugging
                return BadRequest(new
                    { message = "An error occurred while processing files/info.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Registers a visit for the given waypoint.
        /// </summary>
        /// <param name="waypointId">Waypoint identifier.</param>
        /// <param name="dto">Visit information payload.</param>
        /// <response code="200">If the visit is registered successfully.</response>
        /// <response code="400">If the provided data is invalid or registration fails.</response>
        [HttpPost("register-visit/{waypointId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Register visit", Description = "Creates a visit entry for the provided waypoint.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterVisit(int waypointId, [FromBody] RegisterVisitDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var command = new RegisterVisitCommand
                {
                    waypointId = waypointId,
                    visitStatus = dto.VisitStatus,
                    notes = dto.Notes,
                    created = dto.Created,
                    updated = dto.Updated
                };
                var result = await _registerVisitCommandHandler.Handle(command);
                if (result.Success) return Ok(new { message = "Visit registered successfully." });
                return BadRequest(new { message = "An error occurred while registering the visit." });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while registering the visit." });
            }
        }

        /// <summary>
        /// Soft-deletes a customer by setting their Active flag to false.
        /// </summary>
        /// <param name="customerId">Customer identifier.</param>
        /// <response code="200">If the customer is deleted successfully.</response>
        /// <response code="400">If the deletion fails.</response>
        [HttpPost("delete/{customerId}")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Delete customer",
            Description = "Performs a logical delete (Active = 0) for the specified customer.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteCustomer(int customerId)
        {
            try
            {
                var command = new DeleteCustomerCommand { CustomerId = customerId };
                var result = await _deleteCustomerCommandHandler.Handle(command);
                if (result.Success) return Ok(new { message = "Customer deleted successfully." });
                return BadRequest(new { message = result.Message });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while deleting the customer." });
            }
        }

        /// <summary>
        /// Transfers a customer to a different employee.
        /// </summary>
        /// <param name="dto">Transfer information payload.</param>
        /// <response code="200">If the customer is transferred successfully.</response>
        /// <response code="400">If the transfer fails.</response>
        [HttpPost("transfer-customer")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Transfer customers", Description = "Transfers customers to a different employee.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> TransferCustomer([FromForm] TransferCustomerDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var command = new TransferCustomerCommand
                {
                    CurrentEmployeeId = dto.FromEmployeeId,
                    NewEmployeeId = dto.ToEmployeeId,
                    Reason = dto.Reason
                };
                var result = await _transferCustomerCommandHandler.Handle(command);
                if (result.Success) return Ok(new { message = "Customers transferred successfully." });
                return BadRequest(new { message = result.Message });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while transferring customers." });
            }
        }
    }
}
