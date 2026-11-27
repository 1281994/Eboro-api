namespace Eboro_api.Features.Employee.Models
{
    public class customerVisitHistoryDto
    {
        public long  WaypointHistoryId {  get; set; }
        public int WaypointId { get; set; }
        public required string VisitStatus { get; set; }
        public required string Notes { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? Updated { get; set; }
    }
}
