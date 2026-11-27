using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Eboro_api.Features.Employee.Models
{
    public class CustomerRoutePointDto
    {
        // customer route points will be added in the handler
        [ValidateNever]
        public string? customerFullName { get; set; }
        [ValidateNever]
        public string? IdentCardnumber { get; set; } 

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public long OrderNumber { get; set; }

        public int EstimatedDurationMinutes { get; set; }

        public decimal? EstimatedDistanceKm { get; set; }

        public DateTimeOffset? VisitedAt { get; set; } = null;
    }
}
