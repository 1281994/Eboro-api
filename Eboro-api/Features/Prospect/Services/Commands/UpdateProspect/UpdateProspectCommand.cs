using Eboro_api.Features.Prospect.Models;

namespace Eboro_api.Features.Prospect.Services.Commands.UpdateProspect
{
    public class UpdateProspectCommand
    {
        public int ProspectId { get; set; }
        public ProspectUpdateDto Prospect { get; set; } = null!;
    }
}
