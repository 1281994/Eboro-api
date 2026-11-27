using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECommerceCategory : IEntityTypeConfiguration<CommerceCategory>
    {
        public void Configure(EntityTypeBuilder<CommerceCategory> entity)
        {
            entity.HasKey(e => e.CommerceCategoryId).HasName("pk_commerce_category_id");

            entity.ToTable("commerce_categories");

            entity.Property(e => e.CommerceCategoryId).HasColumnName("commerce_category_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(64)
                .HasColumnName("category_name");
            entity.Property(e => e.Note)
                .HasMaxLength(256)
                .HasColumnName("note");
            entity.Property(e => e.Status)
                .HasDefaultValue(true)
                .HasColumnName("status");
            entity.Property(e => e.CreateAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("create_at");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");

            entity.HasMany(d => d.Commerces).WithOne(p => p.CommerceCategory)
                .HasForeignKey(d => d.CommerceCategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_economic_activities_commerce_category_id");
        }
    }
}
