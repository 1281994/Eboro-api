namespace Eboro_api.Features.DashboardWeb.Services
{
    public class Responses
    {
        public int Aprobados { get; set; }
        public int Rechazados { get; set; }
    }

    public class ProspectsAmountsResponse
    {
        public decimal DesembolsosAprobados { get; set; }
        public decimal DesembolsosPendientes { get; set; }
    }

    public class ProspectsAmountsByZoneResponse
    {
        public string Zone { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }
}
