namespace Eboro_api.Features.Employee.Models
{
    public class RoleDto
    {
        public int RolId { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
    }
}
