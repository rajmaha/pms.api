using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.EntityConfiguration
{
    public class BillConfiguration : IEntityTypeConfiguration<Bill>
    {
        public void Configure(EntityTypeBuilder<Bill> builder)
        {
            builder.HasOne(b => b.PortfolioAccount)
                   .WithMany(pa => pa.Bills)
                   .HasForeignKey(b => b.PortfolioAccountId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.BillPayments)
                   .WithOne(bp => bp.Bill)
                   .HasForeignKey(bp => bp.BillId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.PortfolioTransactions)
                   .WithOne(pt => pt.Bill)
                   .HasForeignKey(pt => pt.BillId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(b => b.Broker)
                   .WithMany(broker => broker.Bills)
                   .HasForeignKey(b => b.BrokerId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.Property(p => p.BillNumber)
                   .HasComputedColumnSql($"CASE" +
                                            $" WHEN [StockDirection] = {(int)StockDirection.Buy}" +
                                                $" THEN 'B/' + right('00000000' + cast([{nameof(Bill.Id)}] as varchar(8)), 8) " +
                                                        $"+ '/' + cast(YEAR(CURRENT_TIMESTAMP) as varchar(5))" +
                                           $" ELSE" +
                                                $" 'S/' + right('00000000' + cast([{nameof(Bill.Id)}] as varchar(8)), 8) " +
                                                $"+ '/' + cast(YEAR(CURRENT_TIMESTAMP) as varchar(5))" +
                                         $" END")
                   .ValueGeneratedOnAddOrUpdate();

            builder.HasOne(pa => pa.ChangedByUser)
               .WithMany(u => u.BillChangedByUsers)
               .HasForeignKey(pa => pa.ChangedBy)
                 .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.BillCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.BillApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
