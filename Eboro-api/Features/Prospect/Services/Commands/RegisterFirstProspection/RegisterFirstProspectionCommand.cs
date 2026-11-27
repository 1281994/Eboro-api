using Eboro_api.Features.Prospect.Models;

namespace Eboro_api.Features.Prospect.Services.Commands.RegisterFirstProspection
{
    public class RegisterFirstProspectionCommand
    {
        public required FirstProspectionUploadDto Prospect { get; set; }
    }
}
