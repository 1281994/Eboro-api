using Eboro_api.Features.Customer.Services.Queries;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Prospect.Services.Queries.GetProspects
{
    public class GetProspectQueryHandler : IQueryHandler<GetProspectsQuery, List<ProspectsInfoResponse>>
    {
        private readonly BoroContext _context;

        public GetProspectQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<ProspectsInfoResponse>> Handle(GetProspectsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var prospects = await _context.Prospects
                     .Include(p => p.Employee)
                     .Select(p => new ProspectsInfoResponse
                     {
                         ProspectId = p.ProspectId,
                         EmployeeId = p.Employee.EmployeeId,
                         EmployeeName = $"{p.Employee.Names} {p.Employee.Surname}".Trim(),
                         Names = p.Names,
                         Surname = p.Surname,
                         IdentCardnumber = p.IdentCardnumber,
                         Phone = p.Phone,
                         RequestedAmount = p.RequestedAmount,
                         SignatureUrl = p.SignatureUrl,
                         DocumentType = p.DocumentType,
                         ExpeditionTime = p.ExpeditionTime,
                         ExpirationDate = p.ExpirationDate,
                         Zone = p.Zone,
                         Nationality = p.Nationality,
                         PersonType = p.PersonType,
                         WeekIncome = p.WeekIncome,
                         BussinesType = p.BussinesType,
                         Active = p.Active,
                         ProspectStatus = p.ProspectStatus,
                         Comments = p.Comments,
                         DateVisit = p.DateVisit,
                         UpdateAt = p.UpdateAt
                     })
                     .OrderByDescending(p => p.ProspectId)
                     .Take(20)
                     .ToListAsync();

                return prospects;
            }
            catch (Exception) {
                return new List<ProspectsInfoResponse>();
            }
        }
    }
}
