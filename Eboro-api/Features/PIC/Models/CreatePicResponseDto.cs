namespace Eboro_api.Features.PIC.Models;

public class CreatePicResponseDto
{
    public string? AreaName { get; set; }
    public string? BranchName { get; set; }
    public string IdentityCard { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public string? UrlFrontIdentityCardNumber { get; set; }
    public string? UrlBackIdentityCardNumer { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? MaritalStatusName { get; set; }
    public string? CustomerClassificationName { get; set; }
    public string? Profession { get; set; }
    public List<string> PhoneNumbers { get; set; } = new();
    public string? Email { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string? PersonType { get; set; }
    public CommerceResponseDto? Commerce { get; set; }
    public List<PersonalReferenceResponseDto> PersonalReferences { get; set; } = new();
    public List<AssetResponseDto> Assets { get; set; } = new();
    public AssetEvaluationResponseDto? AssetEvaluation { get; set; }
    public List<QualitativeEvaluationResponseDto> QualitativeEvaluations { get; set; } = new();
    public QuantitativeEvaluationResponseDto? QuantitativeEvaluation { get; set; }
    public string? EmployeeFullName { get; set; }
    public string? IncomeFrequencyName { get; set; }
    public DateTime BirthDate { get; set; }
    public int CustomerAge { get; set; }
    public BeneficiaryResponseDto? Beneficiarie { get; set; }
}

public class CommerceResponseDto
{
    public string? CommerceCategory { get; set; }
    public string CommerceAddress { get; set; } = string.Empty;
    public string? CommerceNote { get; set; }
    public decimal? CommerceLatitude { get; set; }
    public decimal? CommerceLongitude { get; set; }
    public string CommerceName { get; set; } = string.Empty;
    public string? BusinessType { get; set; }
    public short OperatingTime { get; set; }
    public short? EmployeesNumber { get; set; }
}

public class PersonalReferenceResponseDto
{
    public string IdentityCard { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public List<string> Phone { get; set; } = new();
    public string? Address { get; set; }
    public string? KinshipName { get; set; }
    public string? TimeFriendship { get; set; }
}

public class AssetResponseDto
{
    public string Item { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? ItemTypeName { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string Color { get; set; } = string.Empty;
    public string ItemConditions { get; set; } = string.Empty;
    public string? Observation { get; set; }
    public bool Availability { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal EstimatedValue { get; set; }
    public decimal? AmountOwed { get; set; }
    public decimal NetAssetValue { get; set; }
    public string? ItemEvidencePdf { get; set; }
}

public class AssetEvaluationResponseDto
{
    public DateTime EvaluationDate { get; set; }
    public string? Observation { get; set; }
    public decimal TotalAssets { get; set; }
    public decimal? TotalLiabilities { get; set; }
}

public class QualitativeEvaluationResponseDto
{
    public string? ContextTag { get; set; }
    public DateTime EvaluationDate { get; set; }
    public short? TotalWeight { get; set; }
    public double? TotalValuation { get; set; }
    public string? AppreciationAnalysis { get; set; }
    public bool Status { get; set; }
    public List<QualitativeEvaluationDetailResponseDto> QualitativeEvaluationDetails { get; set; } = new();
    public List<QualitativeAnalysisResponseDto> Analyses { get; set; } = new();
}

public class QualitativeEvaluationDetailResponseDto
{
    public double RatingValue { get; set; }
    public bool Status { get; set; }
}

public class QualitativeAnalysisResponseDto
{
    public long QuestionnaireId { get; set; }
    public string? MacroCriterionName { get; set; }
    public string AnalysisCode { get; set; } = string.Empty;
    public DateTime AnalysisDate { get; set; }
    public double PercentageWeight { get; set; }
    public double AverageScore { get; set; }
    public double Rating { get; set; }
    public List<QualitativeAnalysisDetailResponseDto> Details { get; set; } = new();
}

public class QualitativeAnalysisDetailResponseDto
{
    public int ConsultedSourceId { get; set; }
    public long MacroCriterionQuestionId { get; set; }
    public int EquivalenceScaleId { get; set; }
}

public class QuantitativeEvaluationResponseDto
{
    public decimal? TotalPositive { get; set; }
    public decimal? TotalNegative { get; set; }
    public decimal? NetFlow { get; set; }
    public decimal? AbilityPay { get; set; }
    public DateTime? EvaluationDate { get; set; }
    public string? AppreciationAnalysis { get; set; }
    public bool Status { get; set; }
    public List<QuantitativeEvaluationDetailResponseDto> Details { get; set; } = new();
}

public class QuantitativeEvaluationDetailResponseDto
{
    public string? MacroCriterionName { get; set; }
    public decimal ValueReceived { get; set; }
}

public class BeneficiaryResponseDto
{
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryLastName { get; set; } = string.Empty;
    public bool OwnAction { get; set; }
    public string? KinshipName { get; set; }
}
