using System.ComponentModel.DataAnnotations;
using Eboro_api.Features.CreditEvaluation.Models;
using Microsoft.AspNetCore.Http;

namespace Eboro_api.Features.PIC.Models
{
    public class CreatePicDto
    {
        [Required]
        public PicCustomerDto Customer { get; set; } = null!;

        [Required]
        public int IncomeFrequencyId { get; set; }

        [Required]
        public PicEconomicActivityDto EconomicActivity { get; set; } = null!;

        [Required]
        public PicHeritageEvaluationDto HeritageEvaluation { get; set; } = null!;

        public CreateCreditEvaluationDto? CreditEvaluation { get; set; }

        public List<PicPersonalReferenceDto> PersonalReferences { get; set; } = new();

        public List<PicFinalBeneficiaryDto> FinalBeneficiaries { get; set; } = new();
    }

    public class PicCustomerDto
    {
        [Required] public int EmployeeId { get; set; }
        [Required] public int BranchId { get; set; }
        [Required] public int AreaId { get; set; }
        [Required] public int MaritalStatusId { get; set; }
        [Required, MaxLength(16)] public string IdentCardnumber { get; set; } = null!;
        [Required, MaxLength(32)] public string DocumentType { get; set; } = null!;
        [Required] public DateTime IssueDate { get; set; }
        [Required] public DateTime ExpirationDate { get; set; }
        [Required, MaxLength(48)] public string Names { get; set; } = null!;
        [Required, MaxLength(48)] public string Surnames { get; set; } = null!;
        [Required, MaxLength(64)] public string Nationality { get; set; } = null!;
        [Required] public DateTime BirthDate { get; set; }
        [Required] public short Age { get; set; }
        [MaxLength(128)] public string? Profession { get; set; }
        [Required, MaxLength(32)] public string PersonType { get; set; } = null!;
        [Required, MaxLength(254)] public string Address { get; set; } = null!;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public List<string>? PhoneNumbers { get; set; }
        [MaxLength(128)] public string? Neighborhood { get; set; }
        public string? Email { get; set; }
    }

    public class PicEconomicActivityDto
    {
        [Required, MaxLength(128)] public string ActivityName { get; set; } = null!;
        [Required, MaxLength(256)] public string BusinessAddress { get; set; } = null!;
        [Required, MaxLength(64)] public string BusinessType { get; set; } = null!;
        [Required] public short OperatingTime { get; set; }
        public short? EmployeesNumber { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        [Required, MaxLength(512)] public string Observation { get; set; } = null!;
        [Required] public int CommerceCategoryId { get; set; }
    }

    public class PicHeritageEvaluationDto
    {
        [Required] public DateTime EvaluationDate { get; set; }
        [MaxLength(512)] public string? Observation { get; set; }
        [Required] public decimal TotalAssets { get; set; }
        [Required] public decimal TotalLiabilities { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un activo patrimonial.")]
        public List<PicHeritageAssetDto> Assets { get; set; } = new();
    }

    public class PicHeritageAssetDto
    {
        [Required] public int BrandId { get; set; }
        [Required] public int ArticleTypeId { get; set; }
        [Required, MaxLength(32)] public string Code { get; set; } = null!;
        [MaxLength(64)] public string? Model { get; set; }
        [MaxLength(64)] public string? SerialNumber { get; set; }
        [Required, MaxLength(32)] public string Color { get; set; } = null!;
        [Required, MaxLength(128)] public string ItemConditions { get; set; } = null!;
        [Required] public decimal PurchasePrice { get; set; }
        [Required] public bool Availability { get; set; }
        [Required, MaxLength(512)] public string Observation { get; set; } = null!;
        public IFormFile? ItemEvidenceUrl { get; set; }
        [Required] public decimal EstimatedValue { get; set; }
        [Required] public decimal AmountOwed { get; set; }
        [Required] public decimal NetAssetValue { get; set; }
    }

    public class PicPersonalReferenceDto
    {
        [Required] public int KinshipId { get; set; }
        [Required, MaxLength(16)] public string IdentityCard { get; set; } = null!;
        [MaxLength(128)] public string? Fullname { get; set; }
        [MaxLength(32)] public string? TimeFriendship { get; set; }
        [Required, MinLength(1)] public List<string> Phone { get; set; } = new();
        [MaxLength(256)] public string? Address { get; set; }
    }

    public class PicFinalBeneficiaryDto
    {
        [Required, MaxLength(64)] public string BeneficiaryName { get; set; } = null!;
        [Required, MaxLength(64)] public string BeneficiaryLastName { get; set; } = null!;
        [Required] public bool OwnAction { get; set; }
        [Required] public int KinshipId { get; set; }
    }
}
