using Eboro_api.Features.Employee.Models;

namespace Eboro_api.Features.Employee.Services.Commands.CreateRole
{
    public class CreateRoleCommand
    {
        public required NewRoleDto roleDto { get; set; }
        public required List<CreateRolePermissionDto> Permissions { get; set; }
    }
}
