namespace Eboro_api.Features.Prospect.Models
{
    public class FullProspectionUploadDto
    {
        public int EmployeeId { get; set; }
        public string? DocumentType { get; set; }
        public DateTime? ExpeditionTime { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? Zone { get; set; }
        public string? Nationality { get; set; }
        public string? PersonType { get; set; }
        public decimal? WeekIncome { get; set; }
        public string? BussinesType { get; set; }
        public string? Comments { get; set; }
        public IFormFile? UrlFrontCardnumber { get; set; }
        public IFormFile? UrlBackCardnumber { get; set; }
        public IFormFile? UrlDocEvidencia { get; set; }
    }
}
