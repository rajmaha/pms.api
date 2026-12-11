using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;

namespace PMS.Entity.EntityConfiguration
{
    public class ChargeRateConfiguration : IEntityTypeConfiguration<ChargeRate>
    {
        public void Configure(EntityTypeBuilder<ChargeRate> builder)
        {
            

            builder.HasOne(r => r.Charge)
                .WithMany(t => t.ChargeRates)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ChangedByUser)
                .WithMany(u => u.ChargeRateChangedByUsers)
                .HasForeignKey(pa => pa.ChangedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.ChargeRateCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.ChargeRateApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
