using Eboro_api.Features.CreditEvaluation.Services;
using Eboro_api.Infrastructure.Persistence.Contexts;
using Eboro_api.Shared.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Features.CreditEvaluation.Services.Queries.GetQuestionnaires
{
    public class GetQuestionnairesQueryHandler : IQueryHandler<GetQuestionnairesQuery, List<QuestionnaireResponse>>
    {
        private readonly BoroContext _context;

        public GetQuestionnairesQueryHandler(BoroContext context)
        {
            _context = context;
        }

        public async Task<List<QuestionnaireResponse>> Handle(GetQuestionnairesQuery query, CancellationToken cancellationToken = default)
        {
            var q = _context.Questionnaires.AsNoTracking().AsQueryable();

            if (query.OnlyActive)
            {
                q = q.Where(x => x.Status);
            }

            return await q.Select(x => new QuestionnaireResponse
            {
                QuestionnaireId       = x.QuestionnaireId,
                QuestionnaireCode     = x.QuestionnaireCode,
                QuestionnaireType     = x.QuestionnaireType,
                QuestionnaireTypeName = x.QuestionnaireType == 1 ? "Básico" :
                                        x.QuestionnaireType == 2 ? "Intermedio" :
                                        x.QuestionnaireType == 3 ? "Avanzado" : "Desconocido",
                Status                = x.Status
            }).ToListAsync(cancellationToken);
        }
    }
}
