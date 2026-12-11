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
   public class VoucherDetailsConfiguration:IEntityTypeConfiguration<VoucherDetails>
    {
        public void Configure(EntityTypeBuilder<VoucherDetails> builder)
        {
            //for Voucher
            builder.HasOne(v => v.Voucher)
                .WithMany(vd => vd.VoucherDetails)
                .HasForeignKey(vd => vd.VoucherId)
                .OnDelete(DeleteBehavior.NoAction);

            //for Floorsheet
            builder.HasOne(fi=>fi.FloorsheetImport)
                .WithMany(vd => vd.VoucherDetails)
                .HasForeignKey(vd => vd.FloorSheetImportId)
                .OnDelete(DeleteBehavior.NoAction);

            //for Client
            builder.HasOne(c => c.Client)
                .WithMany( v=> v.VoucherDetails)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(ah => ah.AccountHead)
                .WithMany(vd => vd.VoucherDetails)
                .HasForeignKey(ah => ah.AccountHeadId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ChangedByUser)
                .WithMany(u => u.VoucherDetailsChangedByUsers)
                .HasForeignKey(pa => pa.ChangedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.VoucherDetailsCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.VoucherDetailsApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
