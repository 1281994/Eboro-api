using Eboro_api.Features.Customer.Models;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECustomer : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> entity)
        {
            entity.HasKey(e => e.CustomerId).HasName("pk_customer_id");

            entity.ToTable("customers");

            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.Active)
                .HasDefaultValue((short)1)
                .HasColumnName("active");
            entity.Property(e => e.Address)
                .HasMaxLength(254)
                .HasDefaultValueSql("'Desconocido'::character varying")
                .HasColumnName("address");
            entity.Property(e => e.Age)
                .HasColumnName("age");
            entity.Property(e => e.AreaId)
                .HasColumnName("area_id");
            entity.Property(e => e.BirthDate)
                .HasColumnName("birth_date");
            entity.Property(e => e.BranchId)
                .HasColumnName("branch_id");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CustomerClassificationId)
                .HasColumnName("customer_classification_id");
            entity.Property(e => e.DocumentType)
                .HasColumnName("document_type");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.ExpirationDate)
                .HasColumnName("expiration_date");
            entity.Property(e => e.IdentCardnumber)
                .HasMaxLength(16)
                .HasColumnName("ident_cardnumber");
            entity.Property(e => e.IssueDate)
                .HasColumnName("issue_date");
            entity.Property(e => e.Latitude)
                .HasPrecision(9, 6)
                .HasColumnName("latitude");
            entity.Property(e => e.Longitude)
                .HasPrecision(9, 6)
                .HasColumnName("longitude");
            entity.Property(e => e.MaritalStatusId)
                .HasColumnName("marital_status_id");
            entity.Property(e => e.Names)
                .HasMaxLength(48)
                .HasColumnName("names");
            entity.Property(e => e.Nationality)
                .HasColumnName("nationality");
            entity.Property(e => e.PhoneNumbers)
                .HasColumnType("character varying[]")
                .HasColumnName("phone_numbers");
            entity.Property(e => e.PersonType)
                .HasColumnName("person_type");
            entity.Property(e => e.Profession)
                .HasColumnName("profession");
            entity.Property(e => e.Surnames)
                .HasMaxLength(48)
                .HasColumnName("surnames");
            entity.Property(e => e.Email)
                .HasMaxLength(128)
                .HasColumnName("email");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.Neighborhood)
                .HasMaxLength(128)
                .HasColumnName("neighborhood");

            entity.HasOne(d => d.Employee).WithMany(p => p.Customers)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_customers_employee_id");

            entity.HasOne(d => d.Area).WithMany(p => p.Customers)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customers_area_id");

            entity.HasOne(d => d.Branch).WithMany(p => p.Customers)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customers_branch_id");

            entity.HasOne(d => d.CustomerClassification).WithMany(p => p.Customers)
                .HasForeignKey(d => d.CustomerClassificationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customers_customer_classification_id");

            entity.HasOne(d => d.MaritalStatus).WithMany(p => p.Customers)
                .HasForeignKey(d => d.MaritalStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customers_marital_status_id");
            entity.HasMany(d => d.QuantitativeEvaluations).WithOne(p => p.Customer)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_customers_quantitative_evaluations_customer_id");
            entity.HasMany(d => d.QualitativeEvaluations).WithOne(p => p.Customer)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_customers_qualitative_evaluations_customer_id");
        }
    }
}
