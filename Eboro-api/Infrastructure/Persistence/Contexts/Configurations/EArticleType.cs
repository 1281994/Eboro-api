using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EArticleType : IEntityTypeConfiguration<ArticleType>
    {
        public void Configure(EntityTypeBuilder<ArticleType> entity)
        {
            entity.HasKey(e => e.ArticleTypeId).HasName("pk_article_type_id");

            entity.ToTable("article_types");

            entity.Property(e => e.ArticleTypeId).HasColumnName("article_type_id");
            entity.Property(e => e.ItemName)
                .HasMaxLength(64)
                .HasColumnName("item_name");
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

            entity.HasMany(d => d.ListAssets).WithOne(p => p.ArticleType)
                .HasForeignKey(d => d.ArticleTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_list_assets_article_type_id");
        }
    }
}
