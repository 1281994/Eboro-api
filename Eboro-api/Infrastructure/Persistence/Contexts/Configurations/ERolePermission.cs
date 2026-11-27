using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ERolePermission : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> entity)
        {
            entity.HasKey(e => e.IdRolPermissions).HasName("pk_id_rol_permissions");

            entity.ToTable("role_permissions");

            entity.Property(e => e.IdRolPermissions).HasColumnName("id_rol_permissions");
            entity.Property(e => e.IdPermission).HasColumnName("id_permission");
            entity.Property(e => e.IdUserRol).HasColumnName("id_user_rol");
            entity.Property(e => e.State)
                .HasColumnName("state")
                .ValueGeneratedNever();

            entity.HasOne(d => d.IdPermissionNavigation).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.IdPermission)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_role_permissions_id_permission");

            entity.HasOne(d => d.IdUserRolNavigation).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.IdUserRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_role_permissions_id_user_rol");
        }
    }
}