namespace Eboro_api.Features.Reporting.Services.Queries.GetProspectsSummaryQuery
{
    public class GetProspectsSummaryQuery
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public GetProspectsSummaryQuery() { }

        public GetProspectsSummaryQuery(DateTime startDate, DateTime endDate)
        {
            StartDate = startDate.Date;
            EndDate = endDate.Date;
        }
    }
}
