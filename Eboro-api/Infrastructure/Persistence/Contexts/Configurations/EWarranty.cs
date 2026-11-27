using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EWarranty : IEntityTypeConfiguration<Warranty>
    {
        public void Configure(EntityTypeBuilder<Warranty> entity)
        {
            entity.HasKey(e => e.WarrantiesId).HasName("pk_warranty_id");

            entity.ToTable("warranties");

            entity.Property(e => e.WarrantiesId).HasColumnName("warranties_id");
            entity.Property(e => e.AssetId).HasColumnName("asset_id");
            entity.Property(e => e.GuaranteeType)
                .HasMaxLength(64)
                .HasColumnName("guarantee_type");
            entity.Property(e => e.Note)
                .HasMaxLength(256)
                .HasColumnName("note");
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

            entity.HasOne(d => d.Asset).WithMany(p => p.Warranties)
                .HasForeignKey(d => d.AssetId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_warranties_asset_id");
        }
    }
}
