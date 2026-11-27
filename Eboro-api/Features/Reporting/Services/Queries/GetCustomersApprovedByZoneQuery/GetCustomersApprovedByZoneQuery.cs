namespace Eboro_api.Features.Reporting.Services.Queries.GetCustomersApprovedByZoneQuery
{
    public class GetCustomersApprovedByZoneQuery
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public GetCustomersApprovedByZoneQuery() { }

        public GetCustomersApprovedByZoneQuery(DateTime startDate, DateTime endDate)
        {
            StartDate = startDate.Date;
            EndDate = endDate.Date;
        }
    }
}
