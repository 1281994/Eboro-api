namespace Eboro_api.Features.CreditEvaluation.Services.Queries.GetMacroCriteria
{
    public class GetMacroCriteriaQuery
    {
        /// <summary>
        /// Filtra por tipo de variable (ej. "Cualitativa", "Cuantitativa").
        /// Si es null o vacío devuelve todos los registros.
        /// </summary>
        public string? VariableType { get; set; }

        /// <summary>
        /// Cantidad solicitada del prospecto usada para filtrar el rango de pesos.
        /// Si es null, no aplica filtro por rango.
        /// </summary>
        public decimal? RequestedAmount { get; set; }
    }
}
