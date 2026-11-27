namespace Eboro_api.Features.Prospect.Models
{
    public class FirstProspectionUploadDto
    {
        public string IdentCardnumber { get; set; } = null!;
        public string Names { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public decimal RequestedAmount { get; set; }
        public IFormFile SignatureFormFile { get; set; } = null!;
        public int EmployeeId { get; set; }
    }
}
