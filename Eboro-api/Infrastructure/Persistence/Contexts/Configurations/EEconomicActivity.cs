using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EEconomicActivity : IEntityTypeConfiguration<EconomicActivity>
    {
        public void Configure(EntityTypeBuilder<EconomicActivity> entity)
        {
            entity.HasKey(e => e.EconomicActivityId).HasName("pk_economic_activity_id");

            entity.ToTable("economic_activities");

            entity.Property(e => e.EconomicActivityId).HasColumnName("economic_activity_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.ActivityName)
                .HasMaxLength(128)
                .HasColumnName("activity_name");
            entity.Property(e => e.BusinessAddress)
                .HasMaxLength(256)
                .HasColumnName("business_address");
            entity.Property(e => e.BusinessType)
                .HasMaxLength(64)
                .HasColumnName("business_type");
            entity.Property(e => e.OperatingTime).HasColumnName("operating_time");
            entity.Property(e => e.EmployeesNumber).HasColumnName("employees_number");
            entity.Property(e => e.Latitude)
                .HasPrecision(10, 6)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasPrecision(10, 6)
                .HasColumnName("longitude");
            entity.Property(e => e.Observation)
                .HasMaxLength(512)
                .HasColumnName("observation");
            entity.Property(e => e.Status)
                .HasDefaultValue(true)
                .HasColumnName("status");
            entity.Property(e => e.CreateAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("create_at");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.CommerceCategoryId).HasColumnName("commerce_category_id");
            entity.Property(e => e.CustomerProfileId).HasColumnName("customer_profile_id");

            entity.HasOne(d => d.CommerceCategory).WithMany(p => p.Commerces)
                .HasForeignKey(d => d.CommerceCategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_economic_activities_commerce_category_id");

            entity.HasOne(d => d.CustomerProfile).WithMany(p => p.Commerces)
                .HasForeignKey(d => d.CustomerProfileId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_economic_activities_customer_profile_id");
        }
    }
}
