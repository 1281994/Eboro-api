namespace Eboro_api.Features.Employee.Models
{
    public class NewRoleDto
    {
        public required string RolName { get; set; }
        public required string Description { get; set; }
    }

    public class PermissionsDto
    {
        public int? PermissionId { get; set; }
        public required string Name { get; set; }
        public short? Status { get; set; }
    }
}
