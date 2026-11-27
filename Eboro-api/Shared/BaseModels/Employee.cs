using System;
using System.Collections.Generic;
using Eboro_api.Features.Customer.Models;

namespace Eboro_api.Shared.BaseModels;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string CodeEmployee { get; set; } = null!;

    public string Names { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string AssignedPhone { get; set; } = null!;

    public DateTime CreateAt { get; set; }

    public DateTime? UpdateAt { get; set; }

    public short Active { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual ICollection<Prospect> Prospects { get; set; } = new List<Prospect>();

    public virtual ICollection<ProspectRiskEvaluation> ProspectRiskEvaluations { get; set; } = new List<ProspectRiskEvaluation>();

    public virtual ICollection<RouteAssignment> RouteAssignments { get; set; } = new List<RouteAssignment>();

    public virtual ICollection<EmployeeReact> EmployeeReactsCurrent { get; set; } = new List<EmployeeReact>();

    public virtual ICollection<EmployeeReact> EmployeeReactsNew { get; set; } = new List<EmployeeReact>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
