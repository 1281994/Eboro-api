using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ERiskOptionCatalog : IEntityTypeConfiguration<RiskOptionCatalog>
    {
        public void Configure(EntityTypeBuilder<RiskOptionCatalog> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_risk_catalog_option_id");

            entity.ToTable("risk_option_catalog");

            entity.HasIndex(e => new { e.ParameterId, e.Name })
                .IsUnique()
                .HasDatabaseName("uk_risk_option_catalog_parameter_id_nombre");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ParameterId).HasColumnName("parameter_id");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(128)
                .HasColumnName("name");
            entity.Property(e => e.Value).HasColumnName("value");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Parameter).WithMany(p => p.Options)
                .HasForeignKey(d => d.ParameterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_risk_catalog_option_parameter_id");
        }
    }
}