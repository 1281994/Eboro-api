using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EKinship : IEntityTypeConfiguration<Kinship>
    {
        public void Configure(EntityTypeBuilder<Kinship> entity)
        {
            entity.HasKey(e => e.KinshipId).HasName("pk_kinship_id");

            entity.ToTable("kinships");

            entity.Property(e => e.KinshipId).HasColumnName("kinship_id");
            entity.Property(e => e.KinshipType)
                .HasMaxLength(64)
                .HasColumnName("kinship_type");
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

            entity.HasMany(d => d.FinalBeneficiaries).WithOne(p => p.Kinship)
                .HasForeignKey(d => d.KinshipId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_final_beneficiaries_kinship_id");
        }
    }
}
