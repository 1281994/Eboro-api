using System;

namespace Eboro_api.Shared.BaseModels;

public partial class EmployeeReact
{
    public int ReactId { get; set; }

    public int EmployeeIdCurrent { get; set; }

    public int EmployeeIdNew { get; set; }

    public DateTime DateReact { get; set; }

    public string Reason { get; set; } = null!;

    public short State { get; set; }

    public virtual Employee EmployeeCurrent { get; set; } = null!;

    public virtual Employee EmployeeNew { get; set; } = null!;
}
