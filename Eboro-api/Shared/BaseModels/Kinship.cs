namespace Eboro_api.Shared.BaseModels;

public class Kinship
{
    public int KinshipId { get; set; }
    public string KinshipType { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }
    public ICollection<FinalBeneficiary> FinalBeneficiaries { get; set; } = new List<FinalBeneficiary>();
}