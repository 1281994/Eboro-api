using System;
using System.Collections.Generic;

namespace Eboro_api.Shared.BaseModels;

public partial class CustomerRoutePoint
{
    public int WaypointId { get; set; }

    public int RouteId { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public long OrderNumber { get; set; }

    public int EstimatedDurationMinutes { get; set; }

    public decimal? EstimatedDistanceKm { get; set; }

    public DateTime? VisitedAt { get; set; }

    public virtual ICollection<CustomerVisitHistory> CustomerVisitHistories { get; set; } = new List<CustomerVisitHistory>();

    public virtual RouteAssignment Route { get; set; } = null!;
}
