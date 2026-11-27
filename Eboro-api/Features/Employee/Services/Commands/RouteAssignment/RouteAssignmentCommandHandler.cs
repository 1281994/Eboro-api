using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;

namespace Eboro_api.Features.Employee.Services.Commands.RouteAssignment
{
    public class RouteAssignmentCommandHandler : ICommandHandler<RouteAssignmentCommand>
    {
        public readonly BoroContext _context;
        public RouteAssignmentCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<CommandResult> Handle(RouteAssignmentCommand command, CancellationToken cancellationToken = default)
        {
           
            try
            {
                // create route assignment and let database generate RouteCode using sequence/default
                var routeAssignment = new Shared.BaseModels.RouteAssignment
                {
                    EmployeeId = command.EmployeeId,
                    Name = command.RouteName.ToUpper(),
                    Description = command.Description.ToUpper(),
                    Priority = command.Priority,
                    RouteStatus = command.Status,
                    CreateAt = command.CreatedAt.UtcDateTime,
                    UpdateAt = command.UpdatedAt.UtcDateTime,
                    ProgrammedAt = command.ProgrammedAt,
                    Active = command.Active
                };
                _context.RouteAssignments.Add(routeAssignment);
                // save to get generated RouteId and DB defaults (RouteCode)
                await _context.SaveChangesAsync(cancellationToken);

                // for each route point in command.RoutePoints create a new CustomerRoutePoint and add it to the database
                foreach (var point in command.RoutePoints)
                {
                    var customerRoutePoint = new Shared.BaseModels.CustomerRoutePoint
                    {
                        RouteId = routeAssignment.RouteId,
                        Latitude = point.Latitude,
                        Longitude = point.Longitude,
                        OrderNumber = point.OrderNumber,
                        EstimatedDurationMinutes = point.EstimatedDurationMinutes,
                        EstimatedDistanceKm = point.EstimatedDistanceKm,
                        VisitedAt = point.VisitedAt.HasValue ? point.VisitedAt.Value.UtcDateTime : (DateTime?)null
                    };
                    _context.CustomerRoutePoints.Add(customerRoutePoint);
                }
                await  _context.SaveChangesAsync(cancellationToken);

                return CommandResult.Ok("Route assignment created successfully.");
            }
            catch (Exception ex)
            {
                return CommandResult.Fail($"An error occurred while creating the route assignment: {ex.Message}");
            }
        }
    }
}
