using Eboro_api.Features.Customer.Models;
using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class ECustomerFile : IEntityTypeConfiguration<CustomerFile>
    {
        public void Configure(EntityTypeBuilder<CustomerFile> entity)
        {
            entity.HasKey(e => e.FilesId).HasName("pk_files_id");

            entity.ToTable("customer_files");

            entity.Property(e => e.FilesId).HasColumnName("files_id");
            entity.Property(e => e.CreateAt)
                .HasPrecision(6)
                .HasColumnName("create_at");
            entity.Property(e => e.ProspectId).HasColumnName("prospect_id");
            entity.Property(e => e.UpdateAt)
                .HasPrecision(6)
                .HasColumnName("update_at");
            entity.Property(e => e.UrlBackCardnumber)
                .HasMaxLength(256)
                .HasColumnName("url_back_cardnumber");
            entity.Property(e => e.UrlDocEvidencia)
                .HasMaxLength(256)
                .HasColumnName("url_doc_evidencia");
            entity.Property(e => e.UrlFrontCardnumber)
                .HasMaxLength(256)
                .HasColumnName("url_front_cardnumber");

            entity.HasOne(d => d.Prospect).WithMany(p => p.CustomerFiles)
                .HasForeignKey(d => d.ProspectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_customer_files_prospect_id");
        }
    }
}