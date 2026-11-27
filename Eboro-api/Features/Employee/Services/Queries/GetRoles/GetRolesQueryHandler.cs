using Eboro_api.Features.Employee.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Queries.GetRoles
{
    public class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, List<RolesResponse>>
    {
        private readonly BoroContext _context;
        public GetRolesQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<RolesResponse>> Handle(GetRolesQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var roles = await _context.Roles
                    .AsNoTracking()
                    .Select(r => new { r.RolId, r.Name, r.Description })
                    .ToListAsync(cancellationToken);

                var permissions = await _context.Permissions
                    .AsNoTracking()
                    .Select(p => new { p.IdPermission, p.Name })
                    .ToListAsync(cancellationToken);

                var rolePermissions = await _context.RolePermissions
                    .AsNoTracking()
                    .Select(rp => new { rp.IdUserRol, rp.IdPermission, rp.State })
                    .ToListAsync(cancellationToken);

                var rolePermissionLookup = rolePermissions
                    .GroupBy(rp => rp.IdUserRol)
                    .ToDictionary(
                        g => g.Key,
                        g => g.ToDictionary(rp => rp.IdPermission, rp => rp.State));

                var responses = new List<RolesResponse>();

                foreach (var role in roles)
                {
                    rolePermissionLookup.TryGetValue(role.RolId, out var assignments);

                    var permissionStates = permissions
                        .Select(p => new RolePermissionStateResponse
                        {
                            PermissionId = p.IdPermission,
                            PermissionName = p.Name,
                            State = assignments != null && assignments.TryGetValue(p.IdPermission, out var state) ? state : (short)0
                        })
                        .ToList();

                    responses.Add(new RolesResponse
                    {
                        RoleId = role.RolId,
                        RoleName = role.Name,
                        Description = role.Description,
                        Permissions = permissionStates
                    });
                }

                return responses;

            }
            catch (Exception)
            {
                return new List<RolesResponse>();
            }
        }
    }
}
