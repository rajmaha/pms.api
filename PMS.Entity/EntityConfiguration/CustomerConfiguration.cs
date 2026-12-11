using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;

namespace PMS.Entity.EntityConfiguration
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(u => u.CustomerId);

            builder.HasOne(u => u.BankAccount)
                .WithOne(b => b.Customer)
                .HasForeignKey<BankAccount>(b => b.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(u => u.Addresses)
                .WithOne(a => a.Customer)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(u => u.Occupation)
                .WithOne(o => o.Customer)
                .HasForeignKey<Occupation>(u => u.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.AbroadCustomerDetail)
                .WithOne(a => a.Customer)
                .HasForeignKey<AbroadCustomerDetail>(b => b.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.UserDocument)
                .WithOne(c => c.Customer)
                .HasForeignKey<UserDocument>(d => d.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            //builder.HasOne(u => u.CompanyBranch)
            //    .WithMany(c => c.Custoemr)
            //    .HasForeignKey(u => u.CompanyBranchId)
            //    .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(u => u.Country)
                .WithMany(c => c.Customers)
                .HasForeignKey(u => u.CountryId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.Guardian)
                .WithOne(g => g.Customer)
                .HasForeignKey<Guardian>(g => g.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.Nominee)
                .WithOne(n => n.Customer)
                .HasForeignKey<Nominee>(n => n.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.District)
                .WithMany(d => d.Customers)
                .HasForeignKey(u => u.CitizenshipIssuedDistrict)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.PassportDistrict)
                .WithMany(d => d.UserPassports)
                .HasForeignKey(u => u.PassportIssuedDistrict)
                .OnDelete(DeleteBehavior.NoAction);

          

            builder.HasOne(u => u.RejectedReason)
                .WithOne(r => r.Customer)
                .HasForeignKey<RejectedReason>(r => r.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(cu => cu.Client)
                .WithOne(cl => cl.Customer)
                .HasForeignKey<Customer>(cu => cu.ClientId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}