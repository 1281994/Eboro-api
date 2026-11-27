namespace Eboro_api.Shared.BaseModels;

public class EconomicActivity
{
    public int EconomicActivityId { get; set; }

    public int Code { get; set; }

    public string ActivityName { get; set; } = null!;

    public string BusinessAddress { get; set; }

    public string BusinessType { get; set; }

    public short OperatingTime { get; set; }

    public short? EmployeesNumber { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string Observation { get; set; }

    public bool Status { get; set; }

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdateAt { get; set; }

    public int CommerceCategoryId { get; set; }

    public int CustomerProfileId { get; set; }

    public CommerceCategory CommerceCategory { get; set; } = null!;

    public CustomerProfile CustomerProfile { get; set; } = null!;
}