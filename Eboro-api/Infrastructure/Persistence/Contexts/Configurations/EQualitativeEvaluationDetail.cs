using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQualitativeEvaluationDetail : IEntityTypeConfiguration<QualitativeEvaluationDetail>
    {
        public void Configure(EntityTypeBuilder<QualitativeEvaluationDetail> entity)
        {
            entity.HasKey(e => e.QualitativeEvaluationDetailId).HasName("pk_qualitative_evaluation_detail_id");

            entity.ToTable("qualitative_evaluation_details");

            entity.Property(e => e.QualitativeEvaluationDetailId).HasColumnName("qualitative_evaluation_detail_id");
            entity.Property(e => e.QualitativeEvaluationId).HasColumnName("qualitative_evaluation_id");
            entity.Property(e => e.QualitativeAnalysisId).HasColumnName("qualitative_analysis_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.QualitativeEvaluation).WithMany(p => p.QualitativeEvaluationDetails)
                .HasForeignKey(d => d.QualitativeEvaluationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qualitative_evaluation_details_qualitative_evaluation_id");

            entity.HasOne(d => d.QualitativeAnalysis).WithMany(p => p.QualitativeEvaluationDetails)
                .HasForeignKey(d => d.QualitativeAnalysisId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qualitative_evaluation_details_qualitative_analysis_id");
        }
    }
}

