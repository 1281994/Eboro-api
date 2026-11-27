using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECustomerClassification : IEntityTypeConfiguration<CustomerClassification>
    {
        public void Configure(EntityTypeBuilder<CustomerClassification> entity)
        {
            entity.HasKey(e => e.CustomerClassificationId).HasName("pk_customer_classification_id");

            entity.ToTable("customer_classifications");

            entity.Property(e => e.CustomerClassificationId).HasColumnName("customer_classification_id");
            entity.Property(e => e.CustomerType)
                .HasMaxLength(64)
                .HasColumnName("customer_type");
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

            entity.HasMany(d => d.Customers).WithOne(p => p.CustomerClassification)
                .HasForeignKey(d => d.CustomerClassificationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_customers_customer_classification_id");
        }
    }
}
