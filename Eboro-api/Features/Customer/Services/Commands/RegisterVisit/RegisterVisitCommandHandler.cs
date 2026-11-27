using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Customer.Services.Commands.RegisterVisit
{
    public class RegisterVisitCommandHandler : ICommandHandler<RegisterVisitCommand>
    {
        private readonly BoroContext _context;
        public RegisterVisitCommandHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<CommandResult> Handle(RegisterVisitCommand command, CancellationToken cancellationToken = default)
        {
            try
            {
                // Create a new Visit entity and let the database generate WaypointHistoryId
                var visit = new Shared.BaseModels.CustomerVisitHistory
                {
                    WaypointId = command.waypointId,
                    VisitStatus = command.visitStatus,
                    Notes = command.notes?.ToUpper(),
                    CreatedAt = command.created,
                    UpdateAt = command.updated
                };

                // 1. Save visit first
                await _context.CustomerVisitHistories.AddAsync(visit, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                // 2. After saving, determine the route that contains this waypoint
                var routeId = await _context.CustomerRoutePoints
                    .Where(crp => crp.WaypointId == command.waypointId)
                    .Select(crp => crp.RouteId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (routeId != 0)
                {
                    // Get all waypoint ids for the route
                    var routeWaypointIds = await _context.CustomerRoutePoints
                        .Where(crp => crp.RouteId == routeId)
                        .Select(crp => crp.WaypointId)
                        .ToListAsync(cancellationToken);

                    if (routeWaypointIds.Count > 0)
                    {
                        // Count distinct waypoints that have at least one visit
                        var visitedWaypointsCount = await _context.CustomerVisitHistories
                            .Where(h => routeWaypointIds.Contains(h.WaypointId))
                            .Select(h => h.WaypointId)
                            .Distinct()
                            .CountAsync(cancellationToken);

                        // Determine new status: if all visited -> Completada, otherwise En progreso
                        var newStatus = visitedWaypointsCount >= routeWaypointIds.Count ? "Completada" : "En progreso";

                        var route = await _context.RouteAssignments
                            .FirstOrDefaultAsync(r => r.RouteId == routeId, cancellationToken);

                        if (route != null && !string.Equals(route.RouteStatus, newStatus, StringComparison.OrdinalIgnoreCase))
                        {
                            route.RouteStatus = newStatus;
                            route.UpdateAt = visit.UpdateAt ?? DateTime.UtcNow;
                            await _context.SaveChangesAsync(cancellationToken);
                        }
                    }
                }

                return CommandResult.Ok("Visit registered successfully.");
            }
            catch (Exception)
            {
                return CommandResult.Fail("An error occurred while registering the visit.");
            }
        }
    }
}
