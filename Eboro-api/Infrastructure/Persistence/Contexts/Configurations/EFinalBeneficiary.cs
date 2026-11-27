using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EFinalBeneficiary : IEntityTypeConfiguration<FinalBeneficiary>
    {
        public void Configure(EntityTypeBuilder<FinalBeneficiary> entity)
        {
            entity.HasKey(e => e.FinalBeneficiaryId).HasName("pk_final_beneficiary_id");

            entity.ToTable("final_beneficiaries");

            entity.Property(e => e.FinalBeneficiaryId).HasColumnName("final_beneficiary_id");
            entity.Property(e => e.BeneficiaryName)
                .HasMaxLength(64)
                .HasColumnName("beneficiary_name");
            entity.Property(e => e.BeneficiaryLastName)
                .HasMaxLength(64)
                .HasColumnName("beneficiary_last_name");
            entity.Property(e => e.OwnAction).HasColumnName("own_action");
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
            entity.Property(e => e.CustomerProfileId).HasColumnName("customer_profile_id");
            entity.Property(e => e.KinshipId).HasColumnName("kinship_id");

            entity.HasOne(d => d.CustomerProfile).WithMany(p => p.FinalBeneficiaries)
                .HasForeignKey(d => d.CustomerProfileId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_final_beneficiaries_customer_profile_id");

            entity.HasOne(d => d.Kinship).WithMany(p => p.FinalBeneficiaries)
                .HasForeignKey(d => d.KinshipId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_final_beneficiaries_kinship_id");
        }
    }
}
