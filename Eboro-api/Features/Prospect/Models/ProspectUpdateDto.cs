using Eboro_api.Features.Customer.Models;

namespace Eboro_api.Features.Prospect.Models
{
    public class ProspectUpdateDto
    {
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int? ProspectId { get; set; }
        public string? IdentCardnumber { get; set; }
        public string? Names { get; set; }
        public string? Surname { get; set; }
        public string? Zone { get; set; }
        public string? Phone { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Income { get; set; }
        public string? BussinesType { get; set; }
        public string? ProspectStatus { get; set; }
        public string? Comments { get; set; }
        public DateTime? DateVisit { get; set; }
        public DateTime? UpdateAt { get; set; }
        public short? Active { get; set; }
        public List<CustomerFileDto>? CustomerFiles { get; set; }
    }
}
