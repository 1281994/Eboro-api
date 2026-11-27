namespace Eboro_api.Features.Employee.Models
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }
        public required string CodeEmployee { get; set; }
        public required string Names { get; set; }
        public required string Surname { get; set; }
        public required string AssignedPhone { get; set; }
        public required DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public short Active { get; set; }
        public string? Address { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
