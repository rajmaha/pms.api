using Microsoft.AspNetCore.Identity;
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
    public class UserRoleRepository : Repository<ApplicationUserRole>, IUserRoleRepository
    {
        private readonly PMSContext context;

        public UserRoleRepository(PMSContext context) : base(context)
        {
            this.context = context;
        }

        public IQueryable<UserRoleAllotmentDTO> GetUserAllotmentListByRoleIdAndLoginName(string roleId, string loginName)
            => from applicationUser in context.ApplicationUsers.Include(x => x.Status)
               join user in context.Users
               on applicationUser.UserId equals user.Id
               join x in context.UserRoles
               on user.Id equals x.UserId into usrRole
               from userRole in usrRole.DefaultIfEmpty()

               where
               EF.Functions.Like(applicationUser.LoginName, $"%{loginName}%")
               && (userRole == null || roleId == userRole.RoleId)

               select new UserRoleAllotmentDTO
               {
                   UserId = user.Id,
                   FullName = applicationUser.FullName,
                   LoginName = applicationUser.LoginName,
                   Status = applicationUser.Status.Name,
                   IsSelected = roleId == userRole.RoleId
               };

        public IQueryable<UserInRoleDTO> GetUsersByRoleIdAndLoginName(string roleId, string loginName)
            => from applicationUser in context.ApplicationUsers.Include(x => x.Status)
               join user in context.Users
               on applicationUser.UserId equals user.Id
               join userRole in context.UserRoles
               on user.Id equals userRole.UserId
               join role in context.Roles
               on userRole.RoleId equals role.Id

               where
               roleId == userRole.RoleId
               && role.IsActive
               && EF.Functions.Like(applicationUser.LoginName, $"%{loginName}%")

               select new UserInRoleDTO
               {
                   AssignedOn = userRole.AssignedOn,
                   UserId = user.Id,
                   FullName = applicationUser.FullName,
                   LoginName = applicationUser.LoginName,
                   Status = applicationUser.Status.Name,
               };


        public async Task RemoveUsersFromRole(string roleId)
        {
            var userRoles = await context.UserRoles.Where(x => x.RoleId == roleId).ToArrayAsync();
            context.UserRoles.RemoveRange(userRoles);
        }

        public async Task RemovePermissionsFromRole(string roleId)
        {
            var userRoles = await context.RoleMenuItemTaskActions.Where(x => x.RoleId == roleId).ToArrayAsync();
            context.RoleMenuItemTaskActions.RemoveRange(userRoles);
        }

        public async Task<List<UserDetailsDTO>> GetUserByRoleName(string roleName)
        {
            try
            {
                var check = context.Roles.Where(u => u.Name == roleName).Select(u => u.Name).SingleOrDefault();
                if (check!=null)
                {
                    return await (from a in context.ApplicationUsers
                                  join b in context.UserRoles
                                  on a.UserId equals b.UserId
                                  join c in context.Roles on b.RoleId equals c.Id
                                  where c.Name == roleName

                                  select new UserDetailsDTO
                                  {
                                      UserId = a.Id,
                                      FullName = a.FullName,
                                      LoginName = a.LoginName,
                                      Email = a.Email,
                                      RoleName = c.Name,
                                  }).ToListAsync();
                }
                else
                {
                    List<UserDetailsDTO> userDetailsList = new List<UserDetailsDTO>();
                    userDetailsList.Add(new UserDetailsDTO
                    {
                        RoleName = "Invalid Role Name",
                    });

                    return userDetailsList;

                }

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
    }
}
