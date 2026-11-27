using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQualitativeAnalysisDetail : IEntityTypeConfiguration<QualitativeAnalysisDetail>
    {
        public void Configure(EntityTypeBuilder<QualitativeAnalysisDetail> entity)
        {
            entity.HasKey(e => e.QualitativeAnalysisDetailId).HasName("pk_qualitative_analysis_detail_id");

            entity.ToTable("qualitative_analysis_details");

            entity.Property(e => e.QualitativeAnalysisDetailId).HasColumnName("qualitative_analysis_detail_id");
            entity.Property(e => e.QualitativeAnalysisId).HasColumnName("qualitative_analysis_id");
            entity.Property(e => e.MacroCriterionQuestionId).HasColumnName("macro_criterion_question_id");
            entity.Property(e => e.EquivalenceScaleId).HasColumnName("equivalence_scale_id");

            entity.HasOne(d => d.QualitativeAnalysis).WithMany(p => p.QualitativeAnalysisDetails)
                .HasForeignKey(d => d.QualitativeAnalysisId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qualitative_analysis_details_qualitative_analysis_id");

            entity.HasOne(d => d.Question).WithMany()
                .HasForeignKey(d => d.MacroCriterionQuestionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qualitative_analysis_details_macro_criterion_question_id");

            entity.HasOne(d => d.Answers).WithMany()
                .HasForeignKey(d => d.EquivalenceScaleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qualitative_analysis_details_equivalence_scale_id");
        }
    }
}
