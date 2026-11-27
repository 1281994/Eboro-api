using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class RouteAssignment
{
    public int RouteId { get; set; }

    public int EmployeeId { get; set; }

    public int RouteCode { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public string RouteStatus { get; set; } = null!;

    public DateTime CreateAt { get; set; }

    public DateOnly ProgrammedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public short Active { get; set; }

    public virtual ICollection<CustomerRoutePoint> CustomerRoutePoints { get; set; } = new List<CustomerRoutePoint>();

    public virtual Employee Employee { get; set; } = null!;
}
