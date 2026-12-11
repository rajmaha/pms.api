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
    public class FixedDepositAccountConfiguration : IEntityTypeConfiguration<FixedDepositAccount>
    {
        public void Configure(EntityTypeBuilder<FixedDepositAccount> builder)
        {
            builder.HasOne(fd => fd.RelationManager)
                .WithMany(u => u.FixedDepositAccounts)
                .HasForeignKey(fd => fd.RelationManagerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(fd => fd.ReferringBranch)
                .WithMany(cb => cb.FixedDepositAccounts)
                .HasForeignKey(fd => fd.ReferringBranchId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(pa => pa.ChangedByUser)
              .WithMany(u => u.FixedDepositAccountChangedByUsers)
              .HasForeignKey(pa => pa.ChangedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.FixedDepositAccountCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.FixedDepositAccountApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(fd =>fd.AccountNumber)
                   .HasComputedColumnSql("'FR' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8)")
                   .ValueGeneratedOnAddOrUpdate();

        }
    }
}
