using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class CustomerVisitHistory
{
    public long WaypointHistoryId { get; set; }

    public int WaypointId { get; set; }

    public string? VisitStatus { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public virtual CustomerRoutePoint Waypoint { get; set; } = null!;
}
