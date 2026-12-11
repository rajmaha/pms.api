using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;

namespace PMS.Entity.EntityConfiguration
{
    public class OccupationConfiguration : IEntityTypeConfiguration<Occupation>
    {
        public OccupationConfiguration()
        {
        }

        public void Configure(EntityTypeBuilder<Occupation> builder)
        {
            builder.HasOne(o => o.OccupationType)
                .WithMany(ot => ot.Occupations)
                .HasForeignKey(o => o.OccupationTypeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(o => o.BusinessType)
                .WithMany(b => b.Occupations)
                .HasForeignKey(o => o.BusinessTypeId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(o => o.OccupationDesignation)
                .WithMany(od => od.Occupations)
                .HasForeignKey(o => o.OccupationDesignationId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(o => o.InvestmentCompanyDesignation)
                .WithMany(i => i.InvestmentCompanies)
                .HasForeignKey(o => o.InvestmentCompanyDesignationId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(o => o.AnnualIncome)
                .WithMany(a => a.Occupations)
                .HasForeignKey(o => o.AnnualIncomeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}