namespace Eboro_api.Features.Reporting.Services.Queries.GetCustomerByZoneGeoQuery
{
    public class GetCustomerByZoneGeoQuery
    {
        public int EmployeeId { get; set; }
        /// <summary>
        /// Null or empty = no filter. Use "Georeferenciado" or "No georeferenciado" to filter.
        /// </summary>
        public string? Estado { get; set; }

        public GetCustomerByZoneGeoQuery() { }

        public GetCustomerByZoneGeoQuery(int employeeId, string? estado = null)
        {
            EmployeeId = employeeId;
            Estado = estado;
        }
    }
}
