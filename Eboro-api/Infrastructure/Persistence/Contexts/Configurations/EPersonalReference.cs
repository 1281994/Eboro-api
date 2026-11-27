using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EPersonalReference : IEntityTypeConfiguration<PersonalReference>
    {
        public void Configure(EntityTypeBuilder<PersonalReference> entity)
        {
            entity.HasKey(e => e.ReferenceId).HasName("pk_personal_reference_id");

            entity.ToTable("personal_references");

            entity.Property(e => e.ReferenceId).HasColumnName("reference_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.KinshipId).HasColumnName("kinship_id");
            entity.Property(e => e.IdentityCard)
                .HasMaxLength(16)
                .HasColumnName("identity_card");
            entity.Property(e => e.Fullname)
                .HasMaxLength(128)
                .HasColumnName("fullname");
            entity.Property(e => e.TimeFriendship)
                .HasMaxLength(32)
                .HasColumnName("time_friendship");
            entity.Property(e => e.Phone)
                .HasColumnType("character varying[]")
                .HasColumnName("phone");
            entity.Property(e => e.Address)
                .HasMaxLength(256)
                .HasColumnName("address");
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

            entity.HasOne(d => d.Customer).WithMany(p => p.PersonalReferences)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_personal_references_customer_id");

            entity.HasOne(d => d.Kinship).WithMany()
                .HasForeignKey(d => d.KinshipId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_personal_references_kinship_id");
        }
    }
}
