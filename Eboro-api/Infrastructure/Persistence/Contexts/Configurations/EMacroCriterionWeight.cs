using Eboro_api.Shared.BaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eboro_api.Infrastructure.Persistence.Contexts.Configurations
{
    public class EMacroCriterionWeight : IEntityTypeConfiguration<MacroCriterionWeight>
    {
        public void Configure(EntityTypeBuilder<MacroCriterionWeight> entity)
        {
            entity.HasKey(e => e.WeightId).HasName("pk_macro_criterion_weight_id");

            entity.ToTable("macro_criterion_weight", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint("ck_macro_criterion_weight_amount_range", "min_amount <= max_amount");
                tableBuilder.HasCheckConstraint("ck_macro_criterion_weight_percentage_weight", "percentage_weight >= 0 and percentage_weight <= 100");
            });

            entity.Property(e => e.WeightId).HasColumnName("weight_id");
            entity.Property(e => e.MinAmount).HasColumnName("min_amount");
            entity.Property(e => e.MaxAmount).HasColumnName("max_amount");
            entity.Property(e => e.PercentageWeight)
                .HasPrecision(10, 2)
                .HasColumnName("percentage_weight");
            entity.Property(e => e.MacroCriterionId).HasColumnName("macro_criterion_id");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.State)
                .HasDefaultValue(true)
                .HasColumnName("state");


            entity.HasOne(d => d.MacroCriterion).WithMany(p => p.MacroCriterionWeights)
                .HasForeignKey(d => d.MacroCriterionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_macro_criterion_weight_macro_criterion_id");
        }
    }
}

