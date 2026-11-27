using Eboro_api.Features.Customer.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Eboro_api.Features.Prospect.Services.Queries.GetProspectsByEmployee
{
    public class GetProspectsByEmployeeQueryHandler : IQueryHandler<GetProspectsByEmployeeQuery,ProspectsByEmployeeResponse>
    {
        private readonly BoroContext _context;
        public GetProspectsByEmployeeQueryHandler(BoroContext context)
        {
            _context = context;
        }
        public async Task<ProspectsByEmployeeResponse> Handle(GetProspectsByEmployeeQuery query, CancellationToken cancellationToken = default)
        {
            if (query.PageNumber <= 0 || query.PageSize <= 0)
            {
                throw new ArgumentException("Page number and page size must be greater than zero.");
            }

            // Obtener el rol del empleado
            var employeeRole = await _context.UserRoles
                .Where(ur => ur.User.Employee.EmployeeId == query.EmployeeId)
                .Include(ur => ur.Rol)
                .Select(ur => ur.Rol.Name).FirstOrDefaultAsync();

            // Roles con acceso a todos los prospectos
            var privilegedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "GERENTE",
                "SUPERVISOR",
                "ANALISTA DE RIESGO",
                "ADMINISTRADOR",
                "SOPORTE",
                "PROMOTOR"
            };

            var hasFullAccess = !string.IsNullOrEmpty(employeeRole) && privilegedRoles.Contains(employeeRole);

            // Obtener los prospectos según el rol
            var prospectQuery = _context.Prospects
                .Include(p => p.Employee)
                .Include(p => p.CustomerFiles)
                .Where(p => p.Active == 1)
                .AsQueryable();

            // Si el empleado NO tiene acceso completo, filtrar por su EmployeeId
            if (!hasFullAccess)
            {
                prospectQuery = prospectQuery.Where(p => p.EmployeeId == query.EmployeeId);
            }

            var filter = query.Filter?.Trim();
            if (!string.IsNullOrWhiteSpace(filter))
            {
                var tokens = filter
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();

                foreach (var token in tokens)
                {
                    var like = $"%{token}%";
                    prospectQuery = prospectQuery.Where(p =>
                        (p.IdentCardnumber != null && EF.Functions.ILike(p.IdentCardnumber, like)) ||
                        (p.Phone != null && EF.Functions.ILike(p.Phone, like)) ||
                        EF.Functions.ILike((p.Employee.Names + " " + p.Employee.Surname).Trim(), like) ||
                        (p.Names != null && EF.Functions.ILike(p.Names, like)) ||
                        (p.Surname != null && EF.Functions.ILike(p.Surname, like)) ||
                        EF.Functions.ILike(((p.Names ?? string.Empty) + " " + (p.Surname ?? string.Empty)).Trim(), like)
                    );
                }
            }

            if (!string.IsNullOrWhiteSpace(query.EmployeeName))
            {
                var like = $"%{query.EmployeeName.Trim()}%";
                prospectQuery = prospectQuery.Where(p =>
                    EF.Functions.ILike((p.Employee.Names + " " + p.Employee.Surname).Trim(), like)
                );
            }

            if (!string.IsNullOrWhiteSpace(query.ProspectStatus))
            {
                var like = $"%{query.ProspectStatus.Trim()}%";
                prospectQuery = prospectQuery.Where(p =>
                     (p.ProspectStatus != null && EF.Functions.ILike(p.ProspectStatus, like))
                );
            }

            if (!string.IsNullOrWhiteSpace(query.Phone))
            {
                var like = $"%{query.Phone.Trim()}%";
                prospectQuery = prospectQuery.Where(p =>
                     (p.Phone != null && EF.Functions.ILike(p.Phone, like))
                );
            }

            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                var like = $"%{query.Name.Trim()}%";
                prospectQuery = prospectQuery.Where(p =>
                     (p.Names != null && EF.Functions.ILike(p.Names, like)) ||
                     (p.Surname != null && EF.Functions.ILike(p.Surname, like)) ||
                     EF.Functions.ILike(((p.Names ?? string.Empty) + " " + (p.Surname ?? string.Empty)).Trim(), like)
                );
            }

            var totalProspects = await prospectQuery.CountAsync();

            var prospects = await prospectQuery
                .OrderByDescending(p => p.ProspectId)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalProspects / (double)query.PageSize);

            return new ProspectsByEmployeeResponse
            {
                TotalProspects = totalProspects,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalPages = totalPages,
                Prospects = prospects.Select(p => new Models.ProspectDto
                {
                    EmployeeId = p.EmployeeId,
                    //concat names and surname of employee
                    EmployeeName = $"{p.Employee.Names} {p.Employee.Surname}",
                    ProspectId = p.ProspectId,
                    IdentCardnumber = p.IdentCardnumber ?? string.Empty,
                    Names = p.Names ?? string.Empty,
                    Surname = p.Surname ?? string.Empty,
                    Zone = p.Zone ?? string.Empty,
                    Phone = p.Phone ?? string.Empty,
                    Amount = p.RequestedAmount,
                    RequestedAmount = p.RequestedAmount,
                    SignatureUrl = p.SignatureUrl ?? string.Empty,
                    DocumentType = p.DocumentType,
                    ExpeditionTime = p.ExpeditionTime,
                    ExpirationDate = p.ExpirationDate,
                    Nationality = p.Nationality,
                    PersonType = p.PersonType,
                    Income = p.WeekIncome ?? 00,
                    WeekIncome = p.WeekIncome,
                    BussinesType = p.BussinesType ?? "N/A",
                    ProspectStatus = p.ProspectStatus ?? string.Empty,
                    Comments = p.Comments ?? "N/A",
                    DateVisit = p.DateVisit ?? DateTime.MinValue,
                    UpdateAt = p.UpdateAt,
                    Active = p.Active,
                    CustomerFiles = p.CustomerFiles.Select(cf => new CustomerFileDto
                    {
                        UrlBackCardnumber = cf.UrlBackCardnumber,
                        UrlDocEvidencia = cf.UrlDocEvidencia,
                        UrlFrontCardnumber = cf.UrlFrontCardnumber,
                        CreateAt = cf.CreateAt,
                        UpdateAt = cf.UpdateAt
                    }).ToList()
                }).ToList()
            };


        }
    }
}
