using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EConsultedSource : IEntityTypeConfiguration<ConsultedSource>
    {
        public void Configure(EntityTypeBuilder<ConsultedSource> entity)
        {
            entity.HasKey(e => e.ConsultedSourceId).HasName("pk_consulted_source_id");

            entity.ToTable("consulted_sources");

            entity.Property(e => e.ConsultedSourceId).HasColumnName("consulted_source_id");
            entity.Property(e => e.Source)
                .HasMaxLength(32)
                .HasColumnName("source");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");

            entity.HasMany(d => d.Questions).WithOne(p => p.ConsultedSource)
                .HasForeignKey(p => p.ConsultedSourceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_questions_consulted_source_id");
        }
    }
}

