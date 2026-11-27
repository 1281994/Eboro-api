using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Reporting.Services.Queries.GetCustomerByZoneGeoQuery
{
    public class GetCustomerByZoneGeoQueryHandler : IQueryHandler<GetCustomerByZoneGeoQuery, GetCustomerByZoneGeoResponse>
    {
        private readonly BoroContext _context;

        public GetCustomerByZoneGeoQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<GetCustomerByZoneGeoResponse> Handle(GetCustomerByZoneGeoQuery query, CancellationToken cancellationToken = default)
        {
            try
            {
                // If neither employeeId nor estado provided, default estado to "Georeferenciado" and include all employees
                var estado = string.IsNullOrWhiteSpace(query.Estado) ? null : query.Estado.Trim();
                var noEmployee = query.EmployeeId == 0;


                // Build base join between prospects and customers similar to the DB function
                var q =
                    from p in _context.Prospects
                    where p.Active == 1 && (noEmployee || p.EmployeeId == query.EmployeeId)
                    join c in _context.Customers
                        on p.IdentCardnumber equals c.IdentCardnumber into cj
                    from c in cj.DefaultIfEmpty()
                    where c.Active == 1
                    select new {
                        Prospect = p,
                        Customer = c
                    };

                // Apply estado filter if provided
                if (!string.IsNullOrEmpty(estado))
                {
                    if (estado.Equals("Georeferenciado", StringComparison.OrdinalIgnoreCase))
                    {
                        q = q.Where(x => x.Customer != null && x.Customer.Latitude != null && x.Customer.Longitude != null
                                         && Math.Abs((double)(x.Customer.Latitude ?? 0)) > 0
                                         && Math.Abs((double)(x.Customer.Longitude ?? 0)) > 0);
                    }
                    else if (estado.Equals("No georeferenciado", StringComparison.OrdinalIgnoreCase))
                    {
                        q = q.Where(x => x.Customer == null || x.Customer.Latitude == null || x.Customer.Longitude == null
                                         || Math.Abs((double)(x.Customer.Latitude ?? 0)) == 0
                                         || Math.Abs((double)(x.Customer.Longitude ?? 0)) == 0);
                    }

                }

                // Execute distinct on ident_cardnumber and order similar to function
                var list = await q
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                var rows = list
                    .GroupBy(x => x.Prospect.IdentCardnumber)
                    .Select(g => g.OrderByDescending(x => x.Prospect.UpdateAt).First())
                    .OrderBy(x => x.Prospect.IdentCardnumber)
                    .ThenBy(x => x.Prospect.Zone != null && x.Prospect.Zone.ToUpper().Contains("NO REGISTRADA") ? 1 : 0)
                    .Select(x => new GetCustomerByZoneGeoRow
                    {
                        full_name = string.IsNullOrWhiteSpace(x.Customer?.Names) && string.IsNullOrWhiteSpace(x.Customer?.Surnames)
                            ? (x.Prospect.Names + " " + x.Prospect.Surname).Trim()
                            : ((x.Customer!.Names ?? string.Empty) + " " + (x.Customer.Surnames ?? string.Empty)).Trim(),
                        zona = x.Prospect.Zone ?? string.Empty,
                        neighborhood = x.Customer?.Neighborhood ?? "No disponible"
                    })
                    .ToList();

                return new GetCustomerByZoneGeoResponse { Rows = rows };
            }
            catch (Exception)
            {
                return new GetCustomerByZoneGeoResponse();
            }
        }
    }
}
