using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECustomerProfile : IEntityTypeConfiguration<CustomerProfile>
    {
        public void Configure(EntityTypeBuilder<CustomerProfile> entity)
        {
            entity.HasKey(e => e.CustomerProfileId).HasName("pk_customer_profile_id");

            entity.ToTable("customer_profiles");

            entity.Property(e => e.CustomerProfileId).HasColumnName("customer_profile_id");
            entity.Property(e => e.ProfileCode)
                .HasMaxLength(32)
                .HasColumnName("profile_code");
            entity.Property(e => e.DateCreated)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("date_created");
            entity.Property(e => e.ApprovalDate)
                .HasPrecision(6)
                .HasColumnName("approval_date");
            entity.Property(e => e.CustomerSignature)
                .HasMaxLength(512)
                .HasColumnName("customer_signature");
            entity.Property(e => e.Approval)
                .HasMaxLength(32)
                .HasColumnName("approval");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.Status)
                .HasDefaultValue(true)
                .HasColumnName("status");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.IncomeFrequencyId).HasColumnName("income_frequency_id");

            entity.Ignore(e => e.QuantitativeEvaluations);
            entity.Ignore(e => e.ProspectRiskEvaluations);

            entity.HasOne(d => d.Customer).WithMany()
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customer_profiles_customer_id");

            entity.HasOne(d => d.Employee).WithMany()
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customer_profiles_employee_id");

            entity.HasOne(d => d.IncomeFrequency).WithMany(p => p.CustomerProfiles)
                .HasForeignKey(d => d.IncomeFrequencyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customer_profiles_income_frequency_id");
        }
    }
}
