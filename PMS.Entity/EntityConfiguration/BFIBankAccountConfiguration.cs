using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity.FixedReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.EntityConfiguration
{
    public class BFIBankAccountConfiguration : IEntityTypeConfiguration<BFIBankAccount>
    {
        public void Configure(EntityTypeBuilder<BFIBankAccount> builder)
        {
            builder.HasOne(pa => pa.ChangedByUser)
               .WithMany(u => u.BFIBankAccountChangedByUsers)
               .HasForeignKey(pa => pa.ChangedBy)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.BFIBankAccountCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.BFIBankAccountApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.Bfi)
               .WithMany(u => u.BfiBankAccounts)
               .HasForeignKey(pa => pa.BfiId)
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.BfiBranch)
            .WithMany(u => u.BFIBankAccounts)
            .HasForeignKey(pa => pa.BfiBranchId)
            .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
