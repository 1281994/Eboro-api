using Eboro_api.Features.CreditEvaluation.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.PIC.Services.Queries.GetPicCatalogs
{
    public class GetPicCatalogsQueryHandler : IQueryHandler<GetPicCatalogsQuery, PicCatalogsResponse>
    {
        private readonly BoroContext _context;

        public GetPicCatalogsQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<PicCatalogsResponse> Handle(GetPicCatalogsQuery query, CancellationToken cancellationToken = default)
        {
            var employeesQuery = _context.Employees.AsNoTracking();
            if (query.OnlyActive)
                employeesQuery = employeesQuery.Where(e => e.Active == 1);

            var branchesQuery = _context.Branches.AsNoTracking();
            if (query.OnlyActive)
                branchesQuery = branchesQuery.Where(e => e.Status);

            var areasQuery = _context.Areas.AsNoTracking();
            if (query.OnlyActive)
                areasQuery = areasQuery.Where(e => e.Status);

            var maritalStatusesQuery = _context.MaritalStatuses.AsNoTracking();
            if (query.OnlyActive)
                maritalStatusesQuery = maritalStatusesQuery.Where(e => e.Status);

            var customerClassificationsQuery = _context.CustomerClassifications.AsNoTracking();
            if (query.OnlyActive)
                customerClassificationsQuery = customerClassificationsQuery.Where(e => e.Status);

            var incomeFrequenciesQuery = _context.IncomeFrequencies.AsNoTracking();
            if (query.OnlyActive)
                incomeFrequenciesQuery = incomeFrequenciesQuery.Where(e => e.Status);

            var commerceCategoriesQuery = _context.CommerceCategories.AsNoTracking();
            if (query.OnlyActive)
                commerceCategoriesQuery = commerceCategoriesQuery.Where(e => e.Status);

            var kinshipsQuery = _context.Kinships.AsNoTracking();
            if (query.OnlyActive)
                kinshipsQuery = kinshipsQuery.Where(e => e.Status);

            var brandsQuery = _context.Brands.AsNoTracking();
            if (query.OnlyActive)
                brandsQuery = brandsQuery.Where(e => e.Status);

            var articleTypesQuery = _context.ArticleTypes.AsNoTracking();
            if (query.OnlyActive)
                articleTypesQuery = articleTypesQuery.Where(e => e.Status);

            var questionnairesQuery = _context.Questionnaires.AsNoTracking();
            if (query.OnlyActive)
                questionnairesQuery = questionnairesQuery.Where(e => e.Status);

            var macroCriteriaQuery = _context.MacroCriteria.AsNoTracking();
            if (query.OnlyActive)
                macroCriteriaQuery = macroCriteriaQuery.Where(e => e.Status);

            if (query.RequestedAmount.HasValue)
            {
                var requestedAmount = query.RequestedAmount.Value;
                macroCriteriaQuery = macroCriteriaQuery.Where(m =>
                    !m.MacroCriterionWeights.Any(w => w.State) ||
                    m.MacroCriterionWeights.Any(w =>
                        w.State &&
                        requestedAmount >= w.MinAmount &&
                        requestedAmount <= w.MaxAmount));
            }

            var response = new PicCatalogsResponse
            {
                Employees = await employeesQuery
                    .OrderBy(e => e.Names)
                    .ThenBy(e => e.Surname)
                    .Select(e => new PicEmployeeOptionResponse
                    {
                        Id = e.EmployeeId,
                        Name = (e.Names + " " + e.Surname).Trim(),
                        Code = e.CodeEmployee,
                        AssignedPhone = e.AssignedPhone
                    })
                    .ToListAsync(cancellationToken),

                Branches = await branchesQuery
                    .OrderBy(e => e.BranchName)
                    .Select(e => new PicBranchOptionResponse
                    {
                        Id = e.BranchId,
                        Name = e.BranchName,
                        AreaId = e.AreaId,
                        Code = e.Code
                    })
                    .ToListAsync(cancellationToken),

                Areas = await areasQuery
                    .OrderBy(e => e.Name)
                    .Select(e => new PicAreaOptionResponse
                    {
                        Id = e.AreaId,
                        Name = e.Name,
                        AreaCode = e.AreaCode
                    })
                    .ToListAsync(cancellationToken),

                MaritalStatuses = await maritalStatusesQuery
                    .OrderBy(e => e.Description)
                    .Select(e => new PicOptionResponse
                    {
                        Id = e.MaritalStatusId,
                        Name = e.Description
                    })
                    .ToListAsync(cancellationToken),

                CustomerClassifications = await customerClassificationsQuery
                    .OrderBy(e => e.CustomerType)
                    .Select(e => new PicOptionResponse
                    {
                        Id = e.CustomerClassificationId,
                        Name = e.CustomerType
                    })
                    .ToListAsync(cancellationToken),

                IncomeFrequencies = await incomeFrequenciesQuery
                    .OrderBy(e => e.Frequency)
                    .Select(e => new PicOptionResponse
                    {
                        Id = e.IncomeFrequencyId,
                        Name = e.Frequency ?? string.Empty
                    })
                    .ToListAsync(cancellationToken),

                CommerceCategories = await commerceCategoriesQuery
                    .OrderBy(e => e.CategoryName)
                    .Select(e => new PicCommerceCategoryOptionResponse
                    {
                        Id = e.CommerceCategoryId,
                        Name = e.CategoryName,
                        Code = e.Code,
                        Note = e.Note
                    })
                    .ToListAsync(cancellationToken),

                Kinships = await kinshipsQuery
                    .OrderBy(e => e.KinshipType)
                    .Select(e => new PicOptionResponse
                    {
                        Id = e.KinshipId,
                        Name = e.KinshipType
                    })
                    .ToListAsync(cancellationToken),

                Brands = await brandsQuery
                    .OrderBy(e => e.BrandName)
                    .Select(e => new PicOptionResponse
                    {
                        Id = e.BrandId,
                        Name = e.BrandName
                    })
                    .ToListAsync(cancellationToken),

                ArticleTypes = await articleTypesQuery
                    .OrderBy(e => e.ItemName)
                    .Select(e => new PicOptionResponse
                    {
                        Id = e.ArticleTypeId,
                        Name = e.ItemName
                    })
                    .ToListAsync(cancellationToken),

                Questionnaires = await questionnairesQuery
                    .OrderBy(e => e.QuestionnaireCode)
                    .Select(e => new QuestionnaireResponse
                    {
                        QuestionnaireId = e.QuestionnaireId,
                        QuestionnaireCode = e.QuestionnaireCode,
                        QuestionnaireType = e.QuestionnaireType,
                        QuestionnaireTypeName = e.QuestionnaireType == 1 ? "Cualitativa" : "Cuantitativa",
                        Status = e.Status
                    })
                    .ToListAsync(cancellationToken),

                MacroCriteria = await macroCriteriaQuery
                    .OrderBy(e => e.Name)
                    .Select(e => new MacroCriterionResponse
                    {
                        MacroCriterionId = e.MacroCriterionId,
                        Name = e.Name,
                        VariableType = e.VariableType,
                        Observation = e.Observation,
                        PercentageWeight = query.RequestedAmount.HasValue
                            ? e.MacroCriterionWeights
                                .Where(w =>
                                    w.State &&
                                    query.RequestedAmount.Value >= w.MinAmount &&
                                    query.RequestedAmount.Value <= w.MaxAmount)
                                .OrderByDescending(w => w.CreatedAt)
                                .ThenByDescending(w => w.WeightId)
                                .Select(w => (decimal?)w.PercentageWeight)
                                .FirstOrDefault()
                            : e.MacroCriterionWeights
                                .Where(w => w.State)
                                .OrderByDescending(w => w.CreatedAt)
                                .ThenByDescending(w => w.WeightId)
                                .Select(w => (decimal?)w.PercentageWeight)
                                .FirstOrDefault(),
                        EvaluationFunction = e.EvaluationFunction,
                        Status = e.Status,
                        CreatedAt = e.CreatedAt,
                        UpdatedAt = e.UpdatedAt
                    })
                    .ToListAsync(cancellationToken)
            };

            if (query.RequestedAmount.HasValue)
                response.QualitativeEvaluationOptions = await GetQualitativeEvaluationOptions(query.RequestedAmount.Value, cancellationToken);

            return response;
        }

        private async Task<List<EvaluationOptionConsultedSourceResponse>> GetQualitativeEvaluationOptions(int requestedAmount, CancellationToken cancellationToken)
        {
            var macroCriteria = await _context.MacroCriteria
                .AsNoTracking()
                .Where(m => m.Status)
                .Where(m => m.MacroCriterionWeights.Any(w =>
                    w.State &&
                    requestedAmount >= w.MinAmount &&
                    requestedAmount <= w.MaxAmount))
                .Include(m => m.MacroCriterionWeights)
                .Include(m => m.Questions)
                    .ThenInclude(q => q.ConsultedSource)
                .Include(m => m.Questions)
                    .ThenInclude(q => q.Answers)
                .ToListAsync(cancellationToken);

            var consultedSources = macroCriteria
                .SelectMany(m => m.Questions
                    .Where(q => q.Status)
                    .Select(q => new
                    {
                        q.ConsultedSourceId,
                        Fuente = q.ConsultedSource.Source
                    }))
                .Distinct()
                .OrderBy(s => s.ConsultedSourceId)
                .ToList();

            return consultedSources
                .Select(source => new EvaluationOptionConsultedSourceResponse
                {
                    ConsultedSourceId = source.ConsultedSourceId,
                    Fuente = source.Fuente,
                    MacroCriteria = macroCriteria
                        .Select(m => new EvaluationOptionMacroCriterionResponse
                        {
                            MacroCriterionId = m.MacroCriterionId,
                            Variable = m.Name,
                            PesoGlobal = m.MacroCriterionWeights
                                .Where(w =>
                                    w.State &&
                                    requestedAmount >= w.MinAmount &&
                                    requestedAmount <= w.MaxAmount)
                                .OrderByDescending(w => w.CreatedAt)
                                .ThenByDescending(w => w.WeightId)
                                .Select(w => (decimal?)w.PercentageWeight)
                                .FirstOrDefault(),
                            Niveles = m.Questions
                                .Where(q => q.Status && q.ConsultedSourceId == source.ConsultedSourceId)
                                .GroupBy(q => q.Level)
                                .Select(g => new EvaluationOptionLevelResponse
                                {
                                    Nivel = g.Key,
                                    Descripcion = string.Empty,
                                    Preguntas = g.Select(q => new EvaluationOptionQuestionResponse
                                    {
                                        MacroQuestionCriterionId = q.QuestionId,
                                        Pregunta = q.Question,
                                        ConsultedSourceId = q.ConsultedSourceId,
                                        Fuente = q.ConsultedSource.Source,
                                        Respuestas = q.Answers
                                            .OrderBy(a => a.NumericValue)
                                            .ThenBy(a => a.EquivalenceScaleId)
                                            .Select(a => new EvaluationOptionAnswerResponse
                                            {
                                                EquivalenceScaleId = a.EquivalenceScaleId,
                                                Opcion = a.Legend,
                                                Puntos = a.NumericValue
                                            })
                                            .ToList()
                                    }).ToList()
                                })
                                .OrderBy(n => n.Nivel)
                                .ToList()
                        })
                        .Where(m => m.Niveles.Any())
                        .ToList()
                })
                .Where(s => s.MacroCriteria.Any())
                .ToList();
        }
    }
}
