namespace Eboro_api.Shared.BaseModels;

public partial class Prospect
{
    // First Prospection
    public int ProspectId { get; set; }
    public string IdentCardnumber { get; set; } = null!;

    public string Names { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public decimal RequestedAmount { get; set; }

    public string SignatureUrl { get; set; } = null!;

    // Full prospection
    public int EmployeeId { get; set; }
    public string? DocumentType { get; set; }
    public DateTime? ExpeditionTime { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Zone { get; set; }
    public string? Nationality { get; set; }
    public string? PersonType { get; set; }

    public decimal? WeekIncome { get; set; }
    public string? BussinesType { get; set; }

    public string ProspectStatus { get; set; } = null!;

    public string? Comments { get; set; }

    public DateTime? DateVisit { get; set; } = null;

    public DateTime UpdateAt { get; set; }

    public short Active { get; set; }

    public virtual ICollection<CustomerFile> CustomerFiles { get; set; } = new List<CustomerFile>();

    public virtual ICollection<ProspectRiskEvaluation> ProspectRiskEvaluations { get; set; } =
        new List<ProspectRiskEvaluation>();

    public virtual Employee Employee { get; set; } = null!;
}
