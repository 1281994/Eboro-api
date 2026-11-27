using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Eboro_api.Features.Employee.Services.Queries.GetClaimsRole
{
    public class GetClaimsRoleQueryHandler : IQueryHandler<GetClaimsRoleQuery, RoleClaimResponse>
    {
        private readonly BoroContext _context;
        public GetClaimsRoleQueryHandler(BoroContext context)
        {
            _context = context;
        }
   
        public async Task<RoleClaimResponse> Handle(GetClaimsRoleQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var employeeId = await _context.Users
                    .Where(u => u.UserId == query.UserId)
                    .Select(u => u.EmployeeId)
                    .FirstOrDefaultAsync();
                // return the employeeId
                if (employeeId == 0)
                {
                    return new RoleClaimResponse();
                }
                return new RoleClaimResponse
                {
                    EmployeeId = employeeId
                };
            }
            catch (Exception)
            {
                return new RoleClaimResponse();
            }
        }
    }
}
