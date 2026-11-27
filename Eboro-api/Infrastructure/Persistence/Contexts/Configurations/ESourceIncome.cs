using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ESourceIncome : IEntityTypeConfiguration<SourceIncome>
    {
        public void Configure(EntityTypeBuilder<SourceIncome> entity)
        {
            entity.HasKey(e => e.SourceIncomeId).HasName("pk_source_income_id");

            entity.ToTable("source_incomes");

            entity.Property(e => e.SourceIncomeId).HasColumnName("source_income_id");
            entity.Property(e => e.SecondarySource)
                .HasMaxLength(128)
                .HasColumnName("secondary_source");
            entity.Property(e => e.MonthlyIncome)
                .HasPrecision(12, 2)
                .HasColumnName("monthly_income");
            entity.Property(e => e.OtherIncomes)
                .HasPrecision(12, 2)
                .HasColumnName("other_incomes");
            entity.Property(e => e.TotalIncome)
                .HasPrecision(12, 2)
                .HasColumnName("total_income");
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
            entity.Property(e => e.CustomerProfileId).HasColumnName("customer_profile_id");

            entity.HasOne(d => d.CustomerProfile).WithMany(p => p.SourceIncomes)
                .HasForeignKey(d => d.CustomerProfileId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_source_incomes_customer_profile_id");
        }
    }
}
