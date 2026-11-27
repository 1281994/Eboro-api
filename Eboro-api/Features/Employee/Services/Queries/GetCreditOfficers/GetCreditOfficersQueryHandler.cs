using Eboro_api.Features.Employee.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Employee.Services.Queries.GetCreditOfficers
{
    public class GetCreditOfficersQueryHandler : IQueryHandler<GetCreditOfficersQuery, List<creditOfficerResponse>>
    {
        private readonly BoroContext _context;
        public GetCreditOfficersQueryHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<List<creditOfficerResponse>> Handle(GetCreditOfficersQuery query, CancellationToken cancellationToken = default)
        {
            try
            {
                var employees = await _context.Users
                   .Where(u => u.UserRoles.Any(ur => ur.Rol.Name == "OFICIAL DE CREDITO" || ur.Rol.Name == "PROMOTOR") && u.Active == 1)
                   .Include(u => u.Employee)
                   .Include(ur => ur.UserRoles)
                   .ThenInclude(ur => ur.Rol)
                   .Select(u => new
                   {
                       u.UserId,
                       u.Username,
                       u.CreateAt,
                       u.UpdateAt,
                       u.Active,
                       Employee = new
                       {
                           u.Employee.EmployeeId,
                           u.Employee.CodeEmployee,
                           u.Employee.Names,
                           u.Employee.Surname,
                           u.Employee.AssignedPhone,
                           u.Employee.Address,
                           u.Employee.Latitude,
                           u.Employee.Longitude,
                           u.Employee.CreateAt,
                           u.Employee.UpdateAt,
                           u.Employee.Active
                       },
                       Roles = u.UserRoles.Select(ur => new
                       {
                           ur.Rol.RolId,
                           ur.Rol.Name,
                           ur.Rol.Description
                       })
                   })
                   .OrderByDescending(u => u.Employee.EmployeeId)
                   .ToListAsync();

                return employees.Select(u => new creditOfficerResponse
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    CreateAt = u.CreateAt,
                    UpdateAt = u.UpdateAt,
                    Active = u.Active,
                    Employee = new EmployeeDto
                    {
                        EmployeeId = u.Employee.EmployeeId,
                        CodeEmployee = u.Employee.CodeEmployee,
                        Names = u.Employee.Names,
                        Surname = u.Employee.Surname,
                        AssignedPhone = u.Employee.AssignedPhone,
                        Address = u.Employee.Address,
                        Latitude = u.Employee.Latitude,
                        Longitude = u.Employee.Longitude,
                        CreateAt = u.Employee.CreateAt,
                        UpdateAt = u.Employee.UpdateAt,
                        Active = u.Employee.Active
                    },
                    Roles = u.Roles.Select(r => new RoleDto
                    {
                        RolId = r.RolId,
                        Name = r.Name,
                        Description = r.Description
                    }).ToList()
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving credit officer information.", ex);
            }
        }
    }
}
