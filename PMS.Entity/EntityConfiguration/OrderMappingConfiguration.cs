using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;

namespace PMS.Entity.EntityConfiguration
{
    public class OrderMappingConfiguration : IEntityTypeConfiguration<OrderMapping>
    {
        public void Configure(EntityTypeBuilder<OrderMapping> builder)
        {
            builder.HasOne(o => o.FloorsheetImportDetail)
                .WithOne(f => f.OrderMapping)
                .HasForeignKey<OrderMapping>(o => o.FloorsheetImportDetailId);


            builder.HasOne(pa => pa.ChangedByUser)
               .WithMany(u => u.OrderMappingChangedByUsers)
               .HasForeignKey(pa => pa.ChangedBy)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.OrderMappingCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.OrderMappingApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
