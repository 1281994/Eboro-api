using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EUserRole : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> entity)
        {
            entity.HasKey(e => e.IdUserRol).HasName("pk_id_user_rol");

            entity.ToTable("user_roles");

            entity.Property(e => e.IdUserRol).HasColumnName("id_user_rol");
            entity.Property(e => e.RolId).HasColumnName("rol_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Rol).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_roles_rol_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_roles_user_id");
        }
    }
}