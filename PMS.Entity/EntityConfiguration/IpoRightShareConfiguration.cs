using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.EntityConfiguration
{
    public class IpoRightShareConfiguration : IEntityTypeConfiguration<IpoRightShare>
    {
        public void Configure(EntityTypeBuilder<IpoRightShare> builder)
        {
            builder.HasOne(i => i.PortfolioAccount)
                   .WithMany(p => p.IpoRightShares)
                   .HasForeignKey(i => i.PortfolioAccountId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(i => i.Announcement)
                   .WithMany(a => a.IpoRightShares)
                   .HasForeignKey(i => i.AnnouncementId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(i => new 
            {
                i.AnnouncementId,
                i.PortfolioAccountId 
            }).IsUnique();
        }
    }

    public class IpoRightShareAllotmentConfiguration : IEntityTypeConfiguration<IpoRightShareAllotment>
    {
        public void Configure(EntityTypeBuilder<IpoRightShareAllotment> builder)
        {
            builder.HasOne(a => a.IpoRightShare)
                   .WithOne(i => i.IpoRightShareAllotment)
                   .HasForeignKey<IpoRightShareAllotment>(a => a.IpoRightShareId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
