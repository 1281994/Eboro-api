using Eboro_api.Features.Customer.Models;
using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.Prospect.Models
{

    public class ProspectDto
    {

        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int ProspectId { get; set; }
        public string IdentCardnumber { get; set; } = null!;
        public string Names { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Zone { get; set; } = null!;
        public string Phone { get; set; } = null!;
        [Required]
        public decimal Amount { get; set; }
        public decimal RequestedAmount { get; set; }
        public string SignatureUrl { get; set; } = string.Empty;
        public string? DocumentType { get; set; }
        public DateTime? ExpeditionTime { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? Nationality { get; set; }
        public string? PersonType { get; set; }
        [Required]
        public decimal Income { get; set; }
        public decimal? WeekIncome { get; set; }
        public string BussinesType { get; set; } = null!;
        public string ProspectStatus { get; set; } = "Pendiente";
        public string Comments { get; set; } = null!;
        public DateTime DateVisit { get; set; }
        public DateTime UpdateAt { get; set; }
        public short? Active { get; set; } = 1;

        public List<CustomerFileDto> CustomerFiles { get; set; } = new();

    }
}
