namespace Eboro_api.Features.Customer.Models
{
    /// <summary>
    /// Represents metadata for customer files stored in persistent storage.
    /// </summary>
    public class CustomerFileDto
    {
        /// <summary>
        /// Identification number used to group customer files.
        /// </summary>
        public string IdentCardnumber { get; set; } = null!;

        /// <summary>
        /// Absolute URL to the front image of the identification card.
        /// </summary>
        public string? UrlFrontCardnumber { get; set; }

        /// <summary>
        /// Absolute URL to the back image of the identification card.
        /// </summary>
        public string? UrlBackCardnumber { get; set; }

        /// <summary>
        /// Absolute URL to the supporting evidence document.
        /// </summary>
        public string? UrlDocEvidencia { get; set; }

        /// <summary>
        /// Timestamp when the file entry was created.
        /// </summary>
        public DateTime CreateAt { get; set; }

        /// <summary>
        /// Timestamp when the file entry was last updated.
        /// </summary>
        public DateTime? UpdateAt { get; set; }

        /// <summary>
        /// Indicates whether this file should be treated as a historical record.
        /// </summary>
        public bool IsHistory { get; set; }
    }
}