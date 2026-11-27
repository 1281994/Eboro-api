using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EBranch : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> entity)
        {
            entity.HasKey(e => e.BranchId).HasName("pk_branch_id");

            entity.ToTable("branches");

            entity.Property(e => e.BranchId).HasColumnName("branch_id");
            entity.Property(e => e.AreaId).HasColumnName("area_id");
            entity.Property(e => e.Code)
                .HasMaxLength(16)
                .HasColumnName("code");
            entity.Property(e => e.BranchName)
                .HasMaxLength(64)
                .HasColumnName("branch_name");
            entity.Property(e => e.Description)
                .HasMaxLength(256)
                .HasColumnName("description");
            entity.Property(e => e.Address)
                .HasMaxLength(256)
                .HasColumnName("address");
            entity.Property(e => e.OpeningDate)
                .HasPrecision(6)
                .HasColumnName("opening_date");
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

            entity.HasOne(d => d.Area).WithMany(p => p.Branches)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_branches_area_id");

            entity.HasMany(d => d.Customers).WithOne(p => p.Branch)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customers_branch_id");
        }
    }
}
