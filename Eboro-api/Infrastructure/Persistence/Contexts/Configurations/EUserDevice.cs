using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EUserDevice : IEntityTypeConfiguration<UserDevice>
    {
        public void Configure(EntityTypeBuilder<UserDevice> entity)
        {
            entity.HasKey(e => e.IdDevice).HasName("pk_id_device");

            entity.ToTable("user_devices");

            entity.Property(e => e.IdDevice).HasColumnName("id_device");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("last_updated");
            entity.Property(e => e.MobileToken).HasColumnName("mobile_token");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserDevices)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_devices_user_id");
        }
    }
}