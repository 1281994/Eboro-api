namespace Eboro_api.Features.Customer.Services.Commands.RegisterVisit
{
    public class RegisterVisitCommand
    {
        public int waypointId { get; set; }
        public required string visitStatus { get; set; }
        public required string notes { get; set; }
        public DateTime created { get; set; }
        public DateTime? updated { get; set; } = null;
    }
}
