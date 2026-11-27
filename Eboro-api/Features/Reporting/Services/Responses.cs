namespace Eboro_api.Features.Reporting.Services
{
    public class ProspectsSummaryRow
    {
        public string Empleado { get; set; } = string.Empty;
        public int Total_asignados { get; set; }
        public int Total_aprobados { get; set; }
        public int Total_rechazados { get; set; }
        public decimal Promedio_por_dia_calendario { get; set; }
    }

    public class ProspectsSummaryResponse
    {
        public List<ProspectsSummaryRow> Rows { get; set; } = [];
    }

    public class CustomersApprovedByZoneRow
    {
        public string Empleado { get; set; } = string.Empty;
        public string Zona { get; set; } = string.Empty;
        public int Total_clientes_aprobados { get; set; }
        public decimal Total_monto_solicitado { get; set; }
    }

    public class CustomersApprovedByZoneResponse
    {
        public List<CustomersApprovedByZoneRow> Rows { get; set; } = [];
    }

    // Added: response types for rejected prospects by zone
    public class CustomersRejectedByZoneRow
    {
        public string Empleado { get; set; } = string.Empty;
        public string Zona { get; set; } = string.Empty;
        public int Total_clientes_rechazados { get; set; }
        public decimal Total_monto_solicitado { get; set; }
    }

    public class CustomersRejectedByZoneResponse
    {
        public List<CustomersRejectedByZoneRow> Rows { get; set; } = new List<CustomersRejectedByZoneRow>();
    }

    // Response template for GetCustomerByZoneGeoQuery
    public class GetCustomerByZoneGeoRow
    {
        public string full_name { get; set; } = string.Empty;
        public string zona { get; set; } = string.Empty;
        public string neighborhood { get; set; } = string.Empty;
    }

    public class GetCustomerByZoneGeoResponse
    {
        public List<GetCustomerByZoneGeoRow> Rows { get; set; } = new List<GetCustomerByZoneGeoRow>();
    }
}
