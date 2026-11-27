using System.Collections.Generic;
using Eboro_api.Features.Prospect.Models;
using Microsoft.AspNetCore.Http;

namespace Eboro_api.Features.Prospect.Services.Commands.AddProspect
{
    public class AddProspectCommand
    {
        public int ProspectId { get; set; }
        public required FullProspectionUploadDto Prospect { get; set; }
        public List<IFormFile>? Files { get; set; }
    }
}
