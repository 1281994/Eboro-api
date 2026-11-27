using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQualitativeAnalysis : IEntityTypeConfiguration<QualitativeAnalysis>
    {
        public void Configure(EntityTypeBuilder<QualitativeAnalysis> entity)
        {
            entity.HasKey(e => e.QualitativeAnalysisId).HasName("pk_qualitative_analysis_id");

            entity.ToTable("qualitative_analyses");

            entity.Property(e => e.QualitativeAnalysisId).HasColumnName("qualitative_analysis_id");
            entity.Property(e => e.MacroCriterionId).HasColumnName("macro_criterion_id");
            entity.Property(e => e.QuestionnaireId).HasColumnName("questionnaire_id");
            entity.Property(e => e.AnalysisCode)
                .HasMaxLength(16)
                .HasColumnName("analysis_code");
            entity.Property(e => e.AnalysisDate).HasColumnName("analysis_date");
            entity.Property(e => e.PercentageWeight).HasColumnName("percentage_weight");
            entity.Property(e => e.AverageScore).HasColumnName("average_score");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.MacroCriterion).WithMany(p => p.QualitativeAnalyses)
                .HasForeignKey(d => d.MacroCriterionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qualitative_analyses_macro_criterion_id");

            entity.HasOne(d => d.Questionnaire).WithMany(p => p.QualitativeAnalyses)
                .HasForeignKey(d => d.QuestionnaireId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_qualitative_analyses_questionnaire_id");
        }
    }
}


