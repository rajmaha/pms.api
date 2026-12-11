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
    public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
    {
        public void Configure(EntityTypeBuilder<Announcement> builder)
        {
            builder.HasOne(a => a.Company)
                 .WithMany(c => c.Announcements)
                 .HasForeignKey(a => a.CompanyId)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ChangedByUser)
               .WithMany(u => u.AnnouncementChangedByUsers)
               .HasForeignKey(pa => pa.ChangedBy)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.AnnouncementCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.AnnouncementApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
