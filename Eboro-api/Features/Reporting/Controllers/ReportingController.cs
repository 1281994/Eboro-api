using Eboro_api.Features.Reporting.Services;
using Eboro_api.Features.Reporting.Services.Queries.GetProspectsSummaryQuery;
using Eboro_api.Features.Reporting.Services.Queries.GetCustomersApprovedByZoneQuery;
using Eboro_api.Features.Reporting.Services.Queries.GetProspectsRejectedByZoneQuery;
using Eboro_api.Features.Reporting.Services.Queries.GetCustomerByZoneGeoQuery;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.Reporting.Controllers
{
    /// <summary>
    /// Provides analytical reporting endpoints for customers and prospects.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ReportingController : ControllerBase
    {
        private readonly IQueryHandler<GetProspectsSummaryQuery, ProspectsSummaryResponse> _getProspectsSummaryQueryHandler;
        private readonly IQueryHandler<GetCustomersApprovedByZoneQuery, CustomersApprovedByZoneResponse> _getCustomersApprovedByZoneHandler;
        private readonly IQueryHandler<GetProspectsRejectedByZoneQuery, CustomersRejectedByZoneResponse> _getProspectsRejectedByZoneHandler;
        private readonly IQueryHandler<GetCustomerByZoneGeoQuery, GetCustomerByZoneGeoResponse> _getCustomerByZoneGeoHandler;

        public ReportingController(
            IQueryHandler<GetProspectsSummaryQuery, ProspectsSummaryResponse> getProspectsSummaryQueryHandler,
            IQueryHandler<GetCustomersApprovedByZoneQuery, CustomersApprovedByZoneResponse> getCustomersApprovedByZoneHandler,
            IQueryHandler<GetProspectsRejectedByZoneQuery, CustomersRejectedByZoneResponse> getProspectsRejectedByZoneHandler,
            IQueryHandler<GetCustomerByZoneGeoQuery, GetCustomerByZoneGeoResponse> getCustomerByZoneGeoHandler)
        {
            _getProspectsSummaryQueryHandler = getProspectsSummaryQueryHandler;
            _getCustomersApprovedByZoneHandler = getCustomersApprovedByZoneHandler;
            _getProspectsRejectedByZoneHandler = getProspectsRejectedByZoneHandler;
            _getCustomerByZoneGeoHandler = getCustomerByZoneGeoHandler;
        }

        /// <summary>
        /// Returns the total prospects, approved, and rejected counts for a date range.
        /// </summary>
        /// <param name="startDate">Start date of the report window.</param>
        /// <param name="endDate">End date of the report window.</param>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="400">If validation fails or the report cannot be generated.</response>
        [HttpGet("prospect-report")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Prospect summary", Description = "Returns aggregated counts of prospects, approvals, and rejections within a range.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspectsSummary([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                if (endDate < startDate)
                    return BadRequest(new { message = "endDate must be greater than or equal to startDate" });

                var query = new GetProspectsSummaryQuery(startDate, endDate);
                var result = await _getProspectsSummaryQueryHandler.Handle(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "An error occurred while generating the report.", error = ex.Message });
            }
        }

        /// <summary>
        /// Returns the number of customers approved per zone in a date range.
        /// </summary>
        /// <param name="startDate">Start date filter.</param>
        /// <param name="endDate">End date filter.</param>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="400">If validation fails or the report cannot be generated.</response>
        [HttpGet("customers-approved-by-zone")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Customers approved by zone", Description = "Returns approved customers grouped by zone within the given range.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCustomersApprovedByZone([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                if (endDate < startDate)
                    return BadRequest(new { message = "endDate must be greater than or equal to startDate" });

                var query = new GetCustomersApprovedByZoneQuery(startDate, endDate);
                var result = await _getCustomersApprovedByZoneHandler.Handle(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "An error occurred while generating the report.", error = ex.Message });
            }
        }

        /// <summary>
        /// Returns the rejected prospects per zone for a date range.
        /// </summary>
        /// <param name="startDate">Start date filter.</param>
        /// <param name="endDate">End date filter.</param>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="400">If validation fails or the report cannot be generated.</response>
        [HttpGet("prospects-rejected-by-zone")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Prospects rejected by zone", Description = "Returns rejected prospects grouped by zone within the given range.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspectsRejectedByZone([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                if (endDate < startDate)
                    return BadRequest(new { message = "endDate must be greater than or equal to startDate" });

                var query = new GetProspectsRejectedByZoneQuery(startDate, endDate);
                var result = await _getProspectsRejectedByZoneHandler.Handle(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "An error occurred while generating the report.", error = ex.Message });
            }
        }

        /// <summary>
        /// Returns customers by zone grouped by georeference status.
        /// </summary>
        /// <param name="employeeId">Employee identifier used for filtering.</param>
        /// <param name="estado">Optional georeference status filter.</param>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="400">If the query fails.</response>
        [HttpGet("customers-by-zone-geo")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Customers by zone geo", Description = "Returns customers grouped by zone and georeference state.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCustomersByZoneGeo([FromQuery] int employeeId, [FromQuery] string? estado)
        {
            try
            {
                var query = new GetCustomerByZoneGeoQuery(employeeId, estado);
                var result = await _getCustomerByZoneGeoHandler.Handle(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "An error occurred while generating the report.", error = ex.Message });
            }
        }

    }
}
