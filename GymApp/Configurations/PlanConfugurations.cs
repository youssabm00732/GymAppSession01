using GymApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymApp.Configurations
{
    public class PlanConfugurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            // write fluent api of plan 
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(d => d.Description).HasMaxLength(200);
            builder.Property(p => p.Price).HasColumnType("decimal(10,2)");
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GetDate()");

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("DurationCheckValue", "Duration Between 1 and 365");
            });
        }
    }
}
