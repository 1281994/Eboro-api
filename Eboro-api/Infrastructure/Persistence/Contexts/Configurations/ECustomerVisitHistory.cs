using Eboro_api.Features.Customer.Models;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECustomerVisitHistory : IEntityTypeConfiguration<CustomerVisitHistory>
    {
        public void Configure(EntityTypeBuilder<CustomerVisitHistory> entity)
        {
            entity.HasKey(e => e.WaypointHistoryId).HasName("pk_wawpoint_history_id");

            entity.ToTable("customer_visit_history");

            // Let the database generate waypoint_history_id (sequence/default)
            entity.Property(e => e.WaypointHistoryId)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("nextval('customer_visit_history_waypoint_history_id_seq'::regclass)")
                .HasColumnName("waypoint_history_id");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.VisitStatus)
                .HasMaxLength(16)
                .HasColumnName("visit_status");
            entity.Property(e => e.WaypointId).HasColumnName("waypoint_id");

            entity.HasOne(d => d.Waypoint).WithMany(p => p.CustomerVisitHistories)
                .HasForeignKey(d => d.WaypointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_customer_visit_history_waypoint_id");
        }
    }
}