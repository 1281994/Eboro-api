using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EProspectRiskEvaluation : IEntityTypeConfiguration<ProspectRiskEvaluation>
    {
        public void Configure(EntityTypeBuilder<ProspectRiskEvaluation> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_prospect_risk_evaluation_id");

            entity.ToTable("prospect_risk_evaluation");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ProspectId).HasColumnName("prospect_id");
            entity.Property(e => e.EvaluationDate)
                .HasPrecision(6)
                .HasColumnName("evaluation_date");
            entity.Property(e => e.TotalScore).HasColumnName("total_score");
            entity.Property(e => e.RiskLevelId).HasColumnName("risk_level_id");
            entity.Property(e => e.Observations)
                .HasMaxLength(1024)
                .HasColumnName("observations");
            entity.Property(e => e.RegisteredByEmployeeId).HasColumnName("registered_by_employee_id");
            entity.Property(e => e.RegisteredAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("registered_at");

            entity.HasOne(d => d.Prospect).WithMany(p => p.ProspectRiskEvaluations)
                .HasForeignKey(d => d.ProspectId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_prospect_risk_evaluation_prospect");

            entity.HasOne(d => d.RiskLevel).WithMany(p => p.ProspectRiskEvaluations)
                .HasForeignKey(d => d.RiskLevelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_prospect_risk_evaluation_risk_level");

            entity.HasOne(d => d.RegisteredByEmployee).WithMany(p => p.ProspectRiskEvaluations)
                .HasForeignKey(d => d.RegisteredByEmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_prospect_risk_evaluation_registered_by_employee");
        }
    }
}
