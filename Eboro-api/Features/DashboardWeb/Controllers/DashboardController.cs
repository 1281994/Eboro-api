using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Eboro_api.Features.DashboardWeb.Services;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAttendedByPromoter;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAmountsApprovedVsPending;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsApprovedVsRejected;
using Eboro_api.Features.DashboardWeb.Services.Queries.ProspectsAmountsByZoneCurrentMonth;
using Microsoft.AspNetCore.Http;
using Swashbuckle.AspNetCore.Annotations;

namespace Eboro_api.Features.DashboardWeb.Controllers
{
    /// <summary>
    /// Exposes dashboard reporting endpoints for prospect and amount statistics.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IQueryHandler<ProspectsApprovedVsRejectedQuery, Responses> _prospectsApprovedVsRejectedHandler;
        private readonly IQueryHandler<ProspectsAttendedByPromoterQuery, List<ProspectsByPromoterResponse>> _prospectsAttendedByPromoterHandler;
        private readonly IQueryHandler<ProspectsAmountsApprovedVsPendingQuery, ProspectsAmountsResponse> _prospectsAmountsApprovedVsPendingHandler;
        private readonly IQueryHandler<ProspectsAmountsByZoneCurrentMonthQuery, List<ProspectsAmountsByZoneResponse>> _prospectsAmountsByZoneCurrentMonthHandler;

        public DashboardController(
            IQueryHandler<ProspectsApprovedVsRejectedQuery, Responses> prospectsApprovedVsRejectedHandler,
            IQueryHandler<ProspectsAttendedByPromoterQuery, List<ProspectsByPromoterResponse>> prospectsAttendedByPromoterHandler,
            IQueryHandler<ProspectsAmountsApprovedVsPendingQuery, ProspectsAmountsResponse> prospectsAmountsApprovedVsPendingHandler,
            IQueryHandler<ProspectsAmountsByZoneCurrentMonthQuery, List<ProspectsAmountsByZoneResponse>> prospectsAmountsByZoneCurrentMonthHandler
        )
        {
            _prospectsApprovedVsRejectedHandler = prospectsApprovedVsRejectedHandler;
            _prospectsAttendedByPromoterHandler = prospectsAttendedByPromoterHandler;
            _prospectsAmountsApprovedVsPendingHandler = prospectsAmountsApprovedVsPendingHandler;
            _prospectsAmountsByZoneCurrentMonthHandler = prospectsAmountsByZoneCurrentMonthHandler;
        }

        /// <summary>
        /// Retrieves the total prospects approved versus rejected.
        /// </summary>
        /// <response code="200">Statistics generated successfully.</response>
        /// <response code="400">If the report cannot be generated.</response>
        [HttpGet("prospects-approved-vs-rejected")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Prospects approved vs rejected", Description = "Returns counts of approved and rejected prospects.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspectsApprovedVsRejected()
        {
            try
            {
                var result = await _prospectsApprovedVsRejectedHandler.Handle(new ProspectsApprovedVsRejectedQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while generating the report." });
            }
        }

        /// <summary>
        /// Retrieves the top zones with approved amounts for the current month.
        /// </summary>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="400">If an error occurs while querying the data.</response>
        [HttpGet("prospects-amounts-by-zone-current-month")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Approved amounts by zone", Description = "Returns the top zones ordered by approved amounts in the current month.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspectsAmountsByZoneCurrentMonth()
        {
            try
            {
                var result = await _prospectsAmountsByZoneCurrentMonthHandler.Handle(new ProspectsAmountsByZoneCurrentMonthQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "An error occurred while generating the report.", error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves approved versus pending prospect amounts.
        /// </summary>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="400">If an error occurs while querying the data.</response>
        [HttpGet("prospects-amounts-approved-vs-pending")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Approved vs pending amounts", Description = "Returns aggregate approved and pending prospect amounts.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspectsAmountsApprovedVsPending()
        {
            try
            {
                var result = await _prospectsAmountsApprovedVsPendingHandler.Handle(new ProspectsAmountsApprovedVsPendingQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while generating the report." });
            }
        }

        /// <summary>
        /// Retrieves the prospect volume attended by each promoter.
        /// </summary>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="400">If an error occurs while querying the data.</response>
        [HttpGet("prospects-attended-by-promoter")]
        [Produces("application/json")]
        [SwaggerOperation(Summary = "Prospects attended by promoter", Description = "Returns a breakdown of prospects handled per promoter.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProspectsAttendedByPromoter()
        {
            try
            {
                var result = await _prospectsAttendedByPromoterHandler.Handle(new ProspectsAttendedByPromoterQuery());
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "An error occurred while generating the report." });
            }
        }
    }
}
