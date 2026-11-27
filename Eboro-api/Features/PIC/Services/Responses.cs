using Eboro_api.Features.CreditEvaluation.Services;
using Eboro_api.Features.Customer.Services.Queries;

namespace Eboro_api.Features.PIC.Services
{
    public class PicCatalogsResponse
    {
        public List<PicEmployeeOptionResponse> Employees { get; set; } = new();
        public List<PicBranchOptionResponse> Branches { get; set; } = new();
        public List<PicAreaOptionResponse> Areas { get; set; } = new();
        public List<PicOptionResponse> MaritalStatuses { get; set; } = new();
        public List<PicOptionResponse> CustomerClassifications { get; set; } = new();
        public List<PicOptionResponse> IncomeFrequencies { get; set; } = new();
        public List<PicCommerceCategoryOptionResponse> CommerceCategories { get; set; } = new();
        public List<PicOptionResponse> Kinships { get; set; } = new();
        public List<PicOptionResponse> Brands { get; set; } = new();
        public List<PicOptionResponse> ArticleTypes { get; set; } = new();
        public List<QuestionnaireResponse> Questionnaires { get; set; } = new();
        public List<MacroCriterionResponse> MacroCriteria { get; set; } = new();
        public List<EvaluationOptionConsultedSourceResponse> QualitativeEvaluationOptions { get; set; } = new();
    }

    public class PicOptionResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class PicEmployeeOptionResponse : PicOptionResponse
    {
        public string Code { get; set; } = string.Empty;
        public string AssignedPhone { get; set; } = string.Empty;
    }

    public class PicBranchOptionResponse : PicOptionResponse
    {
        public int AreaId { get; set; }
        public string Code { get; set; } = string.Empty;
    }

    public class PicAreaOptionResponse : PicOptionResponse
    {
        public short AreaCode { get; set; }
    }

    public class PicCommerceCategoryOptionResponse : PicOptionResponse
    {
        public int Code { get; set; }
        public string? Note { get; set; }
    }

    public class CustomerPicResponse
    {
        public CustomerInfoResponse Customer { get; set; } = new();
        public PicCustomerProfileResponse? CustomerProfile { get; set; }
        public PicEconomicActivityResponse? EconomicActivity { get; set; }
        public PicHeritageEvaluationResponse? HeritageEvaluation { get; set; }
        public List<PicPersonalReferenceResponse> PersonalReferences { get; set; } = new();
        public List<PicFinalBeneficiaryResponse> FinalBeneficiaries { get; set; } = new();
        public CreditEvaluationsByCustomerResponse? CreditEvaluation { get; set; }
    }

    public class PicCustomerProfileResponse
    {
        public int CustomerProfileId { get; set; }
        public string ProfileCode { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? CustomerSignature { get; set; }
        public string Approval { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int IncomeFrequencyId { get; set; }
        public string IncomeFrequencyName { get; set; } = string.Empty;
    }

    public class PicEconomicActivityResponse
    {
        public int EconomicActivityId { get; set; }
        public int Code { get; set; }
        public string ActivityName { get; set; } = string.Empty;
        public string BusinessAddress { get; set; } = string.Empty;
        public string BusinessType { get; set; } = string.Empty;
        public short OperatingTime { get; set; }
        public short? EmployeesNumber { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Observation { get; set; } = string.Empty;
        public bool Status { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public int CommerceCategoryId { get; set; }
        public string CommerceCategoryName { get; set; } = string.Empty;
    }

    public class PicHeritageEvaluationResponse
    {
        public int HeritageEvaluationId { get; set; }
        public long EvaluationNumber { get; set; }
        public DateTime EvaluationDate { get; set; }
        public string? Observation { get; set; }
        public decimal TotalAssets { get; set; }
        public decimal TotalLiabilities { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
        public List<PicHeritageAssetResponse> Assets { get; set; } = new();
    }

    public class PicHeritageAssetResponse
    {
        public int DetailId { get; set; }
        public int AssetId { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int ArticleTypeId { get; set; }
        public string ArticleTypeName { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ItemConditions { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public bool Availability { get; set; }
        public string Observation { get; set; } = string.Empty;
        public string ItemEvidenceUrl { get; set; } = string.Empty;
        public decimal EstimatedValue { get; set; }
        public decimal AmountOwed { get; set; }
        public decimal NetAssetValue { get; set; }
    }

    public class PicPersonalReferenceResponse
    {
        public int ReferenceId { get; set; }
        public int KinshipId { get; set; }
        public string KinshipName { get; set; } = string.Empty;
        public string IdentityCard { get; set; } = string.Empty;
        public string? Fullname { get; set; }
        public string? TimeFriendship { get; set; }
        public List<string> Phone { get; set; } = new();
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
    }

    public class PicFinalBeneficiaryResponse
    {
        public int FinalBeneficiaryId { get; set; }
        public string BeneficiaryName { get; set; } = string.Empty;
        public string BeneficiaryLastName { get; set; } = string.Empty;
        public bool OwnAction { get; set; }
        public int KinshipId { get; set; }
        public string KinshipName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
    }
}
