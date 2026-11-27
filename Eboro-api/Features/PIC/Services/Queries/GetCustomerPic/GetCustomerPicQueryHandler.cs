using Eboro_api.Features.CreditEvaluation.Services;
using Eboro_api.Features.CreditEvaluation.Services.Queries.GetCreditEvaluationsByProspect;
using Eboro_api.Features.Customer.Models;
using Eboro_api.Features.Customer.Services.Queries;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.PIC.Services.Queries.GetCustomerPic
{
    public class GetCustomerPicQueryHandler : IQueryHandler<GetCustomerPicQuery, CustomerPicResponse?>
    {
        private readonly BoroContext _context;
        private readonly IQueryHandler<GetCreditEvaluationsByProspectQuery, CreditEvaluationsByCustomerResponse> _creditEvaluationsHandler;

        public GetCustomerPicQueryHandler(
            BoroContext context,
            IQueryHandler<GetCreditEvaluationsByProspectQuery, CreditEvaluationsByCustomerResponse> creditEvaluationsHandler)
        {
            _context = context;
            _creditEvaluationsHandler = creditEvaluationsHandler;
        }

        public async Task<CustomerPicResponse?> Handle(GetCustomerPicQuery query, CancellationToken cancellationToken = default)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .Include(c => c.Employee)
                .Include(c => c.Branch)
                .Include(c => c.Area)
                .Include(c => c.MaritalStatus)
                .Include(c => c.CustomerClassification)
                .FirstOrDefaultAsync(c => c.CustomerId == query.CustomerId, cancellationToken);

            if (customer == null)
                return null;

            var customerProfile = await _context.CustomerProfiles
                .AsNoTracking()
                .Include(cp => cp.Employee)
                .Include(cp => cp.IncomeFrequency)
                .Where(cp => cp.CustomerId == query.CustomerId && cp.Status)
                .OrderByDescending(cp => cp.CustomerProfileId)
                .FirstOrDefaultAsync(cancellationToken);

            if (customerProfile == null)
                return null;

            // Get AmountRequested from Prospect by IdentCardnumber
            var amountRequested = await GetAmountRequestedFromProspect(customer.IdentCardnumber, cancellationToken);

            var customerInfo = new CustomerInfoResponse
            {
                CustomerId = customer.CustomerId,
                EmployeeId = customer.EmployeeId,
                isPicAlreadyRegistered = true,
                EmployeeName = $"{customer.Employee.Names} {customer.Employee.Surname}",
                BranchId = customer.BranchId,
                BranchName = customer.Branch?.BranchName ?? "PENDIENTE",
                AreaId = customer.AreaId,
                AreaName = customer.Area?.Name ?? "PENDIENTE",
                MaritalStatusId = customer.MaritalStatusId,
                MaritalStatusName = customer.MaritalStatus?.Description ?? "PENDIENTE",
                CustomerClassificationId = customer.CustomerClassificationId,
                CustomerClassificationName = customer.CustomerClassification?.CustomerType ?? "PENDIENTE",
                IdentCardnumber = customer.IdentCardnumber ?? "N/A",
                DocumentType = customer.DocumentType,
                IssueDate = customer.IssueDate,
                ExpirationDate = customer.ExpirationDate,
                Names = customer.Names,
                Surnames = customer.Surnames,
                Email = customer.Email,
                Nationality = customer.Nationality,
                BirthDate = customer.BirthDate,
                Age = customer.Age,
                Profession = customer.Profession,
                PersonType = customer.PersonType,
                Address = customer.Address,
                Neighborhood = customer.Neighborhood,
                AmountRequested = amountRequested,
                Latitude = customer.Latitude,
                Longitude = customer.Longitude,
                PhoneNumbers = customer.PhoneNumbers,
                CreatedAt = customer.CreatedAt,
                UpdateAt = customer.UpdateAt,
                Active = customer.Active
            };

            customerInfo.Zone = await GetZone(customer.IdentCardnumber, cancellationToken);
            customerInfo.CustomerFiles = await GetCustomerFiles(customer.IdentCardnumber, cancellationToken);

            var response = new CustomerPicResponse
            {
                Customer = customerInfo,
                CustomerProfile = new PicCustomerProfileResponse
                {
                    CustomerProfileId = customerProfile.CustomerProfileId,
                    ProfileCode = customerProfile.ProfileCode,
                    DateCreated = customerProfile.DateCreated,
                    ApprovalDate = customerProfile.ApprovalDate,
                    CustomerSignature = customerProfile.CustomerSignature,
                    Approval = customerProfile.Approval,
                    CreatedAt = customerProfile.CreatedAt,
                    UpdatedAt = customerProfile.UpdatedAt,
                    Status = customerProfile.Status,
                    CustomerId = customerProfile.CustomerId,
                    EmployeeId = customerProfile.EmployeeId,
                    EmployeeName = $"{customerProfile.Employee.Names} {customerProfile.Employee.Surname}",
                    IncomeFrequencyId = customerProfile.IncomeFrequencyId,
                    IncomeFrequencyName = customerProfile.IncomeFrequency.Frequency ?? string.Empty
                }
            };

            response.EconomicActivity = await GetEconomicActivity(customerProfile.CustomerProfileId, cancellationToken);
            response.HeritageEvaluation = await GetHeritageEvaluation(query.CustomerId, cancellationToken);
            response.PersonalReferences = await GetPersonalReferences(query.CustomerId, cancellationToken);
            response.FinalBeneficiaries = await GetFinalBeneficiaries(customerProfile.CustomerProfileId, cancellationToken);
            response.CreditEvaluation = await _creditEvaluationsHandler.Handle(
                new GetCreditEvaluationsByProspectQuery { CustomerId = query.CustomerId },
                cancellationToken);

            return response;
        }

        private async Task<decimal> GetAmountRequestedFromProspect(string? identCardnumber, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(identCardnumber))
                return 0;

            var amount = await _context.Prospects
                .AsNoTracking()
                .Where(p => p.IdentCardnumber == identCardnumber)
                .Select(p => p.RequestedAmount)
                .FirstOrDefaultAsync(cancellationToken);

            return amount;
        }

        private async Task<string?> GetZone(string? identCardnumber, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(identCardnumber))
                return null;

            return await _context.Prospects
                .AsNoTracking()
                .Where(p => p.IdentCardnumber == identCardnumber)
                .Select(p => p.Zone)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<List<CustomerFileDto>> GetCustomerFiles(string? identCardnumber, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(identCardnumber))
                return new List<CustomerFileDto>();

            return await _context.CustomerFiles
                .AsNoTracking()
                .Join(_context.Prospects,
                    cf => cf.ProspectId,
                    p => p.ProspectId,
                    (cf, p) => new { cf, p })
                .Where(x => x.p.IdentCardnumber == identCardnumber)
                .Select(x => new CustomerFileDto
                {
                    IdentCardnumber = x.p.IdentCardnumber ?? "N/A",
                    UrlFrontCardnumber = x.cf.UrlFrontCardnumber,
                    UrlBackCardnumber = x.cf.UrlBackCardnumber,
                    UrlDocEvidencia = x.cf.UrlDocEvidencia,
                    CreateAt = x.cf.CreateAt,
                    UpdateAt = x.cf.UpdateAt
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<PicEconomicActivityResponse?> GetEconomicActivity(
            int customerProfileId,
            CancellationToken cancellationToken)
        {
            return await _context.EconomicActivities
                .AsNoTracking()
                .Include(ea => ea.CommerceCategory)
                .Where(ea => ea.CustomerProfileId == customerProfileId && ea.Status)
                .OrderByDescending(ea => ea.EconomicActivityId)
                .Select(ea => new PicEconomicActivityResponse
                {
                    EconomicActivityId = ea.EconomicActivityId,
                    Code = ea.Code,
                    ActivityName = ea.ActivityName,
                    BusinessAddress = ea.BusinessAddress,
                    BusinessType = ea.BusinessType,
                    OperatingTime = ea.OperatingTime,
                    EmployeesNumber = ea.EmployeesNumber,
                    Latitude = ea.Latitude,
                    Longitude = ea.Longitude,
                    Observation = ea.Observation,
                    Status = ea.Status,
                    CreateAt = ea.CreateAt,
                    UpdateAt = ea.UpdateAt,
                    CommerceCategoryId = ea.CommerceCategoryId,
                    CommerceCategoryName = ea.CommerceCategory.CategoryName
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<PicHeritageEvaluationResponse?> GetHeritageEvaluation(
            int customerId,
            CancellationToken cancellationToken)
        {
            // Optimized: Get customer asset IDs first
            var customerAssetIds = await _context.CustomerItems
                .AsNoTracking()
                .Where(item => item.CustomerId == customerId && item.Status)
                .Select(item => item.HeritageAssetId)
                .ToListAsync(cancellationToken);

            if (!customerAssetIds.Any())
                return null;

            var customerAssetMap = customerAssetIds.ToHashSet();

            // Optimized: Get heritage evaluation ID in a single query
            var heritageEvaluationId = await _context.HeritageDetails
                .AsNoTracking()
                .Where(detail => detail.Status && customerAssetMap.Contains(detail.AssetId))
                .OrderByDescending(detail => detail.EvaluationId)
                .Select(detail => detail.EvaluationId)
                .FirstOrDefaultAsync(cancellationToken);

            if (heritageEvaluationId == 0)
                return null;

            // Optimized: Load heritage evaluation with all related data in a single query using split query
            var heritageEvaluation = await _context.HeritageEvaluations
                .AsNoTracking()
                .AsSplitQuery()
                .Include(evaluation => evaluation.HeritageDetails.Where(detail => detail.Status && customerAssetMap.Contains(detail.AssetId)))
                    .ThenInclude(detail => detail.ListAsset)
                        .ThenInclude(asset => asset.Brand)
                .Include(evaluation => evaluation.HeritageDetails.Where(detail => detail.Status && customerAssetMap.Contains(detail.AssetId)))
                    .ThenInclude(detail => detail.ListAsset)
                        .ThenInclude(asset => asset.ArticleType)
                .FirstOrDefaultAsync(evaluation => evaluation.HeritageEvaluationId == heritageEvaluationId, cancellationToken);

            if (heritageEvaluation == null)
                return null;

            return new PicHeritageEvaluationResponse
            {
                HeritageEvaluationId = heritageEvaluation.HeritageEvaluationId,
                EvaluationNumber = heritageEvaluation.EvaluationNumber,
                EvaluationDate = heritageEvaluation.EvaluationDate,
                Observation = heritageEvaluation.Observation,
                TotalAssets = heritageEvaluation.TotalAssets,
                TotalLiabilities = heritageEvaluation.TotalLiabilities,
                CreatedAt = heritageEvaluation.CreatedAt,
                UpdatedAt = heritageEvaluation.UpdatedAt,
                Status = heritageEvaluation.Status,
                Assets = heritageEvaluation.HeritageDetails
                    .Select(detail => new PicHeritageAssetResponse
                    {
                        DetailId = detail.DetailId,
                        AssetId = detail.AssetId,
                        BrandId = detail.ListAsset.BrandId,
                        BrandName = detail.ListAsset.Brand.BrandName,
                        ArticleTypeId = detail.ListAsset.ArticleTypeId,
                        ArticleTypeName = detail.ListAsset.ArticleType.ItemName,
                        Code = detail.ListAsset.Code,
                        Model = detail.ListAsset.Model,
                        SerialNumber = detail.ListAsset.SerialNumber,
                        Color = detail.ListAsset.Color,
                        ItemConditions = detail.ListAsset.ItemConditions,
                        PurchasePrice = detail.ListAsset.PurchasePrice,
                        Availability = detail.ListAsset.Availability,
                        Observation = detail.ListAsset.Observation,
                        ItemEvidenceUrl = detail.ListAsset.ItemEvidenceUrl,
                        EstimatedValue = detail.EstimatedValue,
                        AmountOwed = detail.AmountOwed,
                        NetAssetValue = detail.NetAssetValue
                    })
                    .ToList()
            };
        }

        private async Task<List<PicPersonalReferenceResponse>> GetPersonalReferences(
            int customerId,
            CancellationToken cancellationToken)
        {
            return await _context.PersonalReferences
                .AsNoTracking()
                .Include(reference => reference.Kinship)
                .Where(reference => reference.CustomerId == customerId && reference.Status)
                .OrderBy(reference => reference.ReferenceId)
                .Select(reference => new PicPersonalReferenceResponse
                {
                    ReferenceId = reference.ReferenceId,
                    KinshipId = reference.KinshipId,
                    KinshipName = reference.Kinship.KinshipType,
                    IdentityCard = reference.IdentityCard,
                    Fullname = reference.Fullname,
                    TimeFriendship = reference.TimeFriendship,
                    Phone = reference.Phone,
                    Address = reference.Address,
                    CreatedAt = reference.CreatedAt,
                    UpdatedAt = reference.UpdatedAt,
                    Status = reference.Status
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<List<PicFinalBeneficiaryResponse>> GetFinalBeneficiaries(
            int customerProfileId,
            CancellationToken cancellationToken)
        {
            return await _context.FinalBeneficiaries
                .AsNoTracking()
                .Include(beneficiary => beneficiary.Kinship)
                .Where(beneficiary => beneficiary.CustomerProfileId == customerProfileId && beneficiary.Status)
                .OrderBy(beneficiary => beneficiary.FinalBeneficiaryId)
                .Select(beneficiary => new PicFinalBeneficiaryResponse
                {
                    FinalBeneficiaryId = beneficiary.FinalBeneficiaryId,
                    BeneficiaryName = beneficiary.BeneficiaryName,
                    BeneficiaryLastName = beneficiary.BeneficiaryLastName,
                    OwnAction = beneficiary.OwnAction,
                    KinshipId = beneficiary.KinshipId,
                    KinshipName = beneficiary.Kinship.KinshipType,
                    CreatedAt = beneficiary.CreatedAt,
                    UpdatedAt = beneficiary.UpdatedAt,
                    Status = beneficiary.Status
                })
                .ToListAsync(cancellationToken);
        }
    }
}
