using Eboro_api.Features.Employee.Models;

namespace Eboro_api.Features.Customer.Services.Queries
{
    public class CustomersByEmployeeResponse
    {
        public int TotalCustomers { get; set; }
        public int PageNumber {  get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public List<CustomerInfoResponse> Customers {  get; set; } = new List<CustomerInfoResponse>();
    }

    public class CustomerInfoResponse
    {
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }
        public bool isPicAlreadyRegistered { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int? BranchId { get; set; }
        public string BranchName { get; set; } = "PENDIENTE";
        public int? AreaId { get; set; }
        public string AreaName { get; set; } = "PENDIENTE";
        public int? MaritalStatusId { get; set; }
        public string MaritalStatusName { get; set; } = "PENDIENTE";
        public int? CustomerClassificationId { get; set; }
        public string CustomerClassificationName { get; set; } = "PENDIENTE";
        public string IdentCardnumber { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Names { get; set; } = string.Empty;
        public string Surnames { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Nationality { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public short Age { get; set; }
        public string? Profession { get; set; }
        public string PersonType { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Neighborhood { get; set; }
        public decimal AmountRequested { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? Zone { get; set; }
        public List<string>? PhoneNumbers { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public short? Active { get; set; }
        public List<Models.CustomerFileDto> CustomerFiles { get; set; } = new List<Models.CustomerFileDto>();
    }

    public class CustomerInfoByRouteResponse
    {
        public int WaypointId { get; set; }
        public int distanceKm { get; set; }
        public int durationMinutes { get; set; }
        public int customerId { get; set; }
        public required string customerName { get; set; }
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
        public required string IdentCardnumber { get; set; }
        public required string Names { get; set; }
        public required string Surnames { get; set; }
        public string? Email { get; set; }
        public required string Address { get; set; }
        public List<customerVisitHistoryDto>? customerVisitHistory { get; set; }
    }
}
