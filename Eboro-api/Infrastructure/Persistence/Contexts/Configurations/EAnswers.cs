using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EAnswers : IEntityTypeConfiguration<Answers>
    {
        public void Configure(EntityTypeBuilder<Answers> entity)
        {
            entity.HasKey(e => e.EquivalenceScaleId).HasName("pk_answer_id");

            entity.ToTable("answers");

            entity.Property(e => e.EquivalenceScaleId).HasColumnName("answer_id");
            entity.Property(e => e.Legend)
                .HasMaxLength(16)
                .HasColumnName("legend");
            entity.Property(e => e.NumericValue).HasColumnName("numeric_value");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.Property(e => e.MacroCriterionQuestionId).HasColumnName("question_id");

            entity.HasOne(d => d.Question).WithMany(p => p.Answers)
                .HasForeignKey(d => d.MacroCriterionQuestionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_answers_question_id");
        }
    }
}
