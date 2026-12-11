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
    public class PortfolioAccountConfiguration : IEntityTypeConfiguration<PortfolioAccount>
    {
        public void Configure(EntityTypeBuilder<PortfolioAccount> builder)
        {
            builder.Property(p => p.PortfolioAccountNumber)
                   .HasComputedColumnSql("RIGHT('00000000' + CAST([Id] AS VARCHAR(8)), 8)")
                   .ValueGeneratedOnAddOrUpdate();

            builder.HasOne(x => x.ResourceManager)
                   .WithMany()
                   .HasForeignKey(x => x.ResourceManagerId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.PortfolioProduct)
                   .WithMany(x => x.PortfolioAccounts)
                   .HasForeignKey(x => x.PortfolioProductId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Client)
                   .WithMany(x => x.PortfolioAccounts)
                   .HasForeignKey(x => x.ClientId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.ExpiryDate)
                   .HasComputedColumnSql("DATEADD(month," +
                                         $" {nameof(PortfolioAccount.InvestmentMonth)}," +
                                         $" {nameof(PortfolioAccount.CommencementDate)})")
                   .ValueGeneratedOnAddOrUpdate();

            builder.HasMany(x => x.PortfolioTransactions)
                   .WithOne(x => x.PortfolioAccount)
                   .HasForeignKey(x => x.PortfolioAccountId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(pa => pa.OrderMappings)
                   .WithOne(om => om.PortfolioAccount)
                   .HasForeignKey(pa => pa.PortfolioAccountId);

            builder.HasOne(pa => pa.ChangedByUser)
                .WithMany(u => u.PortfolioAccountChangedByUsers)
                .HasForeignKey(pa => pa.ChangedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.PortfolioAccountCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.PortfolioAccountApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            //builder.HasOne(ah => ah.AccountHead)
            //   .WithOne(pa => pa.PortfolioAccount)
            //   .HasForeignKey<PortfolioAccount>(pa => pa.AccountHeadId)
            //   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
