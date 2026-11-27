using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQuestionnaire : IEntityTypeConfiguration<Questionnaire>
    {
        public void Configure(EntityTypeBuilder<Questionnaire> entity)
        {
            entity.HasKey(e => e.QuestionnaireId).HasName("pk_questionnaire_questionnaire_id");

            entity.ToTable("questionnaires");

            entity.Property(e => e.QuestionnaireId).HasColumnName("questionnaire_id");
            entity.Property(e => e.QuestionnaireCode).HasColumnName("questionnaire_code");
            entity.Property(e => e.QuestionnaireType).HasColumnName("questionnaire_type");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasColumnName("create_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.Status).HasColumnName("status");
        }
    }
}

