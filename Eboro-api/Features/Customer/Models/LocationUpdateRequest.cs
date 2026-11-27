using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.Customer.Models
{

    /// <summary>
    /// Payload used by the API to update a customer's geolocation coordinates.
    /// </summary>
    public class LocationUpdateRequest
    {
        /// <summary>
        /// Latitude value the customer location should be updated to.
        /// </summary>
        [Required]
        public decimal? Latitude { get; set; }

        /// <summary>
        /// Longitude value the customer location should be updated to.
        /// </summary>
        [Required]
        public decimal? Longitude { get; set; }

        /// <summary>
        /// Timestamp representing when the update is performed.
        /// </summary>
        [Required]
        public DateTime UpdateAt { get; set; }
    }

}