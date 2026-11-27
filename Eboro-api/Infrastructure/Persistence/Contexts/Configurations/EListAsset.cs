using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EListAsset : IEntityTypeConfiguration<ListAsset>
    {
        public void Configure(EntityTypeBuilder<ListAsset> entity)
        {
            entity.HasKey(e => e.AssetId).HasName("pk_list_asset_id");

            entity.ToTable("list_assets");

            entity.Property(e => e.AssetId).HasColumnName("asset_id");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.ArticleTypeId).HasColumnName("article_type_id");
            entity.Property(e => e.Code)
                .HasMaxLength(32)
                .HasColumnName("code");
            entity.Property(e => e.Model)
                .HasMaxLength(64)
                .HasColumnName("model");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(64)
                .HasColumnName("serial_number");
            entity.Property(e => e.Color)
                .HasMaxLength(32)
                .HasColumnName("color");
            entity.Property(e => e.ItemConditions)
                .HasMaxLength(128)
                .HasColumnName("item_conditions");
            entity.Property(e => e.PurchasePrice)
                .HasPrecision(12, 2)
                .HasColumnName("purchase_price");
            entity.Property(e => e.Availability).HasColumnName("availability");
            entity.Property(e => e.Observation)
                .HasMaxLength(512)
                .HasColumnName("observation");
            entity.Property(e => e.ItemEvidenceUrl)
                .HasMaxLength(512)
                .HasColumnName("item_evidence_url");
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

            entity.HasOne(d => d.Brand).WithMany(p => p.ListAssets)
                .HasForeignKey(d => d.BrandId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_list_assets_brand_id");

            entity.HasOne(d => d.ArticleType).WithMany(p => p.ListAssets)
                .HasForeignKey(d => d.ArticleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_list_assets_article_type_id");
        }
    }
}
