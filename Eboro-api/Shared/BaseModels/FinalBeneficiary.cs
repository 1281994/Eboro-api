namespace Eboro_api.Shared.BaseModels;

public class FinalBeneficiary
{
    public int FinalBeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = null!;
    public string BeneficiaryLastName { get; set; } = null!;
    public bool OwnAction { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public int CustomerProfileId { get; set; }
    public int KinshipId { get; set; }
    public CustomerProfile CustomerProfile { get; set; } = null!;
    public Kinship Kinship { get; set; } = null!;
}