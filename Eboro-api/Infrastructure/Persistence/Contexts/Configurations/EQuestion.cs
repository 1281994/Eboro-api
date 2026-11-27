using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQuestion : IEntityTypeConfiguration<Questions>
    {
        public void Configure(EntityTypeBuilder<Questions> entity)
        {
            entity.HasKey(e => e.QuestionId).HasName("pk_question_id");

            entity.ToTable("questions");

            entity.Property(e => e.QuestionId).HasColumnName("question_id");
            entity.Property(e => e.ConsultedSourceId).HasColumnName("consulted_source_id");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Question)
                .HasMaxLength(256)
                .HasColumnName("question");
            entity.Property(e => e.Level).HasColumnName("level");
            entity.Property(e => e.MacroCriterionId).HasColumnName("macro_criterion_id");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.MacroCriterion).WithMany(p => p.Questions)
                .HasForeignKey(d => d.MacroCriterionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_questions_macro_criterion_id");
        }
    }
}


