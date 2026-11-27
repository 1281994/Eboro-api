using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EArea : IEntityTypeConfiguration<Area>
    {
        public void Configure(EntityTypeBuilder<Area> entity)
        {
            entity.HasKey(e => e.AreaId).HasName("pk_area_id");

            entity.ToTable("areas");

            entity.Property(e => e.AreaId).HasColumnName("area_id");
            entity.Property(e => e.AreaCode).HasColumnName("area_code");
            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .HasColumnName("name");
            entity.Property(e => e.CreateAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("create_at");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.Status)
                .HasDefaultValue(true)
                .HasColumnName("status");

            entity.HasMany(d => d.Branches).WithOne(p => p.Area)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_branches_area_id");

            entity.HasMany(d => d.Customers).WithOne(p => p.Area)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customers_area_id");
        }
    }
}
