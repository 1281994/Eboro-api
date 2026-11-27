namespace Eboro_api.Shared.BaseModels;

public partial class Customer
{
    public int CustomerId { get; set; }

    public int EmployeeId { get; set; }
    public int? BranchId { get; set; }
    public int? AreaId { get; set; }
    public int? MaritalStatusId { get; set; }
    public int? CustomerClassificationId { get; set; }

    public string? IdentCardnumber { get; set; }
    public string DocumentType { get; set; } = null!;
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }

    public string Names { get; set; } = null!;

    public string Surnames { get; set; } = null!;
    public string? Email { get; set; }
    public string Nationality { get; set; } = null!;
    public DateTime? BirthDate { get; set; }

    public short Age { get; set; }

    public string? Profession { get; set; }

    public string PersonType { get; set; } = null!;

    public string Address { get; set; } = null!;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public List<string>? PhoneNumbers { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public short? Active { get; set; }

    // New neighborhood / barrio field
    public string? Neighborhood { get; set; }

    public virtual Employee Employee { get; set; } = null!;
    public virtual Branch? Branch { get; set; }

    public virtual Area? Area { get; set; }

    public virtual MaritalStatus? MaritalStatus { get; set; }

    public virtual CustomerClassification? CustomerClassification { get; set; }
    public virtual ICollection<PersonalReference> PersonalReferences { get; set; } = new List<PersonalReference>();
    public ICollection<QualitativeEvaluation>? QualitativeEvaluations { get; set; }
    public ICollection<QuantitativeEvaluation>? QuantitativeEvaluations { get; set; }
}