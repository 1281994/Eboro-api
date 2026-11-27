using Eboro_api.Features.Customer.Services.Queries.GetByEmployee;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.Customer.Services.Queries.getCustomerInfo
{
    public class GetCustomerInfoQueryHandler : IQueryHandler<GetCustomerInfoQuery, List<CustomerInfoResponse>>
    {
        private readonly BoroContext _context;

        public GetCustomerInfoQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerInfoResponse>> Handle(GetCustomerInfoQuery query, CancellationToken cancellationToken = default)
        {
            var customersList = await _context.Customers
                .Select(c => new CustomerInfoResponse
                {
                    CustomerId = c.CustomerId,
                    EmployeeId = c.EmployeeId,
                    isPicAlreadyRegistered = _context.CustomerProfiles
                        .Any(cp => cp.CustomerId == c.CustomerId && cp.Status),
                    EmployeeName = _context.Employees
                        .Where(e => e.EmployeeId == c.EmployeeId)
                        .Select(e => e.Names + " " + e.Surname)
                        .FirstOrDefault(),
                    BranchId = c.BranchId,
                    BranchName = c.Branch != null ? c.Branch.BranchName : "PENDIENTE",
                    AreaId = c.AreaId,
                    AreaName = c.Area != null ? c.Area.Name : "PENDIENTE",
                    MaritalStatusId = c.MaritalStatusId,
                    MaritalStatusName = c.MaritalStatus != null ? c.MaritalStatus.Description : "PENDIENTE",
                    CustomerClassificationId = c.CustomerClassificationId,
                    CustomerClassificationName = c.CustomerClassification != null ? c.CustomerClassification.CustomerType : "PENDIENTE",
                    IdentCardnumber = c.IdentCardnumber ?? "N/A",
                    DocumentType = c.DocumentType,
                    IssueDate = c.IssueDate,
                    ExpirationDate = c.ExpirationDate,
                    Names = c.Names,
                    Surnames = c.Surnames,
                    Email = c.Email,
                    Nationality = c.Nationality,
                    BirthDate = c.BirthDate,
                    Age = c.Age,
                    Profession = c.Profession,
                    PersonType = c.PersonType,
                    Address = c.Address,
                    Neighborhood = c.Neighborhood,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    PhoneNumbers = c.PhoneNumbers,
                    CreatedAt = c.CreatedAt,
                    UpdateAt = c.UpdateAt,
                    Active = c.Active
                })
                .ToListAsync(cancellationToken);
            if (customersList == null || customersList.Count == 0)
            {
                return new List<CustomerInfoResponse>();
            }

            return customersList;
        }
    }
}
