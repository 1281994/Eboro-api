namespace Eboro_api.Features.Employee.Models
{
    public class UpdateRolePermissionsDto
    {
        public required List<UpdateRolePermissionDto> Permissions { get; set; }
    }

    public class UpdateRolePermissionDto
    {
        public required int PermissionId { get; set; }
        public short? Status { get; set; }
    }
}
