namespace Eboro_api.Features.Customer.Services.Queries.GetByEmployee
{
    public class GetCustomerByEmployeeQuery
    {
        public int EmployeeId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Filter { get; set; }
        public string? Address { get; set; }
        public string? Zone { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Name { get; set; }
    }
}
