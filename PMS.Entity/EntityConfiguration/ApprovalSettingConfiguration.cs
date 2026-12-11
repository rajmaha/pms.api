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
    public class ApprovalModuleConfiguration : IEntityTypeConfiguration<ApprovalModuleSetting>
    {
        public void Configure(EntityTypeBuilder<ApprovalModuleSetting> builder)
        {
            builder.HasMany(a =>a.Approval)
                .WithOne(a=>a.ApprovalModuleSetting)
                .HasForeignKey(a=>a.ApprovalModuleSettingId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.ApplicationRole)
                .WithMany(a => a.ApprovalMenuSetting)
                .HasForeignKey(a => a.RoleId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }

    /*
    public class ApprovalRoleConfiguration : IEntityTypeConfiguration<ApprovalRoleSetting>
    {
        public void Configure(EntityTypeBuilder<ApprovalRoleSetting> builder)
        {
            builder.HasOne(a => a.ApplicationRole)
                 .WithOne(a => a.ApprovalRoleSetting)
                 .HasForeignKey<ApprovalRoleSetting>(a => a.RoleId).
                 OnDelete(DeleteBehavior.NoAction);


            builder.HasMany(a => a.ApprovalModuleSettings)
                .WithOne(a => a.ApprovalRoleSetting)
                .HasForeignKey(a => a.ApprovalRoleSettingId).
                OnDelete(DeleteBehavior.NoAction);
        }
    }
    */

    public class ApprovalConfiguration : IEntityTypeConfiguration<Approvals>
    {
        public void Configure(EntityTypeBuilder<Approvals> builder)
        {
            builder.HasOne(a =>a.ApprovalModuleSetting)
              .WithMany(a=>a.Approval)
              .HasForeignKey(a=>a.ApprovalModuleSettingId)
              .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.ApprovedByUser)
               .WithMany(b=>b.ApprovalApprovedByUsers)
               .HasForeignKey(a =>a.ApprovedBy)
               .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
