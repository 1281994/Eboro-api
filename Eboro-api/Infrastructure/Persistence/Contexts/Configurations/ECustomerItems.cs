using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECustomerItems : IEntityTypeConfiguration<CustomerItems>
    {
        public void Configure(EntityTypeBuilder<CustomerItems> entity)
        {
            entity.HasKey(e => e.CustomerItemsId).HasName("pk_customer_items_id");

            entity.ToTable("customer_items");

            entity.Property(e => e.CustomerItemsId).HasColumnName("customer_items_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.HeritageAssetId).HasColumnName("heritage_asset_id");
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

            entity.HasOne(d => d.Customer).WithMany()
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customer_items_customer_id");

            entity.HasOne(d => d.HeritageAssets).WithMany(p => p.CustomerItems)
                .HasForeignKey(d => d.HeritageAssetId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customer_items_heritage_asset_id");
        }
    }
}
