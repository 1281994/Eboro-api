using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EIncomeFrequency : IEntityTypeConfiguration<IncomeFrequency>
    {
        public void Configure(EntityTypeBuilder<IncomeFrequency> entity)
        {
            entity.HasKey(e => e.IncomeFrequencyId).HasName("pk_income_frequency_id");

            entity.ToTable("income_frequencies");

            entity.Property(e => e.IncomeFrequencyId).HasColumnName("income_frequency_id");
            entity.Property(e => e.Frequency)
                .HasMaxLength(64)
                .HasColumnName("frequency");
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

            entity.HasMany(d => d.CustomerProfiles).WithOne(p => p.IncomeFrequency)
                .HasForeignKey(d => d.IncomeFrequencyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customer_profiles_income_frequency_id");
        }
    }
}
