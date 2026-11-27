using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EHeritageDetail : IEntityTypeConfiguration<HeritageDetail>
    {
        public void Configure(EntityTypeBuilder<HeritageDetail> entity)
        {
            entity.HasKey(e => e.DetailId).HasName("pk_heritage_detail_id");

            entity.ToTable("heritage_details");

            entity.Property(e => e.DetailId).HasColumnName("detail_id");
            entity.Property(e => e.EvaluationId).HasColumnName("evaluation_id");
            entity.Property(e => e.AssetId).HasColumnName("asset_id");
            entity.Property(e => e.EstimatedValue)
                .HasPrecision(12, 2)
                .HasColumnName("estimated_value");
            entity.Property(e => e.AmountOwed)
                .HasPrecision(12, 2)
                .HasColumnName("amount_owed");
            entity.Property(e => e.NetAssetValue)
                .HasPrecision(12, 2)
                .HasColumnName("net_asset_value");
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

            entity.HasOne(d => d.Evaluation).WithMany(p => p.HeritageDetails)
                .HasForeignKey(d => d.EvaluationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_heritage_details_evaluation_id");

            entity.HasOne(d => d.ListAsset).WithMany(p => p.HeritageDetails)
                .HasForeignKey(d => d.AssetId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_heritage_details_asset_id");
        }
    }
}
