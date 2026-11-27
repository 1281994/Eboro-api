using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ERouteAssignment : IEntityTypeConfiguration<RouteAssignment>
    {
        public void Configure(EntityTypeBuilder<RouteAssignment> entity)
        {
            entity.HasKey(e => e.RouteId).HasName("pk_route_id");

            entity.ToTable("route_assignment");

            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.Active)
                .HasDefaultValue((short)1)
                .HasColumnName("active");
            entity.Property(e => e.CreateAt)
                .HasPrecision(6)
                .HasColumnName("create_at");
            entity.Property(e => e.Description)
                .HasMaxLength(128)
                .HasColumnName("description");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Name)
                .HasMaxLength(64)
                .HasColumnName("name");
            entity.Property(e => e.Priority)
                .HasMaxLength(24)
                .HasColumnName("priority");
            entity.Property(e => e.ProgrammedAt).HasColumnName("programmed_at");
            entity.Property(e => e.RouteCode)
                .ValueGeneratedOnAdd()
                .HasColumnName("route_code");
            entity.Property(e => e.RouteStatus)
                .HasMaxLength(16)
                .HasColumnName("route_status");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");

            entity.HasOne(d => d.Employee).WithMany(p => p.RouteAssignments)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_route_assignment_employee_id");
        }
    }
}