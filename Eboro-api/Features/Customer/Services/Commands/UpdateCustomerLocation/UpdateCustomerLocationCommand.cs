using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.Customer.Services.Commands.UpdateCustomerLocation
{
    public class UpdateCustomerLocationCommand
    {
        public int CustomerId { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
