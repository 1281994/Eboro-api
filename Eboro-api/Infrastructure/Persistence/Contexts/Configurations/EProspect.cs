using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EProspect : IEntityTypeConfiguration<Prospect>
    {
        public void Configure(EntityTypeBuilder<Prospect> entity)
        {
            entity.HasKey(e => e.ProspectId).HasName("pk_prespect_id");

            entity.ToTable("prospects");

            entity.Property(e => e.ProspectId).HasColumnName("prospect_id");
            entity.Property(e => e.Active)
                .HasDefaultValue((short)1)
                .HasColumnName("active");
            entity.Property(e => e.RequestedAmount)
                .HasPrecision(6, 4)
                .HasColumnName("amount");
            entity.Property(e => e.Comments)
                .HasMaxLength(256)
                .HasColumnName("comments");
            entity.Property(e => e.DateVisit)
                .HasPrecision(6)
                .HasColumnName("dateVisit");
            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.IdentCardnumber)
                .HasMaxLength(16)
                .HasColumnName("ident_cardnumber");
            entity.Property(e => e.WeekIncome)
                .HasPrecision(6, 4)
                .HasColumnName("income");
            entity.Property(e => e.BussinesType)
                .HasMaxLength(64)
                .HasColumnName("bussines_type");
            entity.Property(e => e.Names)
                .HasMaxLength(48)
                .HasColumnName("names");
            entity.Property(e => e.DocumentType)
                .HasMaxLength(32)
                .HasColumnName("document_type");
            entity.Property(e => e.ExpeditionTime)
                .HasPrecision(6)
                .HasColumnName("expedition_time");
            entity.Property(e => e.ExpirationDate)
                .HasPrecision(6)
                .HasColumnName("expiration_date");
            entity.Property(e => e.Nationality)
                .HasMaxLength(64)
                .HasColumnName("nationality");
            entity.Property(e => e.PersonType)
                .HasMaxLength(32)
                .HasColumnName("person_type");
            entity.Property(e => e.Phone)
                .HasMaxLength(16)
                .HasColumnName("phone");
            entity.Property(e => e.ProspectStatus)
                .HasMaxLength(16)
                .HasColumnName("prospect_status");
            entity.Property(e => e.SignatureUrl)
                .HasMaxLength(512)
                .HasColumnName("signature_url");
            entity.Property(e => e.Surname)
                .HasMaxLength(48)
                .HasColumnName("surname");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.Zone)
                .HasMaxLength(48)
                .HasColumnName("zone");

            entity.HasOne(d => d.Employee).WithMany(p => p.Prospects)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_prospects_employee_id");
        }
    }
}
