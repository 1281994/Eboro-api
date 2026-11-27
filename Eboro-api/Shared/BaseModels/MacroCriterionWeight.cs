namespace Eboro_api.Shared.BaseModels;

public class MacroCriterionWeight
{
    public int WeightId { get; set; }

    public int MinAmount { get; set; }

    public int MaxAmount { get; set; }

    public decimal PercentageWeight { get; set; }

    public int MacroCriterionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool State { get; set; }

    public virtual MacroCriterion MacroCriterion { get; set; } = null!;
}

