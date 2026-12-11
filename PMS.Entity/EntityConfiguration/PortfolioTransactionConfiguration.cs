using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;

namespace PMS.Entity.EntityConfiguration
{
    public class PortfolioTransactionConfiguration : IEntityTypeConfiguration<PortfolioTransaction>
    {
        public void Configure(EntityTypeBuilder<PortfolioTransaction> builder)
        {
            builder.HasMany(x => x.PortfolioTransactionCharges)
                   .WithOne(x => x.PortfolioTransaction)
                   .HasForeignKey(x => x.PortfolioTransactionId)
                   .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.TransactionType)
                   .WithMany(t => t.PortfolioTransactions)
                   .HasForeignKey(p => p.TransactionTypeId)
                   .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.CashTransaction)
                   .WithOne(x => x.PortfolioTransaction)
                   .HasForeignKey<CashTransaction>(x => x.PortfolioTransactionId)
                   .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.StockTransaction)
                   .WithOne(x => x.PortfolioTransaction)
                   .HasForeignKey<StockTransaction>(x => x.PortfolioTransactionId)
                   .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(x => x.PortfolioAccount)
                   .WithMany(x => x.PortfolioTransactions)
                   .OnDelete(DeleteBehavior.NoAction);
            //PortfolioTransactions => plural table name
            builder.Property(c => c.TransactionNumber)
                   .HasDefaultValueSql($"'INT' + RIGHT('00000000' +  CAST(IDENT_CURRENT('[{nameof(PortfolioTransaction)}s]') AS VARCHAR(8)), 8)");
            //builder.HasIndex(x => x.TransactionNumber).IsUnique();


            builder.HasOne(pa => pa.ChangedByUser)
                .WithMany(u => u.PortfolioTransactionChangedByUsers)
                .HasForeignKey(pa => pa.ChangedBy)
                  .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.PortfolioTransactionCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.PortfolioTransactionApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.Voucher)
                .WithOne(u => u.PortfolioTransaction)
                .HasForeignKey<Voucher>(pa => pa.PortfolioTransactionId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
