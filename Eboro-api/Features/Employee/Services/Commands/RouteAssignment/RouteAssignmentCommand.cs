using Eboro_api.Features.Employee.Models;

namespace Eboro_api.Features.Employee.Services.Commands.RouteAssignment
{
    public class RouteAssignmentCommand
    {
        public int EmployeeId { get; set; }
        public required string RouteName { get; set; }
        public required string Description { get; set; }
        public required string Priority { get; set; }
        public required string Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public DateOnly ProgrammedAt { get; set; }
        public short Active { get; set; }
        public required List<CustomerRoutePointDto> RoutePoints { get; set; }
    }

}
