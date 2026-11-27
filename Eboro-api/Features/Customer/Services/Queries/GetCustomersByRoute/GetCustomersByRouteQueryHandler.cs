using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;

namespace Eboro_api.Features.Customer.Services.Queries.GetCustomersByRoute
{
    public class GetCustomersByRouteQueryHandler : IQueryHandler<GetCustomersByRouteQuery, List<CustomerInfoByRouteResponse>>
    {
        private readonly BoroContext _context;

        public GetCustomersByRouteQueryHandler(BoroContext context)
        {
            _context = context;
        }
        public Task<List<CustomerInfoByRouteResponse>> Handle(GetCustomersByRouteQuery query, CancellationToken cancellationToken = default)
        {
            var customerByRoute = _context.Customers
            .Where(c => _context.CustomerRoutePoints.Any(crp =>
            crp.RouteId == query.routeId &&  // 1. Coincidencia por ID de Ruta
            crp.Latitude == c.Latitude &&      // 2. Coincidencia por Latitud
            crp.Longitude == c.Longitude       // 3. Coincidencia por Longitud
            ))
            .ToList(); // Ejecuta la consulta

            // return a list of CustomerInfoByRouteResponse
            var response = customerByRoute.Select(c => new CustomerInfoByRouteResponse
            {
                customerId = c.CustomerId,
                customerName = $"{c.Names} {c.Surnames}",
                latitude = c.Latitude ?? 0,
                longitude = c.Longitude ?? 0,
                IdentCardnumber = c.IdentCardnumber ?? "N/A",
                Names = c.Names,
                Surnames = c.Surnames,
                Email = c.Email,
                Address = c.Address
            }).ToList();

            return Task.FromResult(response);
        }
    }
}
