using Eboro_api.Features.FastSearch.Models;
using Eboro_api.Features.FastSearch.Services;
using Eboro_api.Features.FastSearch.Services.Queries;
using Eboro_api.Shared.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eboro_api.Features.FastSearch.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class FastSearchController : ControllerBase
    {
        private readonly IQueryHandler<FastSearchQuery, FastSearchResponse> _queryHandler;
        public FastSearchController(IQueryHandler<FastSearchQuery, FastSearchResponse> queryHandler)
        {
            _queryHandler = queryHandler;
        }
        [HttpGet("get-fast-search")]
        public async Task<IActionResult> FastSearch([FromQuery] SearchQueryDto? query)
        {
            if (query == null || string.IsNullOrWhiteSpace(query.IdentCardNumber))
            {
                return BadRequest("IdentCardNumber is required.");
            }
            else if (query.IdentCardNumber.Length != 16)
            {
                return BadRequest("IdentCardNumber must be 16 characters long.");
            }

            var result = await _queryHandler.Handle(new FastSearchQuery
            {
                IdentCardNumber = query.IdentCardNumber
            });

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}
