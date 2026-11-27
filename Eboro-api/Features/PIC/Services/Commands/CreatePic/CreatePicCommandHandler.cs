using Eboro_api.Features.CreditEvaluation.Models;
using Eboro_api.Features.Customer.Models;
using Eboro_api.Features.PIC.Models;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Infrastructure.Providers.Storage;
using Eboro_api.Shared.Abstractions;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.PIC.Services.Commands.CreatePic
{
    public class CreatePicCommandHandler : ICommandHandler<CreatePicCommand>
    {
        private const string HeritageEvidenceFolder = "evidencias/negocio/patrimonio";
        private readonly BoroContext _context;
        private readonly IStorageProvider _storageProvider;

        public CreatePicCommandHandler(BoroContext context, IStorageProvider storageProvider)
        {
            _context = context;
            _storageProvider = storageProvider;
        }

        public async Task<CommandResult> Handle(CreatePicCommand command, CancellationToken cancellationToken = default)
        {
            var dto = command.Pic;
            if (dto == null)
                return CommandResult.Fail("Datos de PIC no válidos.");

            var validationError = await ValidateCatalogs(dto, cancellationToken);
            if (validationError != null)
                return CommandResult.Fail(validationError);

            var fileValidationError = ValidateEvidenceFiles(dto);
            if (fileValidationError != null)
                return CommandResult.Fail(fileValidationError);

            var normalizedIdent = NormalizeIdent(dto.Customer.IdentCardnumber);
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.IdentCardnumber != null
                    && c.IdentCardnumber.Replace("-", "").Replace(" ", "").ToUpper() == normalizedIdent, cancellationToken);

            if (customer == null)
                return CommandResult.Fail($"No existe un cliente con el número de identificación {dto.Customer.IdentCardnumber}. Primero debe convertir el prospecto a cliente.");

            var customerProfileExists = await _context.CustomerProfiles
                .AnyAsync(cp => cp.CustomerId == customer.CustomerId && cp.Status, cancellationToken);

            if (customerProfileExists)
                return CommandResult.Fail($"Ya existe un PIC activo para el cliente con cédula {dto.Customer.IdentCardnumber}.");

            var prospectSignatureUrl = await _context.Prospects
                .Where(p => p.IdentCardnumber.Replace("-", "").Replace(" ", "").ToUpper() == normalizedIdent)
                .Select(p => p.SignatureUrl)
                .FirstOrDefaultAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(prospectSignatureUrl))
                return CommandResult.Fail($"No se encontró firma del prospecto para la cédula {dto.Customer.IdentCardnumber}.");

            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);

                customer.EmployeeId = dto.Customer.EmployeeId;
                customer.BranchId = dto.Customer.BranchId;
                customer.AreaId = dto.Customer.AreaId;
                customer.MaritalStatusId = dto.Customer.MaritalStatusId;
                customer.CustomerClassificationId = 1; // Asignar clasificación predeterminada (1 - Nuevo)
                //customer.IdentCardnumber = normalizedIdent;
                customer.DocumentType = dto.Customer.DocumentType;
                customer.IssueDate = ToUtc(dto.Customer.IssueDate);
                customer.ExpirationDate = ToUtc(dto.Customer.ExpirationDate);
                customer.Names = dto.Customer.Names;
                customer.Surnames = dto.Customer.Surnames;
                customer.Nationality = dto.Customer.Nationality;
                customer.Email = NormalizeEmail(dto.Customer.Email);
                customer.BirthDate = ToUtc(dto.Customer.BirthDate);
                customer.Age = dto.Customer.Age;
                customer.Profession = dto.Customer.Profession;
                customer.PersonType = dto.Customer.PersonType;
                customer.Address = dto.Customer.Address;
                customer.Latitude = dto.Customer.Latitude;
                customer.Longitude = dto.Customer.Longitude;
                customer.PhoneNumbers = dto.Customer.PhoneNumbers;
                customer.UpdateAt = now;
                customer.Active = 1;
                customer.Neighborhood = dto.Customer.Neighborhood;

                _context.Customers.Update(customer);

                var customerProfile = new CustomerProfile
                {
                    ProfileCode = $"PC-{customer.CustomerId:D6}",
                    DateCreated = now,
                    ApprovalDate = null,
                    CustomerSignature = prospectSignatureUrl,
                    Approval = "PENDIENTE",
                    CreatedAt = now,
                    UpdatedAt = null,
                    Status = true,
                    CustomerId = customer.CustomerId,
                    EmployeeId = dto.Customer.EmployeeId,
                    IncomeFrequencyId = dto.IncomeFrequencyId
                };

                _context.CustomerProfiles.Add(customerProfile);
                await _context.SaveChangesAsync(cancellationToken);

                var economicActivity = new EconomicActivity
                {
                    Code = 0,
                    ActivityName = dto.EconomicActivity.ActivityName,
                    BusinessAddress = dto.EconomicActivity.BusinessAddress,
                    BusinessType = dto.EconomicActivity.BusinessType,
                    OperatingTime = dto.EconomicActivity.OperatingTime,
                    EmployeesNumber = dto.EconomicActivity.EmployeesNumber,
                    Latitude = dto.EconomicActivity.Latitude,
                    Longitude = dto.EconomicActivity.Longitude,
                    Observation = dto.EconomicActivity.Observation,
                    Status = true,
                    CreateAt = now,
                    UpdateAt = now,
                    CommerceCategoryId = dto.EconomicActivity.CommerceCategoryId,
                    CustomerProfileId = customerProfile.CustomerProfileId
                };

                _context.EconomicActivities.Add(economicActivity);

                var heritageEvaluation = new HeritageEvaluation
                {
                    EvaluationNumber = 0,
                    EvaluationDate = ToUtc(dto.HeritageEvaluation.EvaluationDate),
                    Observation = dto.HeritageEvaluation.Observation,
                    TotalAssets = dto.HeritageEvaluation.TotalAssets,
                    TotalLiabilities = dto.HeritageEvaluation.TotalLiabilities,
                    CreatedAt = now,
                    UpdatedAt = now,
                    Status = true
                };

                _context.HeritageEvaluations.Add(heritageEvaluation);
                await _context.SaveChangesAsync(cancellationToken);

                var createdAssets = new List<(ListAsset Asset, HeritageDetail Detail)>();
                foreach (var assetDto in dto.HeritageEvaluation.Assets)
                {
                    string itemEvidenceUrl;
                    if (assetDto.ItemEvidenceUrl != null)
                    {
                        itemEvidenceUrl = await _storageProvider.UploadFileAsync(
                            assetDto.ItemEvidenceUrl,
                            HeritageEvidenceFolder,
                            customer.IdentCardnumber!);
                        
                    }
                    else
                    {
                        itemEvidenceUrl = "N/A";
                    }
                    

                    var asset = new ListAsset
                    {
                        BrandId = assetDto.BrandId,
                        ArticleTypeId = assetDto.ArticleTypeId,
                        Code = assetDto.Code,
                        Model = assetDto.Model,
                        SerialNumber = assetDto.SerialNumber,
                        Color = assetDto.Color,
                        ItemConditions = assetDto.ItemConditions,
                        PurchasePrice = assetDto.PurchasePrice,
                        Availability = assetDto.Availability,
                        Observation = assetDto.Observation,
                        ItemEvidenceUrl = itemEvidenceUrl,
                        CreatedAt = now,
                        UpdatedAt = now,
                        Status = true
                    };

                    _context.ListAssets.Add(asset);
                    await _context.SaveChangesAsync(cancellationToken);

                    _context.CustomerItems.Add(new CustomerItems
                    {
                        CustomerId = customer.CustomerId,
                        HeritageAssetId = asset.AssetId,
                        CreatedAt = now,
                        UpdatedAt = now,
                        Status = true
                    });

                    var heritageDetail = new HeritageDetail
                    {
                        EvaluationId = heritageEvaluation.HeritageEvaluationId,
                        AssetId = asset.AssetId,
                        EstimatedValue = assetDto.EstimatedValue,
                        AmountOwed = assetDto.AmountOwed,
                        NetAssetValue = assetDto.NetAssetValue,
                        CreatedAt = now,
                        UpdatedAt = now,
                        Status = true
                    };

                    _context.HeritageDetails.Add(heritageDetail);
                    createdAssets.Add((asset, heritageDetail));
                }

                var createdPersonalReferences = new List<PersonalReference>();
                if (dto.PersonalReferences.Count > 0)
                {
                    createdPersonalReferences = dto.PersonalReferences.Select(reference => new PersonalReference
                    {
                        CustomerId = customer.CustomerId,
                        KinshipId = reference.KinshipId,
                        IdentityCard = reference.IdentityCard,
                        Fullname = reference.Fullname,
                        TimeFriendship = reference.TimeFriendship,
                        Phone = reference.Phone,
                        Address = reference.Address,
                        CreatedAt = now,
                        UpdatedAt = now,
                        Status = true
                    }).ToList();

                    _context.PersonalReferences.AddRange(createdPersonalReferences);
                }

                var createdFinalBeneficiaries = new List<FinalBeneficiary>();
                if (dto.FinalBeneficiaries.Count > 0)
                {
                    createdFinalBeneficiaries = dto.FinalBeneficiaries.Select(beneficiary => new FinalBeneficiary
                    {
                        BeneficiaryName = beneficiary.BeneficiaryName,
                        BeneficiaryLastName = beneficiary.BeneficiaryLastName,
                        OwnAction = beneficiary.OwnAction,
                        CreatedAt = now,
                        UpdatedAt = now,
                        Status = true,
                        CustomerProfileId = customerProfile.CustomerProfileId,
                        KinshipId = beneficiary.KinshipId
                    }).ToList();

                    _context.FinalBeneficiaries.AddRange(createdFinalBeneficiaries);
                }

                var creditResult = dto.CreditEvaluation != null
                    ? await CreateCreditEvaluation(dto.CreditEvaluation, now, cancellationToken)
                    : new CreditEvaluationResult();

                await _context.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);
                economicActivity.Code = economicActivity.EconomicActivityId;
                heritageEvaluation.EvaluationNumber = heritageEvaluation.HeritageEvaluationId;
                _context.EconomicActivities.Update(economicActivity);
                _context.HeritageEvaluations.Update(heritageEvaluation);
                await _context.SaveChangesAsync(cancellationToken);

                var commerceCategory = await _context.CommerceCategories
                    .FirstAsync(cc => cc.CommerceCategoryId == economicActivity.CommerceCategoryId, cancellationToken);

                // Obtener los nombres de los catálogos
                var area = await _context.Areas
                    .FirstOrDefaultAsync(a => a.AreaId == customer.AreaId, cancellationToken);
                var branch = await _context.Branches
                    .FirstOrDefaultAsync(b => b.BranchId == customer.BranchId, cancellationToken);
                var maritalStatus = await _context.MaritalStatuses
                    .FirstOrDefaultAsync(ms => ms.MaritalStatusId == customer.MaritalStatusId, cancellationToken);
                var customerClassification = await _context.CustomerClassifications
                    .FirstOrDefaultAsync(cc => cc.CustomerClassificationId == customer.CustomerClassificationId, cancellationToken);
                var incomeFrequency = await _context.IncomeFrequencies
                    .FirstOrDefaultAsync(ifr => ifr.IncomeFrequencyId == customerProfile.IncomeFrequencyId, cancellationToken);

                // Obtener kinships para referencias personales y beneficiarios
                var kinshipIds = createdPersonalReferences.Select(pr => pr.KinshipId)
                    .Concat(createdFinalBeneficiaries.Select(b => b.KinshipId))
                    .Distinct()
                    .ToList();
                var kinships = await _context.Kinships
                    .Where(k => kinshipIds.Contains(k.KinshipId))
                    .ToListAsync(cancellationToken);

                // Obtener brands y article types para assets
                var brandIds = createdAssets.Select(a => a.Asset.BrandId).Distinct().ToList();
                var brands = await _context.Brands
                    .Where(b => brandIds.Contains(b.BrandId))
                    .ToListAsync(cancellationToken);

                var articleTypeIds = createdAssets.Select(a => a.Asset.ArticleTypeId).Distinct().ToList();
                var articleTypes = await _context.ArticleTypes
                    .Where(at => articleTypeIds.Contains(at.ArticleTypeId))
                    .ToListAsync(cancellationToken);

                // Obtener macro criterios para evaluaciones crediticias
                var macroCriterionIds = creditResult.QualitativeAnalyses.Select(a => a.MacroCriterionId)
                    .Concat(creditResult.QuantitativeEvaluationDetails.Select(d => d.MacroCriterionId))
                    .Distinct()
                    .ToList();
                var macroCriteria = await _context.MacroCriteria
                    .Where(mc => macroCriterionIds.Contains(mc.MacroCriterionId))
                    .ToListAsync(cancellationToken);

                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmployeeId == customer.EmployeeId, cancellationToken);
                var employeeFullName = employee != null ? $"{employee.Names} {employee.Surname}" : null;

                var customerFiles = await GetCustomerFiles(customer.IdentCardnumber, cancellationToken);

                var response = new CreatePicResponseDto
                {
                    AreaName = area?.Name,
                    BranchName = branch?.BranchName,
                    IdentityCard = customer.IdentCardnumber ?? string.Empty,
                    DocumentType = customer.DocumentType,
                    UrlFrontIdentityCardNumber = customerFiles.FirstOrDefault()!.UrlFrontCardnumber,
                    UrlBackIdentityCardNumer = customerFiles.LastOrDefault()?.UrlBackCardnumber,
                    IssueDate = customer.IssueDate,
                    ExpirationDate = customer.ExpirationDate,
                    Name = customer.Names,
                    Surname = customer.Surnames,
                    MaritalStatusName = maritalStatus?.Description,
                    CustomerClassificationName = customerClassification?.CustomerType,
                    Profession = customer.Profession,
                    PhoneNumbers = customer.PhoneNumbers ?? new List<string>(),
                    Email = customer.Email,
                    Address = customer.Address,
                    Nationality = customer.Nationality,
                    PersonType = customer.PersonType,
                    EmployeeFullName = employeeFullName,
                    IncomeFrequencyName = incomeFrequency?.Frequency,
                    BirthDate = customer.BirthDate ?? default,
                    CustomerAge = customer.Age,
                    Commerce = new CommerceResponseDto
                    {
                        CommerceCategory = commerceCategory.CategoryName,
                        CommerceAddress = economicActivity.BusinessAddress,
                        CommerceNote = economicActivity.Observation,
                        CommerceLatitude = economicActivity.Latitude,
                        CommerceLongitude = economicActivity.Longitude,
                        CommerceName = economicActivity.ActivityName,
                        BusinessType = economicActivity.BusinessType,
                        OperatingTime = economicActivity.OperatingTime,
                        EmployeesNumber = economicActivity.EmployeesNumber
                    },
                    PersonalReferences = createdPersonalReferences.Select(pr => new PersonalReferenceResponseDto
                    {
                        IdentityCard = pr.IdentityCard,
                        FullName = pr.Fullname,
                        Phone = pr.Phone,
                        Address = pr.Address,
                        KinshipName = kinships.FirstOrDefault(k => k.KinshipId == pr.KinshipId)?.KinshipType,
                        TimeFriendship = pr.TimeFriendship
                    }).ToList(),
                    Assets = createdAssets.Select(a => new AssetResponseDto
                    {
                        Item = a.Asset.Code,
                        BrandName = brands.FirstOrDefault(b => b.BrandId == a.Asset.BrandId)?.BrandName,
                        ItemTypeName = articleTypes.FirstOrDefault(at => at.ArticleTypeId == a.Asset.ArticleTypeId)?.ItemName,
                        Model = a.Asset.Model,
                        SerialNumber = a.Asset.SerialNumber,
                        Color = a.Asset.Color,
                        ItemConditions = a.Asset.ItemConditions,
                        Observation = a.Asset.Observation,
                        Availability = a.Asset.Availability,
                        PurchasePrice = a.Asset.PurchasePrice,
                        EstimatedValue = a.Detail.EstimatedValue,
                        AmountOwed = a.Detail.AmountOwed,
                        NetAssetValue = a.Detail.NetAssetValue,
                        ItemEvidencePdf = a.Asset.ItemEvidenceUrl
                    }).ToList(),
                    AssetEvaluation = new AssetEvaluationResponseDto
                    {
                        EvaluationDate = heritageEvaluation.EvaluationDate,
                        Observation = heritageEvaluation.Observation,
                        TotalAssets = heritageEvaluation.TotalAssets,
                        TotalLiabilities = heritageEvaluation.TotalLiabilities
                    },
                    QualitativeEvaluations = creditResult.QualitativeEvaluation != null
                        ? new List<QualitativeEvaluationResponseDto>
                        {
                            new()
                            {
                                ContextTag = null,
                                EvaluationDate = creditResult.QualitativeEvaluation.EvaluationDate.ToDateTime(TimeOnly.MinValue),
                                TotalWeight = creditResult.QualitativeEvaluation.TotalWeight,
                                TotalValuation = creditResult.QualitativeEvaluation.TotalRating,
                                AppreciationAnalysis = creditResult.QualitativeEvaluation.Assessment,
                                Status = creditResult.QualitativeEvaluation.IsActive ?? true,
                                QualitativeEvaluationDetails = creditResult.QualitativeEvaluationDetails.Select(d => new QualitativeEvaluationDetailResponseDto
                                {
                                    RatingValue = d.Rating,
                                    Status = d.Status
                                }).ToList(),
                                Analyses = creditResult.QualitativeAnalyses.Select(a => new QualitativeAnalysisResponseDto
                                {
                                    MacroCriterionName = macroCriteria.FirstOrDefault(mc => mc.MacroCriterionId == a.MacroCriterionId)?.Name,
                                    AnalysisCode = a.AnalysisCode,
                                    AnalysisDate = a.AnalysisDate.ToDateTime(TimeOnly.MinValue),
                                    PercentageWeight = a.PercentageWeight,
                                    QuestionnaireId =  a.QuestionnaireId,
                                    AverageScore = a.AverageScore,
                                    Rating = creditResult.QualitativeEvaluationDetails
                                        .Where(d => d.QualitativeAnalysisId == a.QualitativeAnalysisId)
                                        .Select(d => d.Rating)
                                        .FirstOrDefault(),
                                    Details = creditResult.QualitativeAnalysisDetails
                                        .Where(d => d.QualitativeAnalysisId == a.QualitativeAnalysisId)
                                        .Select(d => new QualitativeAnalysisDetailResponseDto
                                        {
                                            ConsultedSourceId = 1,
                                            MacroCriterionQuestionId = d.MacroCriterionQuestionId,
                                            EquivalenceScaleId = d.EquivalenceScaleId
                                        }).ToList()
                                }).ToList()
                            }
                        }
                        : new List<QualitativeEvaluationResponseDto>(),
                    QuantitativeEvaluation = creditResult.QuantitativeEvaluation != null
                        ? new QuantitativeEvaluationResponseDto
                        {
                            TotalPositive = creditResult.QuantitativeEvaluation.TotalPositive,
                            TotalNegative = creditResult.QuantitativeEvaluation.TotalNegative,
                            NetFlow = creditResult.QuantitativeEvaluation.NetCashFlow,
                            AbilityPay = creditResult.QuantitativeEvaluation.PaymentCapacity,
                            EvaluationDate = creditResult.QuantitativeEvaluation.EvaluationDate.ToDateTime(TimeOnly.MinValue),
                            AppreciationAnalysis = creditResult.QuantitativeEvaluation.AnalystAssessment,
                            Status = creditResult.QuantitativeEvaluation.IsActive,
                            Details = creditResult.QuantitativeEvaluationDetails.Select(d => new QuantitativeEvaluationDetailResponseDto
                            {
                                MacroCriterionName = macroCriteria.FirstOrDefault(mc => mc.MacroCriterionId == d.MacroCriterionId)?.Name,
                                ValueReceived = d.ReceivedValue
                            }).ToList()
                        }
                        : null,
                    Beneficiarie = createdFinalBeneficiaries.Select(b => new BeneficiaryResponseDto
                    {
                        BeneficiaryName = b.BeneficiaryName,
                        BeneficiaryLastName = b.BeneficiaryLastName,
                        OwnAction = b.OwnAction,
                        KinshipName = kinships.FirstOrDefault(k => k.KinshipId == b.KinshipId)?.KinshipType
                    }).FirstOrDefault()
                };

                return CommandResult.Ok("PIC creado exitosamente.", response);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(cancellationToken);
                return CommandResult.Fail($"Error al crear PIC: {BuildErrorMessage(ex)}");
            }
        }

        private async Task<string?> ValidateCatalogs(CreatePicDto dto, CancellationToken cancellationToken)
        {
            if (!await _context.Employees.AnyAsync(e => e.EmployeeId == dto.Customer.EmployeeId, cancellationToken))
                return $"EmployeeId {dto.Customer.EmployeeId} no encontrado.";

            if (!await _context.Branches.AnyAsync(e => e.BranchId == dto.Customer.BranchId, cancellationToken))
                return $"BranchId {dto.Customer.BranchId} no encontrado.";

            if (!await _context.Areas.AnyAsync(e => e.AreaId == dto.Customer.AreaId, cancellationToken))
                return $"AreaId {dto.Customer.AreaId} no encontrado.";

            if (!await _context.MaritalStatuses.AnyAsync(e => e.MaritalStatusId == dto.Customer.MaritalStatusId, cancellationToken))
                return $"MaritalStatusId {dto.Customer.MaritalStatusId} no encontrado.";

            if (!await _context.IncomeFrequencies.AnyAsync(e => e.IncomeFrequencyId == dto.IncomeFrequencyId, cancellationToken))
                return $"IncomeFrequencyId {dto.IncomeFrequencyId} no encontrado.";

            if (!await _context.CommerceCategories.AnyAsync(e => e.CommerceCategoryId == dto.EconomicActivity.CommerceCategoryId, cancellationToken))
                return $"CommerceCategoryId {dto.EconomicActivity.CommerceCategoryId} no encontrado.";

            var kinshipIds = dto.PersonalReferences.Select(r => r.KinshipId)
                .Concat(dto.FinalBeneficiaries.Select(b => b.KinshipId))
                .Distinct()
                .ToList();
            var missingKinships = await MissingIds(_context.Kinships, kinshipIds, e => e.KinshipId, cancellationToken);
            if (missingKinships.Count > 0)
                return $"KinshipId no encontrados: {string.Join(", ", missingKinships)}.";

            var brandIds = dto.HeritageEvaluation.Assets.Select(a => a.BrandId).Distinct().ToList();
            var missingBrands = await MissingIds(_context.Brands, brandIds, e => e.BrandId, cancellationToken);
            if (missingBrands.Count > 0)
                return $"BrandId no encontrados: {string.Join(", ", missingBrands)}.";

            var articleTypeIds = dto.HeritageEvaluation.Assets.Select(a => a.ArticleTypeId).Distinct().ToList();
            var missingArticleTypes = await MissingIds(_context.ArticleTypes, articleTypeIds, e => e.ArticleTypeId, cancellationToken);
            if (missingArticleTypes.Count > 0)
                return $"ArticleTypeId no encontrados: {string.Join(", ", missingArticleTypes)}.";

            if (dto.CreditEvaluation != null)
                return await ValidateCreditEvaluation(dto.CreditEvaluation, cancellationToken);

            return null;
        }

        private static string? ValidateEvidenceFiles(CreatePicDto dto)
        {
            for (var i = 0; i < dto.HeritageEvaluation.Assets.Count; i++)
            {
                var file = dto.HeritageEvaluation.Assets[i].ItemEvidenceUrl;

                if (file.Length <= 0)
                    return $"ItemEvidenceUrl no puede estar vacío para el activo patrimonial en la posición {i}.";
            }

            return null;
        }

        private async Task<string?> ValidateCreditEvaluation(CreateCreditEvaluationDto dto, CancellationToken cancellationToken)
        {
            if (dto.CustomerId <= 0)
                return "ProspectId es requerido para la evaluación crediticia.";

            if (dto.Qualitative == null && dto.Quantitative == null)
                return "Debe enviar al menos datos para evaluación Cualitativa o Cuantitativa.";

            if (!await _context.Prospects.AnyAsync(p => p.ProspectId == dto.CustomerId, cancellationToken))
                return $"Prospecto con ID {dto.CustomerId} no encontrado.";

            if (dto.Qualitative != null)
            {
                var macroIds = dto.Qualitative.Analyses.Select(a => a.MacroCriterionId).Distinct().ToList();
                var missingMacros = await MissingIds(_context.MacroCriteria, macroIds, e => e.MacroCriterionId, cancellationToken);
                if (missingMacros.Count > 0)
                    return $"MacroCriterionId cualitativos no encontrados: {string.Join(", ", missingMacros)}.";

                var questionnaireIds = dto.Qualitative.Analyses.Select(a => a.QuestionnaireId).Distinct().ToList();
                var missingQuestionnaires = await MissingIds(_context.Questionnaires, questionnaireIds, e => e.QuestionnaireId, cancellationToken);
                if (missingQuestionnaires.Count > 0)
                    return $"QuestionnaireId no encontrados: {string.Join(", ", missingQuestionnaires)}.";
            }

            if (dto.Quantitative != null)
            {
                var macroIds = dto.Quantitative.Details.Select(a => a.MacroCriterionId).Distinct().ToList();
                var missingMacros = await MissingIds(_context.MacroCriteria, macroIds, e => e.MacroCriterionId, cancellationToken);
                if (missingMacros.Count > 0)
                    return $"MacroCriterionId cuantitativos no encontrados: {string.Join(", ", missingMacros)}.";
            }

            return null;
        }

        private async Task<CreditEvaluationResult> CreateCreditEvaluation(CreateCreditEvaluationDto dto, DateTime now, CancellationToken cancellationToken)
        {
            var result = new CreditEvaluationResult();

            if (dto.Qualitative != null)
            {
                var analysisEntities = dto.Qualitative.Analyses.Select(a => new QualitativeAnalysis
                {
                    MacroCriterionId = a.MacroCriterionId,
                    QuestionnaireId = a.QuestionnaireId,
                    AnalysisCode = a.AnalysisCode,
                    AnalysisDate = a.AnalysisDate,
                    PercentageWeight = a.PercentageWeight,
                    AverageScore = a.AverageScore,
                    Status = true
                }).ToList();

                _context.QualitativeAnalyses.AddRange(analysisEntities);
                await _context.SaveChangesAsync(cancellationToken);

                var analysisDetails = new List<QualitativeAnalysisDetail>();
                for (var i = 0; i < dto.Qualitative.Analyses.Count; i++)
                {
                    foreach (var sourceAnswers in dto.Qualitative.Analyses[i].Details)
                    {
                        analysisDetails.AddRange(sourceAnswers.Details.Select(detail => new QualitativeAnalysisDetail
                        {
                            QualitativeAnalysisId = analysisEntities[i].QualitativeAnalysisId,
                            MacroCriterionQuestionId = detail.MacroCriterionQuestionId,
                            EquivalenceScaleId = detail.EquivalenceScaleId
                        }));
                    }
                }

                _context.QualitativeAnalysisDetails.AddRange(analysisDetails);
                await _context.SaveChangesAsync(cancellationToken);

                result.QualitativeAnalyses = analysisEntities;
                result.QualitativeAnalysisDetails = analysisDetails;

                var qualitativeEvaluation = new QualitativeEvaluation
                {
                    CustomerId = dto.CustomerId,
                    EvaluationDate = dto.EvaluationDate,
                    TotalWeight = dto.Qualitative.TotalWeight,
                    TotalRating = dto.Qualitative.TotalRating,
                    Assessment = dto.Qualitative.Assessment,
                    CreatedAt = now,
                    UpdatedAt = now,
                    IsActive = true
                };

                _context.QualitativeEvaluations.Add(qualitativeEvaluation);
                await _context.SaveChangesAsync(cancellationToken);

                var evaluationDetails = new List<QualitativeEvaluationDetail>();
                for (var i = 0; i < dto.Qualitative.Analyses.Count; i++)
                {
                    evaluationDetails.Add(new QualitativeEvaluationDetail
                    {
                        QualitativeEvaluationId = qualitativeEvaluation.QualitativeEvaluationId,
                        QualitativeAnalysisId = analysisEntities[i].QualitativeAnalysisId,
                        Rating = dto.Qualitative.Analyses[i].Rating,
                        CreatedAt = now,
                        UpdatedAt = now,
                        Status = true
                    });
                }

                _context.QualitativeEvaluationDetails.AddRange(evaluationDetails);
                result.QualitativeEvaluationId = qualitativeEvaluation.QualitativeEvaluationId;
                result.QualitativeEvaluation = qualitativeEvaluation;
                result.QualitativeEvaluationDetails = evaluationDetails;
            }

            if (dto.Quantitative != null)
            {
                var quantitativeEvaluation = new QuantitativeEvaluation
                {
                    CustomerId = dto.CustomerId,
                    EvaluationDate = dto.EvaluationDate,
                    TotalPositive = dto.Quantitative.TotalPositive,
                    TotalNegative = dto.Quantitative.TotalNegative,
                    NetCashFlow = dto.Quantitative.NetCashFlow,
                    PaymentCapacity = dto.Quantitative.PaymentCapacity,
                    AnalystAssessment = dto.Quantitative.AnalystAssessment,
                    CreatedAt = now,
                    UpdatedAt = now,
                    IsActive = true
                };

                _context.QuantitativeEvaluations.Add(quantitativeEvaluation);
                await _context.SaveChangesAsync(cancellationToken);

                var quantitativeDetails = dto.Quantitative.Details.Select(detail => new QuantitativeEvaluationDetail
                {
                    QuantitativeEvaluationId = quantitativeEvaluation.QuantitativeEvaluationId,
                    MacroCriterionId = detail.MacroCriterionId,
                    ReceivedValue = detail.ReceivedValue,
                    CreatedAt = now,
                    UpdatedAt = null,
                    IsActive = true
                }).ToList();

                _context.QuantitativeEvaluationDetails.AddRange(quantitativeDetails);

                result.QuantitativeEvaluationId = quantitativeEvaluation.QuantitativeEvaluationId;
                result.QuantitativeEvaluation = quantitativeEvaluation;
                result.QuantitativeEvaluationDetails = quantitativeDetails;
            }

            return result;
        }

        private static DateTime ToUtc(DateTime value)
        {
            return value.Kind == DateTimeKind.Utc
                ? value
                : DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        private static string NormalizeIdent(string identCardnumber)
        {
            return identCardnumber.Trim().Replace("-", "").Replace(" ", "").ToUpperInvariant();
        }

        private static string? NormalizeEmail(string? email)
        {
            var normalizedEmail = email?.Trim();
            return string.IsNullOrWhiteSpace(normalizedEmail) ? null : normalizedEmail.ToLowerInvariant();
        }

        private static string BuildErrorMessage(Exception ex)
        {
            var message = ex.Message;
            var inner = ex.InnerException;
            while (inner != null)
            {
                message += $" | InnerException: {inner.Message}";
                inner = inner.InnerException;
            }

            return message;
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

        private static async Task<List<TKey>> MissingIds<TEntity, TKey>(
            IQueryable<TEntity> source,
            List<TKey> ids,
            System.Linq.Expressions.Expression<Func<TEntity, TKey>> keySelector,
            CancellationToken cancellationToken)
            where TKey : notnull
        {
            if (ids.Count == 0)
                return new List<TKey>();

            var existingIds = await source
                .Select(keySelector)
                .Where(id => ids.Contains(id))
                .ToListAsync(cancellationToken);

            return ids.Except(existingIds).ToList();
        }

        private class CreditEvaluationResult
        {
            public int? QualitativeEvaluationId { get; set; }
            public int? QuantitativeEvaluationId { get; set; }
            public QualitativeEvaluation? QualitativeEvaluation { get; set; }
            public QuantitativeEvaluation? QuantitativeEvaluation { get; set; }
            public List<QualitativeEvaluationDetail> QualitativeEvaluationDetails { get; set; } = new();
            public List<QuantitativeEvaluationDetail> QuantitativeEvaluationDetails { get; set; } = new();
            public List<QualitativeAnalysis> QualitativeAnalyses { get; set; } = new();
            public List<QualitativeAnalysisDetail> QualitativeAnalysisDetails { get; set; } = new();
        }
    }
}
