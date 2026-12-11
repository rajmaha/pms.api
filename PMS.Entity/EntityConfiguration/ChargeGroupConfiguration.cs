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
    public class ChargeGroupConfiguration : IEntityTypeConfiguration<ChargeGroup>
    {
        public void Configure(EntityTypeBuilder<ChargeGroup> builder)
        {
            builder.HasMany(cc => cc.ChargeClientTypes)
               .WithOne(cg => cg.ChargeGroup)
               .HasForeignKey(pa => pa.ChargeGroupId);

            builder.HasMany(cc => cc.ChargePortfolioProducts)
               .WithOne(cg => cg.ChargeGroup)
               .HasForeignKey(pa => pa.ChargeGroupId);

            builder.HasMany(cc => cc.ChargeTransactionTypes)
               .WithOne(cg => cg.ChargeGroup)
               .HasForeignKey(pa => pa.ChargeGroupId);

            builder.HasMany(cc => cc.ChargeRates)
             .WithOne(cg => cg.ChargeGroup)
             .HasForeignKey(pa => pa.ChargeGroupId);
        }
    }
}
