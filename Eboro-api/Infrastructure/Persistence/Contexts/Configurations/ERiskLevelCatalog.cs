using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ERiskLevelCatalog : IEntityTypeConfiguration<RiskLevelCatalog>
    {
        public void Configure(EntityTypeBuilder<RiskLevelCatalog> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_risk_level_catalog_id");

            entity.ToTable("risk_level_catalog", table =>
            {
                table.HasCheckConstraint(
                    "ck_risk_level_catalog_max_greater_than_min",
                    "minimum_score <= maximum_score");
            });

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("uk_risk_level_catalog_name");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(128)
                .HasColumnName("name");
            entity.Property(e => e.MinimumScore).HasColumnName("minimum_score");
            entity.Property(e => e.MaximumScore).HasColumnName("maximum_score");
            entity.Property(e => e.DueDiligenceType)
                .HasMaxLength(128)
                .HasColumnName("due_diligence_type");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
        }
    }
}
