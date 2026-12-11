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
    public class BrokerClientCodeConfiguration : IEntityTypeConfiguration<BrokerClientCode>
    {

        public void Configure(EntityTypeBuilder<BrokerClientCode> builder)
        {
            //for customer
            builder.HasOne(b => b.Client)
                .WithMany(c => c.BrokerClientCodes)
                .HasForeignKey(b => b.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

            //for Broker
            builder.HasOne(bcc => bcc.Broker)
                .WithMany(b => b.BrokerClientCodes)
                .HasForeignKey(bcc => bcc.BrokerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ChangedByUser)
              .WithMany(u => u.BrokerClientCodeChangedByUsers)
              .HasForeignKey(pa => pa.ChangedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.CreatedByUser)
                .WithMany(u => u.BrokerClientCodeCreatedByUsers)
                .HasForeignKey(pa => pa.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pa => pa.ApprovedByUser)
                .WithMany(u => u.BrokerClientCodeApprovedByUsers)
                .HasForeignKey(pa => pa.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
