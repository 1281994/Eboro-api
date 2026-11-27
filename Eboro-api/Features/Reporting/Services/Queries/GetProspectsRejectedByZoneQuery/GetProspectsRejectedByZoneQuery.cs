namespace Eboro_api.Features.Reporting.Services.Queries.GetProspectsRejectedByZoneQuery
{
    public class GetProspectsRejectedByZoneQuery
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public GetProspectsRejectedByZoneQuery() { }

        public GetProspectsRejectedByZoneQuery(DateTime startDate, DateTime endDate)
        {
            StartDate = startDate.Date;
            EndDate = endDate.Date;
        }
    }
}
