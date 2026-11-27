using Eboro_api.Features.Prospect.Models;

namespace Eboro_api.Features.Prospect.Services
{
    public class ProspectsInfoResponse
    {
        public int ProspectId { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string Names { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string IdentCardnumber { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal RequestedAmount { get; set; }
        public string SignatureUrl { get; set; } = string.Empty;
        public string? DocumentType { get; set; }
        public DateTime? ExpeditionTime { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? Zone { get; set; }
        public string? Nationality { get; set; }
        public string? PersonType { get; set; }
        public decimal? WeekIncome { get; set; }
        public string? BussinesType { get; set; }
        public short Active { get; set; } = 0;
        public string ProspectStatus { get; set; } = string.Empty;
        public string? Comments { get; set; }
        public DateTime? DateVisit { get; set; }
        public DateTime UpdateAt { get; set; }
    }
    public class ProspectsByEmployeeResponse
    {
        public int TotalProspects { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public List<ProspectDto> Prospects { get; set; } = new();
    }
}
