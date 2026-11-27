namespace Eboro_api.Features.Prospect.Services.Commands.RejectProspect
{
    public class RejectProspectCommand
    {
        public int ProspectId { get; set; }
        public string? Reason { get; internal set; }
    }
}
