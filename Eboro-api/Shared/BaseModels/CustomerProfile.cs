using Eboro_api.Features.Customer.Models;

namespace Eboro_api.Shared.BaseModels;

public class CustomerProfile
{
    public int CustomerProfileId { get; set; }
    public string ProfileCode { get; set; } = null!;
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovalDate { get; set; }
    public string? CustomerSignature { get; set; }
    public string Approval { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
    public int IncomeFrequencyId { get; set; }
    public virtual Customer Customer { get; set; } = null!;
    public virtual Employee Employee { get; set; } = null!;
    public virtual IncomeFrequency IncomeFrequency { get; set; } = null!;

    public virtual ICollection<QuantitativeEvaluation> QuantitativeEvaluations { get; set; } =
        new List<QuantitativeEvaluation>();

    public virtual ICollection<SourceIncome> SourceIncomes { get; set; } = new List<SourceIncome>();
    public virtual ICollection<TransactionProfile> TransactionProfiles { get; set; } = new List<TransactionProfile>();
    public virtual ICollection<FinalBeneficiary> FinalBeneficiaries { get; set; } = new List<FinalBeneficiary>();
    public virtual ICollection<EconomicActivity> Commerces { get; set; } = new List<EconomicActivity>();

    public virtual ICollection<ProspectRiskEvaluation> ProspectRiskEvaluations { get; set; } =
        new List<ProspectRiskEvaluation>();
}