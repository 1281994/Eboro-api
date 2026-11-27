using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EHeritageEvaluation : IEntityTypeConfiguration<HeritageEvaluation>
    {
        public void Configure(EntityTypeBuilder<HeritageEvaluation> entity)
        {
            entity.HasKey(e => e.HeritageEvaluationId).HasName("pk_heritage_evaluation_id");

            entity.ToTable("heritage_evaluations");

            entity.Property(e => e.HeritageEvaluationId).HasColumnName("heritage_evaluation_id");
            entity.Property(e => e.EvaluationNumber).HasColumnName("evaluation_number");
            entity.Property(e => e.EvaluationDate)
                .HasPrecision(6)
                .HasColumnName("evaluation_date");
            entity.Property(e => e.Observation)
                .HasMaxLength(512)
                .HasColumnName("observation");
            entity.Property(e => e.TotalAssets)
                .HasPrecision(12, 2)
                .HasColumnName("total_assets");
            entity.Property(e => e.TotalLiabilities)
                .HasPrecision(12, 2)
                .HasColumnName("total_liabilities");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.Status)
                .HasDefaultValue(true)
                .HasColumnName("status");

            entity.HasMany(d => d.HeritageDetails).WithOne(p => p.Evaluation)
                .HasForeignKey(d => d.EvaluationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_heritage_details_evaluation_id");
        }
    }
}
