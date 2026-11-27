using Eboro_api.Features.Customer.Services.Queries;
using Eboro_api.Features.Employee.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Queries.GetEmployeeRoutes
{
    public class GetEmployeeRoutesQueryHandler : IQueryHandler<GetEmployeeRoutesQuery, List<EmployeeRoutesResponse>>
    {
        private readonly BoroContext _context;

        public GetEmployeeRoutesQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeRoutesResponse>> Handle(GetEmployeeRoutesQuery query, CancellationToken cancellationToken = default)
        {
            // 1. Obtener todas las rutas del empleado con sus puntos
            var employeeRoutes = await _context.RouteAssignments
                .AsNoTracking()
                // ordenar de manera descendente por RouteId para que las rutas más recientes aparezcan primero
                .OrderByDescending(r => r.RouteId)
                .Where(r => r.EmployeeId == query.EmployeeId)
                .Include(r => r.CustomerRoutePoints) // Cargar puntos para tener las coordenadas y WaypointId
                .ToListAsync(cancellationToken);

            // 2. Iterar sobre las rutas (esto es en memoria, no hay forma de evitarlo)
            var response = new List<EmployeeRoutesResponse>();

            foreach (var route in employeeRoutes)
            {
                // 3. Obtener los WaypointIds de los puntos de esta ruta
                var routeWaypointIds = route.CustomerRoutePoints.Select(crp => crp.WaypointId).ToList();

                // 4. Obtener todos los CustomerRoutePoints de la ruta y unirlos con su Historial de Visitas
                //    (Aquí no se necesitan los clientes aún)
              
                var pointsWithHistory = await _context.CustomerRoutePoints
                    .AsNoTracking()
                    .Where(crp => crp.RouteId == route.RouteId)
                    // Usamos Select para proyectar un objeto que incluye la unión implícita
                    .Select(crp => new
                    {
                        // 1. Obtener el Cliente que coincide con las coordenadas de este Punto de Ruta (crp)
                        Customer = _context.Customers
                            .FirstOrDefault(c => c.Latitude == crp.Latitude && c.Longitude == crp.Longitude),

                        RoutePoint = crp,

                        // 2. Obtener el Historial de Visitas asociado a este WaypointId
                        VisitHistory = _context.CustomerVisitHistories
                            .Where(h => h.WaypointId == crp.WaypointId)
                            .ToList()
                    })
                    // Filtrar los casos donde no se encontró ningún cliente coincidente por coordenadas
                    .Where(item => item.Customer != null)
                    .ToListAsync(cancellationToken);

                // 5. Mapear y construir la respuesta
                var customerByRoute = pointsWithHistory.Select(item =>
                {
                    var customerHistoryResponse = item.VisitHistory
                        .OrderByDescending(h => h.WaypointHistoryId)
                        .Select(h => new customerVisitHistoryDto
                        {
                            WaypointHistoryId = h.WaypointHistoryId,
                            WaypointId = h.WaypointId,
                            VisitStatus = h.VisitStatus ?? "N/A",
                            Notes = h.Notes ?? "N/A",
                            Created = h.CreatedAt,
                            Updated = h.UpdateAt
                        })
                        .ToList();

                    return new CustomerInfoByRouteResponse
                    {
                        WaypointId = item.RoutePoint.WaypointId,
                        distanceKm = item.RoutePoint.EstimatedDistanceKm != null ? (int)item.RoutePoint.EstimatedDistanceKm : 0,
                        durationMinutes = item.RoutePoint.EstimatedDurationMinutes,
                        customerId = item.Customer.CustomerId,
                        customerName = $"{item.Customer.Names} {item.Customer.Surnames}",
                        latitude = item.Customer.Latitude ?? 0,
                        longitude = item.Customer.Longitude ?? 0,
                        IdentCardnumber = item.Customer.IdentCardnumber ?? "N/A",
                        Names = item.Customer.Names,
                        Surnames = item.Customer.Surnames,
                        Email = item.Customer.Email,
                        Address = item.Customer.Address,
                        customerVisitHistory = customerHistoryResponse
                    };
                }).ToList();

                response.Add(new EmployeeRoutesResponse
                {
                    RouteId = route.RouteId,
                    RouteCode = route.RouteCode,
                    RouteName = route.Name,
                    Description = route.Description,
                    Priority = route.Priority,
                    Status = route.RouteStatus,
                    CreateAt = route.CreateAt,
                    UpdateAt = route.UpdateAt,
                    ProgrammedAt = route.ProgrammedAt,
                    Active = route.Active,
                    customerByRoute = customerByRoute,
                });
            }

            return response;
        }

    }
}
