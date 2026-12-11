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
    public class AccountHeadConfiguration : IEntityTypeConfiguration<AccountHead>
    {
        public void Configure(EntityTypeBuilder<AccountHead> builder)
        {
            builder.HasOne(pa => pa.Clients)
                .WithMany(ah => ah.AccountHeads)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ChangedByUser)
               .WithMany(u => u.AccountHeadChangedByUsers)
               .HasForeignKey(pa => pa.ChangedBy)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.AccountHeadCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.AccountHeadApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.PortfolioAccount)
                .WithOne(pa => pa.AccountHead)
                .HasForeignKey<AccountHead>(a => a.PortfolioAccountId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
