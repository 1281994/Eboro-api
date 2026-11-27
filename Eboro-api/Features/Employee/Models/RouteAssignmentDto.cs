using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.Employee.Models
{
    public class RouteAssignmentDto
    {
        [Required]
        public int? EmployeeId { get; set; } = null!;
        public int RouteCode { get; set; } = 100;
        [Required]
        public string? RouteName { get; set; } = null!;
        public string? Description { get; set; } 
        [Required]
        public required string Priority { get; set; }
        [Required]
        public required string Status { get; set; } 
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; } = null;
        [Required]
        public DateOnly ProgrammedAt { get; set; }
        [Required]
        public short Active { get; set; }
        [Required]
        public List<CustomerRoutePointDto> CustomerRoutePoints { get; set; } = new();
    }
}
