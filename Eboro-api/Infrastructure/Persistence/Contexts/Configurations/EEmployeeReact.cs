using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations;

public class EEmployeeReact : IEntityTypeConfiguration<EmployeeReact>
{
    public void Configure(EntityTypeBuilder<EmployeeReact> entity)
    {
        entity.HasKey(e => e.ReactId).HasName("pk_employee_react_id");

        entity.ToTable("employee_react");

        entity.Property(e => e.ReactId).HasColumnName("react_id");
        entity.Property(e => e.EmployeeIdCurrent).HasColumnName("employee_id_current");
        entity.Property(e => e.EmployeeIdNew).HasColumnName("employee_id_new");
        entity.Property(e => e.DateReact)
            .HasPrecision(6)
            .HasColumnName("date_react");
        entity.Property(e => e.Reason)
            .HasMaxLength(256)
            .HasColumnName("reason");
        entity.Property(e => e.State)
            .HasDefaultValue((short)1)
            .HasColumnName("state");

        entity.HasOne(d => d.EmployeeCurrent)
            .WithMany(p => p.EmployeeReactsCurrent)
            .HasForeignKey(d => d.EmployeeIdCurrent)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("fk_employee_react_employee_id_current");

        entity.HasOne(d => d.EmployeeNew)
            .WithMany(p => p.EmployeeReactsNew)
            .HasForeignKey(d => d.EmployeeIdNew)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("fk_employee_react_employee_id_new");
    }
}
