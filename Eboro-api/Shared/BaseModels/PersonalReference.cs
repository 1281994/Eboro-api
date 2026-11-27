namespace Eboro_api.Shared.BaseModels;

public class PersonalReference
{
    public int ReferenceId { get; set; }

    public int CustomerId { get; set; }

    public int KinshipId { get; set; }

    public string IdentityCard { get; set; } = null!;

    public string? Fullname { get; set; }

    public string? TimeFriendship { get; set; }

    public List<string> Phone { get; set; } = null!;

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Kinship Kinship { get; set; } = null!;
}