namespace Eboro_api.Features.PIC.Services.Queries.GetPicCatalogs
{
    public class GetPicCatalogsQuery
    {
        public bool OnlyActive { get; set; } = true;
        public int? RequestedAmount { get; set; }
    }
}
