using Eboro_api.Features.Customer.Models;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECustomerRoutePoint : IEntityTypeConfiguration<CustomerRoutePoint>
    {
        public void Configure(EntityTypeBuilder<CustomerRoutePoint> entity)
        {
            entity.HasKey(e => e.WaypointId).HasName("pk_waypoint_id");

            entity.ToTable("customer_route_point");

            entity.Property(e => e.WaypointId).HasColumnName("waypoint_id");
            entity.Property(e => e.EstimatedDistanceKm)
                .HasPrecision(6, 2)
                .HasColumnName("estimated_distance_km");
            entity.Property(e => e.EstimatedDurationMinutes).HasColumnName("estimated_duration_minutes");
            entity.Property(e => e.Latitude)
                .HasPrecision(9, 6)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasPrecision(9, 6)
                .HasColumnName("longitude");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.RouteId).HasColumnName("route_id");
            entity.Property(e => e.VisitedAt)
                .HasPrecision(6)
                .HasColumnName("visited_at");

            entity.HasOne(d => d.Route).WithMany(p => p.CustomerRoutePoints)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_customer_route_point_route_id");
        }
    }
}