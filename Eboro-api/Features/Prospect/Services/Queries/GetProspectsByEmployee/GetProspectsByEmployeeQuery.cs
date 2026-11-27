namespace Eboro_api.Features.Prospect.Services.Queries.GetProspectsByEmployee
{
    public class GetProspectsByEmployeeQuery
    {
        public int EmployeeId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Filter { get; set; }
        public string? EmployeeName { get; set; }
        public string? ProspectStatus { get; set; }
        public string? Phone { get; set; }
        public string? Name { get; set; }
    }
}
