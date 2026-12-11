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
    public class BFIConfiguration : IEntityTypeConfiguration<BFI>
    {
        public void Configure(EntityTypeBuilder<BFI> builder)
        {
            //with bank...
            builder.HasOne(bfi => bfi.Bank)
                .WithOne(b => b.Bfi)
                .HasForeignKey<BFI>(bfi => bfi.BankId)
                .OnDelete(DeleteBehavior.NoAction);

            //with BankAssessmentParameter....
            builder.HasMany(bfi => bfi.BankAssessmentParameters)
               .WithOne(bap => bap.Bfi)
               .HasForeignKey(bap => bap.BfiId)
               .OnDelete(DeleteBehavior.NoAction);

            //with BFiBankAccount....
            builder.HasMany(bfi => bfi.BfiBankAccounts)
                .WithOne(bfiacc => bfiacc.Bfi)
                .HasForeignKey(bfiacc => bfiacc.BfiId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.BfiFixedDepositAccounts)
                .WithOne(f => f.BFI)
                .HasForeignKey(f => f.BfiId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
