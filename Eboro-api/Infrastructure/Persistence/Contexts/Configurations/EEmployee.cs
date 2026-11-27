using Eboro_api.Features.Customer.Models;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EEmployee : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> entity)
        {
            entity.HasKey(e => e.EmployeeId).HasName("pk_employee_id");

            entity.ToTable("employees");

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Active)
                .HasDefaultValue((short)1)
                .HasColumnName("active");
            entity.Property(e => e.AssignedPhone)
                .HasMaxLength(16)
                .HasColumnName("assigned_phone");
            entity.Property(e => e.CodeEmployee)
                .HasMaxLength(16)
                .HasColumnName("code_employee");
            entity.Property(e => e.CreateAt)
                .HasPrecision(6)
                .HasColumnName("create_at");
            entity.Property(e => e.Names)
                .HasMaxLength(48)
                .HasColumnName("names");
            entity.Property(e => e.Surname)
                .HasMaxLength(48)
                .HasColumnName("surname");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.Latitude)
                .HasPrecision(10, 6)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasPrecision(10, 6)
                .HasColumnName("longitude");
            entity.Property(e => e.Address)
                .HasMaxLength(128)
                .HasColumnName("address");
        }
    }
}