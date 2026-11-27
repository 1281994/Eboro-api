using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EProspectRiskEvaluationDetail : IEntityTypeConfiguration<ProspectRiskEvaluationDetail>
    {
        public void Configure(EntityTypeBuilder<ProspectRiskEvaluationDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_prospect_risk_evaluation_detail_id");

            entity.ToTable("prospect_risk_evaluation_detail");

            entity.HasIndex(e => new { e.EvaluationId, e.ParameterId })
                .IsUnique()
                .HasDatabaseName("uq_prospect_risk_evaluation_detail_evaluation_id_parameter_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EvaluationId).HasColumnName("evaluation_id");
            entity.Property(e => e.ParameterId).HasColumnName("parameter_id");
            entity.Property(e => e.OptionId).HasColumnName("option_id");
            entity.Property(e => e.Score).HasColumnName("score");

            entity.HasOne(d => d.Evaluation).WithMany(p => p.Details)
                .HasForeignKey(d => d.EvaluationId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_prospect_risk_evaluation_detail_detail_evaluation_id");

            entity.HasOne(d => d.Parameter).WithMany(p => p.ProspectRiskEvaluationDetails)
                .HasForeignKey(d => d.ParameterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_prospect_risk_evaluation_detail_detail_parameter_id");

            entity.HasOne(d => d.Option).WithMany(p => p.ProspectRiskEvaluationDetails)
                .HasForeignKey(d => d.OptionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_prospect_risk_evaluation_detail_detail_option_id");
        }
    }
}
