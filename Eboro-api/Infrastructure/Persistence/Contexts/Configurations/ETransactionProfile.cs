using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ETransactionProfile : IEntityTypeConfiguration<TransactionProfile>
    {
        public void Configure(EntityTypeBuilder<TransactionProfile> entity)
        {
            entity.HasKey(e => e.TransactionProfileId).HasName("pk_transaction_profile_id");

            entity.ToTable("transaction_profiles");

            entity.Property(e => e.TransactionProfileId).HasColumnName("transaction_profile_id");
            entity.Property(e => e.AverageSales)
                .HasPrecision(12, 2)
                .HasColumnName("average_sales");
            entity.Property(e => e.OperationType).HasColumnName("operation_type");
            entity.Property(e => e.CustomerProfileId).HasColumnName("customer_profile_id");

            entity.HasOne(d => d.CustomerProfile).WithMany(p => p.TransactionProfiles)
                .HasForeignKey(d => d.CustomerProfileId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_transaction_profiles_customer_profile_id");
        }
    }
}
