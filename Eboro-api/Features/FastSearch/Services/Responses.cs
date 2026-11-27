using System.Globalization;

namespace Eboro_api.Features.FastSearch.Services
{
    public class FastSearchResponse
    {
        public string FullName { get; set; }
        public string IdentCardNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string status { get; set; }
        public string zone { get; set; }
        public string BusinessType { get; set; }
        public Decimal? AmountRequested { get; set; }
        public Decimal? Income { get; set; }

    }
}
