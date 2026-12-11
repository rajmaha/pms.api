using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;

namespace PMS.Entity.EntityConfiguration
{
    public class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
    {
        public void Configure(EntityTypeBuilder<Institution> builder)
        {
            builder.HasOne(i => i.LegalStatus)
                .WithMany(l => l.Institutions)
                .HasForeignKey(i => i.LegalStatusId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(i => i.Address)
                .WithOne(a => a.Institution)
                .HasForeignKey<Address>(a => a.InstitutionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(i => i.CompanyBranch)
                .WithMany(b => b.Institutions)
                .HasForeignKey(i => i.CompanyBranchId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(i => i.Client)
                .WithOne(cl => cl.Institution)
                .HasForeignKey<Institution>(i => i.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

            //builder.HasOne(c => c.ApprovedByUser)
            //    .WithMany(u => u.InstitutionApprovedByUsers)
            //    .HasForeignKey(c => c.ApprovedBy)
            //    .OnDelete(DeleteBehavior.NoAction);

            //builder.HasOne(c => c.ChangedByUser)
            //    .WithMany(u => u.InstitutionChangedByUsers)
            //    .HasForeignKey(c => c.ChangedBy)
            //    .OnDelete(DeleteBehavior.NoAction);

            //builder.HasOne(c => c.CreatedByUser)
            //    .WithMany(u => u.InstitutionCreatedByUsers)
            //    .HasForeignKey(c => c.CreatedBy)
            //    .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
