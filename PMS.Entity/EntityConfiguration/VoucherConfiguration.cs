using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.EntityConfiguration
{
  public  class VoucherConfiguration: IEntityTypeConfiguration<Voucher>
    {
        public void Configure(EntityTypeBuilder<Voucher> builder)
        {
            //for JournalVoucher
            builder.Property(v => v.VoucherNo)
                .HasComputedColumnSql("'JV' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8)");


            builder.HasOne(f => f.FiscalYear)
               .WithMany(v => v.Vouchers)
               .HasForeignKey(vd => vd.FiscalYearId)
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ChangedByUser)
                .WithMany(u => u.VoucherChangedByUsers)
                .HasForeignKey(pa => pa.ChangedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.VoucherCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.VoucherApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
