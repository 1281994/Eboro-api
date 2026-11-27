using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.Employee.Models
{
    public class EmployeeRegistrationDto
    {
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public required string Codesufix { get; set; }
        [Required]
        public required string Names { get; set; }
        [Required]
        public required string Surnames { get; set; }
        [Required]
        public required string Phone { get; set; }
        [Required]
        public required string Role { get; set; }
        [Required]
        public required string UserName { get; set; }
        [Required]
        public required string Password { get; set; }
        public DateTimeOffset CreateAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdateAt { get; set; } = DateTimeOffset.UtcNow;
        public int Active { get; set; }
        public string? Address { get; set; }
    }
}
