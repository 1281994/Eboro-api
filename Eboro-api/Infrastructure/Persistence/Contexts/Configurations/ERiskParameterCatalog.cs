using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ERiskParameterCatalog : IEntityTypeConfiguration<RiskParameterCatalog>
    {
        public void Configure(EntityTypeBuilder<RiskParameterCatalog> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_risk_catalog_parameter_id");

            entity.ToTable("risk_parameter_catalog");

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("uk_risk_parameter_catalog_name");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(128)
                .HasColumnName("name");
            entity.Property(e => e.Description)
                .HasMaxLength(512)
                .HasColumnName("description");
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
        }
    }
}