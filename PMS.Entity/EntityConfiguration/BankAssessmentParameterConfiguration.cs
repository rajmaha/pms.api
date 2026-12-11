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
    public class BankAssessmentParameterConfiguration : IEntityTypeConfiguration<BankAssessmentParameter>
    {
        public void Configure(EntityTypeBuilder<BankAssessmentParameter> builder)
        {
            builder.HasOne(pa => pa.ChangedByUser)
              .WithMany(u => u.BankAssessmentChangedByUsers)
              .HasForeignKey(pa => pa.ChangedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.BankAssessmentCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.BankAssessmentApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.FiscalYear)
               .WithMany(u => u.BankAssessmentParameters)
               .HasForeignKey(pa => pa.FiscalYearId)
               .OnDelete(DeleteBehavior.NoAction);


        }
    }
}
