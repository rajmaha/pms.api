using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
    public class RolePermissionRepository : Repository<RoleMenuItemTaskAction>, IRolePermissionRepository
    {
        private readonly PMSContext context;

        public RolePermissionRepository(PMSContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<PermissionsForRoleDTO>> GetPermissionAllotmentListForMenuItemIdByRoleId(string roleId, int menuItemId)
        {
            return await (from taskAction in context.TaskActions
                          join menuItemTaskAction in context.MenuItemTaskActions.Where(x => x.MenuItemId == menuItemId)
                          on taskAction.Id equals menuItemTaskAction.TaskActionId
                          join rp in context.RoleMenuItemTaskActions.Where(x => x.RoleId == roleId && x.Role.IsActive)
                          on new
                          {
                              menuItemTaskAction.MenuItemId,
                              menuItemTaskAction.TaskActionId
                          }
                          equals new
                          {
                              rp.MenuItemId,
                              rp.TaskActionId
                          } into temp
                          from rolePermission in temp.DefaultIfEmpty()
                          select new PermissionsForRoleDTO
                          {
                              MenuItemId = menuItemTaskAction.MenuItemId,
                              TaskActionId = menuItemTaskAction.TaskActionId,
                              TaskName = taskAction.Name,
                              IsSelected = rolePermission != null
                          }).ToListAsync();
        }

        public async Task<IEnumerable<object>> GetPermissionAllotmentListByRoleId(string roleId)
        {
            var permissions = await (from menuItemTaskAction in context.MenuItemTaskActions
                                     join taskAction in context.TaskActions
                                     on menuItemTaskAction.TaskActionId equals taskAction.Id
                                     join menuItems in context.MenuItems on menuItemTaskAction.MenuItemId equals menuItems.Id
                                     join rp in context.RoleMenuItemTaskActions.Where(x => x.RoleId == roleId && x.Role.IsActive)
                                on new
                                {
                                    menuItemTaskAction.MenuItemId,
                                    menuItemTaskAction.TaskActionId
                                }
                                equals new
                                {
                                    rp.MenuItemId,
                                    rp.TaskActionId
                                } into temp
                                from rolePermission in temp.DefaultIfEmpty()
                                orderby menuItems.Order ascending
                                select new
                                {
                                    menuItemTaskAction.MenuItem,
                                    TaskActionId = menuItemTaskAction.TaskActionId,
                                    TaskName = taskAction.Name,
                                    IsSelected = rolePermission != null
                                })
                                .ToListAsync();
            
            return from permission in permissions
                   group new
                   {
                       permission.TaskActionId,
                       permission.TaskName,
                       permission.IsSelected
                   } by permission.MenuItem into grp
                   select new
                   {
                       MenuItemId = grp.Key.Id,
                       MenuItemName = grp.Key.Name,
                       TaskAction = grp.ToList()
                   };
                   
        }
    }
}
