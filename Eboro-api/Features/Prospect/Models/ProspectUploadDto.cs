using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.Prospect.Models
{
    public class ProspectUploadDto
    {
        public int? EmployeeId { get; set; }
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

        public IFormFile? UrlFrontCardnumber { get; set; }
        public IFormFile? UrlBackCardnumber { get; set; }
        public IFormFile? UrlDocEvidencia { get; set; }
        public DateTime? CreateAt { get; set; }
    }
}
