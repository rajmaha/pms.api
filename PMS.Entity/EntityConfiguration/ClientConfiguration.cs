using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Entity.Entity;

namespace PMS.Entity.EntityConfiguration
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.Property(c => c.ClientAccountNo)
                .HasComputedColumnSql("case when [ClientType] = 1 then 'IND' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) when [ClientType] = 2 then 'INS' + RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) else RIGHT('00000000' +  CAST([Id] AS VARCHAR(8)), 8) end");

            builder.HasOne(c => c.ApprovedByUser)
                .WithMany(u => u.ClientApprovedByUsers)
                .HasForeignKey(c => c.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.ChangedByUser)
                .WithMany(u => u.ClientChangedByUsers)
                .HasForeignKey(c => c.ChangedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.CreatedByUser)
                .WithMany(u => u.ClientCreatedByUsers)
                .HasForeignKey(c => c.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.ApplicationUser)
                .WithOne(u => u.Client)
                .HasForeignKey<Client>(c => c.ApplicationUserId);

            builder.HasOne(c => c.FormStatus)
              .WithMany(s => s.Clients)
            .HasForeignKey(c => c.StatusId);

            builder.HasMany(c => c.FixedDepositAccounts)
                .WithOne(fd => fd.Client)
                .HasForeignKey(fd => fd.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(c=>c.AccountHeads)
                .WithOne(a=>a.Clients)
                .HasForeignKey(a=>a.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}