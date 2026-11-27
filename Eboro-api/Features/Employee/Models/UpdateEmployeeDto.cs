using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.Employee.Models
{
    public class UpdateEmployeeDto
    {
        public string? codesufix { get; set; }
        public string? Names { get; set; }
        public string? Surnames { get; set; }
        public string? Phone { get; set; }
        public string? Role { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public DateTimeOffset UpdateAt { get; set; } = DateTimeOffset.UtcNow;
        public int Active { get; set; }
        public string? Address { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
