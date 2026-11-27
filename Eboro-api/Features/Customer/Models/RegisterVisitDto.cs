namespace Eboro_api.Features.Customer.Models
{
    /// <summary>
    /// Represents the payload required to register a customer visit for a waypoint.
    /// </summary>
    public class RegisterVisitDto
    {
        /// <summary>
        /// Status assigned to the visit (e.g., Completed, Pending, Missed).
        /// </summary>
        public required string VisitStatus { get; set; }

        /// <summary>
        /// Additional notes captured by the agent during the visit.
        /// </summary>
        public required string Notes { get; set; }

        /// <summary>
        /// Timestamp when the visit record is created.
        /// </summary>
        public DateTime Created { get; set; }

        /// <summary>
        /// Optional timestamp for the last update to the visit record.
        /// </summary>
        public DateTime? Updated { get; set; } = null;
    }
}