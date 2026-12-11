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
    public class RoleMenuItemTaskActionConfiguration : IEntityTypeConfiguration<RoleMenuItemTaskAction>
    {
        public void Configure(EntityTypeBuilder<RoleMenuItemTaskAction> builder)
        {
            builder.HasKey(x => new 
            {
                x.MenuItemId, 
                x.TaskActionId, 
                x.RoleId 
            });
            builder.HasOne(x => x.MenuItemTaskAction)
                   .WithMany()
                   .HasForeignKey(x => new
                   {
                       x.MenuItemId,
                       x.TaskActionId
                   })
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Role)
                   .WithMany(x => x.RoleMenuItemTaskActions)
                   .HasForeignKey(x => x.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
