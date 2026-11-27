using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQualitativeEvaluation : IEntityTypeConfiguration<QualitativeEvaluation>
    {
        public void Configure(EntityTypeBuilder<QualitativeEvaluation> entity)
        {
            entity.HasKey(e => e.QualitativeEvaluationId).HasName("pk_qualitative_evaluation_id");

            entity.ToTable("qualitative_evaluations");

            entity.Property(e => e.QualitativeEvaluationId).HasColumnName("qualitative_evaluation_id");
            entity.Property(e => e.Assessment).HasColumnName("assessment");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.EvaluationDate).HasColumnName("evaluation_date");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.TotalRating).HasColumnName("total_rating");
            entity.Property(e => e.TotalWeight).HasColumnName("total_weight");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Customer).WithMany(p => p.QualitativeEvaluations)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_qualitative_evaluations_customer_id");
        }
    }
}
