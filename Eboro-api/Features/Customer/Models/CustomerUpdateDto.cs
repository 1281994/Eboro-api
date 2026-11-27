using Microsoft.AspNetCore.Http;

namespace Eboro_api.Features.Customer.Models
{
    /// <summary>
    /// Payload used to update customer profile data and upload optional files via multipart/form-data.
    /// </summary>
    public class CustomerUpdateDto
    {
        /// <summary>
        /// Employee ID associated with the customer.
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Customer identification number used to build storage keys for files.
        /// </summary>
        public string? IdentCardnumber { get; set; }

        /// <summary>
        /// Customer first names.
        /// </summary>
        public string? Names { get; set; }

        /// <summary>
        /// Customer surnames.
        /// </summary>
        public string? Surnames { get; set; }

        /// <summary>
        /// Customer email address.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Residential or business address.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Latitude coordinate for the customer location.
        /// </summary>
        public decimal? Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate for the customer location.
        /// </summary>
        public decimal? Longitude { get; set; }

        /// <summary>
        /// List of phone numbers tied to the customer.
        /// </summary>
        public List<string>? PhoneNumbers { get; set; }

        /// <summary>
        /// Creation timestamp for the customer record.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Last modification timestamp for the customer record.
        /// </summary>
        public DateTime? UpdateAt { get; set; }

        /// <summary>
        /// Flag indicating active (1) or inactive (0) status.
        /// </summary>
        public short? Active { get; set; }

        /// <summary>
        /// Neighborhood or sector descriptor.
        /// </summary>
        public string? Neighborhood { get; set; }

        /// <summary>
        /// Zone or area descriptor (updates the associated Prospect record if exists).
        /// </summary>
        public string? Zone { get; set; }

        /// <summary>
        /// Image file containing the front side of the identification card.
        /// </summary>
        public IFormFile? UrlFrontCardnumber { get; set; }

        /// <summary>
        /// Image file containing the back side of the identification card.
        /// </summary>
        public IFormFile? UrlBackCardnumber { get; set; }

        /// <summary>
        /// Supporting evidence document for the business.
        /// </summary>
        public IFormFile? UrlDocEvidencia { get; set; }

        /// <summary>
        /// Creation timestamp for uploaded files.
        /// </summary>
        public DateTime? CreateAt { get; set; }

        /// <summary>
        /// Optional collection of historical files to store as individual records.
        /// </summary>
        public List<IFormFile>? FilesHistory { get; set; }

        /// <summary>
        /// Optional Document type.
        /// </summary>
        public string? DocumentType { get; set; }

        /// <summary>
        /// Optional issue date for the document.
        /// </summary>
        public DateTime? IssueDate { get; set; }

        /// <summary>
        /// Optional expiration date for the document.
        /// </summary>
        public DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Optional person type (e.g., Natural, Juridica) for the customer.
        /// </summary>
        public string? PersonType { get; set; }

        /// <summary>
        /// Optional nationality for the customer.
        /// </summary>
        public string? Nationality { get; set; }
        /// <summary>
        /// Optional profession or occupation for the customer.
        /// </summary>
        public string? Profession { get; set; }
        /// <summary>
        /// Optional BirthDate of customer
        /// </summary>
        public DateTime? BirthDate { get; set; }
        /// <summary>
        /// Optional BranchId to associate the customer with a specific branch or location.
        /// </summary>
        public int? BranchId { get; set; }
        /// <summary>
        /// Optional AreaId to associate the customer with a specific area or region for segmentation or reporting purposes.
        /// </summary>
        public int? AreaId { get; set; }
        /// <summary>
        /// Optional MaritalStatusId to indicate the customer's marital status, which can be used for demographic analysis or personalized marketing.
        /// </summary>
        public int? MaritalStatusId { get; set; }
        /// <summary>
        /// Optional CustomerClassificationId to categorize the customer based on predefined classifications (e.g., Nuevo, Recurrente) for targeted marketing or service prioritization.
        /// </summary>
        public int? CustomerClassificationId { get; set; }
    }
}
