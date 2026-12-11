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
    public class BillPaymentConfiguration : IEntityTypeConfiguration<BillPayment>
    {
        public void Configure(EntityTypeBuilder<BillPayment> builder)
        {
            builder.HasOne(bp => bp.Bank)
                .WithMany(b => b.BillPayments)
                .HasForeignKey(bp => bp.BankId).
                 IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.Bill)
               .WithMany(a => a.BillPayments)
               .HasForeignKey(a => a.BillId)
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ChangedByUser)
               .WithMany(u => u.BillPaymentChangedByUsers)
               .HasForeignKey(pa => pa.ChangedBy)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.BillPaymentCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.BillPaymentApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
