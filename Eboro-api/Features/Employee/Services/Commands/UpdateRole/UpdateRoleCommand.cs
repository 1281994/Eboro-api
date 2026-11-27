using Eboro_api.Features.Employee.Models;

namespace Eboro_api.Features.Employee.Services.Commands.UpdateRole
{
    public class UpdateRoleCommand
    {
        public required int RoleId { get; set; }
        public required List<UpdateRolePermissionDto> Permissions { get; set; }
    }
}
