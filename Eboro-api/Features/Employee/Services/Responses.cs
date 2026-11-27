using Eboro_api.Features.Customer.Services.Queries;
using Eboro_api.Features.Employee.Models;
using System.Text.Json.Serialization;

namespace Eboro_api.Features.Employee.Services
{
    public class UserWithEmployeeAndRolesResponse
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public short Active { get; set; }

        public EmployeeDto? Employee { get; set; }
        public List<RoleDto>? Roles { get; set; }
    }

    public class creditOfficerResponse
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public short Active { get; set; }
        public EmployeeDto? Employee { get; set; }
        public List<RoleDto>? Roles { get; set; }
    }

    public class RolesResponse
    {
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? Description { get; set; }
        public List<RolePermissionStateResponse> Permissions { get; set; } = new();
    }

    public class RolePermissionStateResponse
    {
        public int PermissionId { get; set; }
        public string? PermissionName { get; set; }
        public short State { get; set; }
    }

    public class RoleClaimResponse
    {
        public int EmployeeId { get; set; }
    }

    public class  EmployeeRoutesResponse{
        public int? RouteId { get; set; }
        public int RouteCode { get; set; }
        public string? RouteName { get; set; }
        public string? Description { get; set; }
        public string? Priority { get; set; }
        public string? Status { get; set; }
        public DateTime? CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public DateOnly ProgrammedAt { get; set; }
        public short Active { get; set; }
        public List<CustomerInfoByRouteResponse>? customerByRoute { get; set; }
    }

    public class EmployeeAccessRegistryResponse{
        public string? EmployeeName { get; set; }
        public List<AccessHistoryItem> Historial { get; set; } = new List<AccessHistoryItem>();
    }

    public class AccessHistoryItem
    {
        public string? Action { get; set; }
        public DateTime Date { get; set; }
        public DeviceData? PreviousData { get; set; }
        public DeviceData? NewData { get; set; }
    }

    public class DeviceData
    {
        [JsonPropertyName("id_device")]
        public int IdDevice { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("device_id")]
        public string? DeviceId { get; set; }

        [JsonPropertyName("mobile_token")]
        public string? MobileToken { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; }

        [JsonPropertyName("last_updated")]
        public DateTime LastUpdated { get; set; }
    }


}
