using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EQuantitativeEvaluation : IEntityTypeConfiguration<QuantitativeEvaluation>
    {
        public void Configure(EntityTypeBuilder<QuantitativeEvaluation> entity)
        {
            entity.HasKey(e => e.QuantitativeEvaluationId).HasName("pk_quantitative_evaluation_id");

            entity.ToTable("quantitative_evaluations");

            entity.Property(e => e.QuantitativeEvaluationId).HasColumnName("quantitative_evaluation_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.EvaluationDate).HasColumnName("evaluation_date");
            entity.Property(e => e.TotalPositive)
                .HasPrecision(10, 2)
                .HasColumnName("total_positive");
            entity.Property(e => e.TotalNegative)
                .HasPrecision(10, 2)
                .HasColumnName("total_negative");
            entity.Property(e => e.NetCashFlow)
                .HasPrecision(10, 2)
                .HasColumnName("net_cash_flow");
            entity.Property(e => e.PaymentCapacity)
                .HasPrecision(10, 2)
                .HasColumnName("payment_capacity");
            entity.Property(e => e.AnalystAssessment).HasColumnName("analyst_assessment");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.IsActive).HasColumnName("is_active");

            entity.HasOne(d => d.Customer).WithMany(p => p.QuantitativeEvaluations)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_quantitative_evaluations_customer_id");
        }
    }
}

