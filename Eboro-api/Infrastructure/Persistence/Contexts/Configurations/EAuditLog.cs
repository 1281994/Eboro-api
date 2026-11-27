using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EAuditLog : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> entity)
        {
            entity.HasKey(e => e.AuditId).HasName("pk_audit_id");

            entity.ToTable("audit_logs");

            entity.Property(e => e.AuditId).HasColumnName("audit_id");
            entity.Property(e => e.Action)
                .HasMaxLength(128)
                .HasColumnName("action");
            entity.Property(e => e.CreateAt)
                .HasPrecision(6)
                .HasColumnName("create_at");
            entity.Property(e => e.EntityId)
                .ValueGeneratedOnAdd()
                .HasColumnName("entity_id");
            entity.Property(e => e.NewData)
                .HasColumnType("json")
                .HasColumnName("new_data");
            entity.Property(e => e.PreviousData)
                .HasColumnType("json")
                .HasColumnName("previous_data");
            entity.Property(e => e.TbEntity)
                .HasMaxLength(24)
                .HasColumnName("tb_entity");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_audit_logs_user_id");
        }
    }
}