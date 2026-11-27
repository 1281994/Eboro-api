using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQuantitativeEvaluationDetail : IEntityTypeConfiguration<QuantitativeEvaluationDetail>
    {
        public void Configure(EntityTypeBuilder<QuantitativeEvaluationDetail> entity)
        {
            entity.HasKey(e => e.QuantitativeEvaluationDetailId).HasName("pk_quantitative_evaluation_detail_id");

            entity.ToTable("quantitative_evaluation_details");

            entity.Property(e => e.QuantitativeEvaluationDetailId).HasColumnName("quantitative_evaluation_detail_id");
            entity.Property(e => e.QuantitativeEvaluationId).HasColumnName("quantitative_evaluation_id");
            entity.Property(e => e.MacroCriterionId).HasColumnName("macro_criterion_id");
            entity.Property(e => e.ReceivedValue)
                .HasPrecision(10, 2)
                .HasColumnName("received_value");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.IsActive)
                .HasColumnName("is_active");

            entity.HasOne(d => d.QuantitativeEvaluation).WithMany(p => p.QuantitativeEvaluationDetails)
                .HasForeignKey(d => d.QuantitativeEvaluationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_quantitative_evaluation_details_quantitative_evaluation_id");

            entity.HasOne(d => d.MacroCriterion).WithMany(p => p.QuantitativeEvaluationDetails)
                .HasForeignKey(d => d.MacroCriterionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_quantitative_evaluation_details_macro_criterion_id");
        }
    }
}

