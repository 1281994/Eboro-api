namespace Eboro_api.Features.Employee.Models
{
    public class CreateRoleRequestDto
    {
        public required NewRoleDto roleDto { get; set; }
        public required List<CreateRolePermissionDto> Permissions { get; set; } = new();
    }

    public class CreateRolePermissionDto
    {
        public required string Name { get; set; }
        public short? Status { get; set; }
    }
}
