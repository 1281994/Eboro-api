using Eboro_api.Features.Customer.Models;

namespace Eboro_api.Features.Customer.Services.Commands.UpdateInfoAndFiles
{
    public class UpdateFilesAndInfoCommand
    {
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }

        // Make personal info fields nullable so handler only updates what's provided
        // IdentCardnumber: used only for finding associated Prospect, not updated on Customer
        public string? IdentCardnumber { get; set; }

        public string Names { get; set; } = null!;

        public string Surnames { get; set; } = null!;

        public string? Email { get; set; }

        public string Address { get; set; } = null!;

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public List<string>? PhoneNumbers { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdateAt { get; set; }

        public short? Active { get; set; }

        // New: Neighborhood
        public string? Neighborhood { get; set; }

        // New: Zone (updates the associated Prospect record)
        public string? Zone { get; set; }

        // New: Additional customer fields for update
        public string? DocumentType { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? PersonType { get; set; }
        public string? Nationality { get; set; }
        public string? Profession { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? BranchId { get; set; }
        public int? AreaId { get; set; }
        public int? MaritalStatusId { get; set; }
        public int? CustomerClassificationId { get; set; }

        public List<CustomerFileDto>? Files { get; set; }
    }
}
