using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EMacroCriterion : IEntityTypeConfiguration<MacroCriterion>
    {
        public void Configure(EntityTypeBuilder<MacroCriterion> entity)
        {
            entity.HasKey(e => e.MacroCriterionId).HasName("pk_macro_criterion_id");

            entity.ToTable("macro_criteria");

            entity.Property(e => e.MacroCriterionId).HasColumnName("macro_criterion_id");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .HasColumnName("name");
            entity.Property(e => e.VariableType)
                .HasMaxLength(16)
                .HasColumnName("variable_type");
            entity.Property(e => e.Observation)
                .HasMaxLength(256)
                .HasColumnName("observation");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.EvaluationFunction).HasColumnName("evaluation_function");
        }
    }
}
