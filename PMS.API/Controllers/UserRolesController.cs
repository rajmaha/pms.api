using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PMS.Services.Infrastructure;
using PMS.Entity.Model;
using PMS.Entity.Entity;
using Microsoft.EntityFrameworkCore;
using PMS.API.PermissionBasedAuthorization;
using PMS.Entity.Infrastructure;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRolesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;

        public UserRolesController(IUnitOfWork unitOfWork,
                                   UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        /// <summary>
        /// get paginated list of all users to add/remove from the role
        /// </summary>
        /// <param name="roleId">id of role for which users are to be added or removed.</param>
        /// <param name="pageSize"> pageSize for pagination.</param>
        /// <param name="pageNumber">page number for pagination</param>
        /// <param name="loginName">search according to user's login name if
        /// supplied value is not null.</param>


        [HttpGet("~/api/[controller]/[action]/{roleId}")]
        [AuthorizeAction(MenuName.ASSIGN_ROLES, TaskName.READ)]
        public async Task<ActionResult<PagedObject<UserRoleAllotmentDTO>>> UserAllotmentList(string roleId, int pageSize,
                                                                                             int pageNumber, string loginName)
            => await _unitOfWork.ApplicationRoleRepository.AnyAsync(x => x.Id == roleId && x.IsActive)
                ? await _unitOfWork.UserRoleRepository.GetUserAllotmentListByRoleIdAndLoginName(roleId, loginName)
                                                      .PageAsync(pageSize, pageNumber)
                : NotFound();


        /// <summary>
        /// add/remove users from the role
        /// </summary>
        /// <param name="roleId">id of role for which users are to be added/removed.</param>
        [HttpPut("~/api/[controller]/[action]/{roleId}")]
        [AuthorizeAction(MenuName.ASSIGN_ROLES, TaskName.UPDATE)]
        public async Task<ActionResult> AllotUsersInRole(string roleId, [FromBody] List<UpdateUserRoleDTO> userRoleDTO)
        {
            if (ModelState.IsValid)
            {
                var currentDatetime = DateTime.Now.ToNepalTime();
                var role = await _unitOfWork.ApplicationRoleRepository.GetById(roleId);
                if (role == null || !role.IsActive)
                    return NotFound();

                for (int i = 0; i < userRoleDTO.Count; i++)
                {
                    var user = await _userManager.FindByIdAsync(userRoleDTO[i].UserId);
                    if (userRoleDTO[i].IsSelected && !await _userManager.IsInRoleAsync(user, role.Name))
                    {
                        var alreadyAssignedRole = (await _unitOfWork.UserRoleRepository.SelectWhere(u => u.UserId == userRoleDTO[i].UserId)).ToList();
                        if (alreadyAssignedRole.Count > 0)
                            foreach (var userRole in alreadyAssignedRole)
                            {
                                _unitOfWork.UserRoleRepository.Delete(userRole);
                            }

                        await _unitOfWork.UserRoleRepository.Insert(new ApplicationUserRole
                        {
                            UserId = userRoleDTO[i].UserId,
                            RoleId = roleId,
                            AssignedOn = currentDatetime
                        });
                    }
                    else if (!userRoleDTO[i].IsSelected && await _userManager.IsInRoleAsync(user, role.Name))
                    {
                        var entity = await _unitOfWork.UserRoleRepository.SelectWhereQuery(x => x.UserId == userRoleDTO[i].UserId
                                                                                         && x.RoleId == roleId).FirstOrDefaultAsync();
                        _unitOfWork.UserRoleRepository.Delete(entity);
                    }

                    else
                        continue;
                    await _unitOfWork.SaveAsync();
                }
                return NoContent();
            }
            return BadRequest(ModelState);
        }

        /// <summary>
        /// get paginated list of users in current role
        /// </summary>
        /// <param name="roleId">the id of role whose users are to be fetched</param>
        /// <param name="pageSize">for pagination</param>
        /// <param name="pageNumber">for pagination</param>
        /// <param name="loginName">search according to user's login name if
        /// supplied value is not null.</param>
        [HttpGet("~/api/[controller]/[action]/{roleId}")]
        [AuthorizeAction(MenuName.ASSIGN_ROLES, TaskName.READ)]
        public async Task<PagedObject<UserInRoleDTO>> ListUsersInRole(string roleId, int pageSize,
                                                                      int pageNumber, string loginName)
            => await _unitOfWork.UserRoleRepository.GetUsersByRoleIdAndLoginName(roleId, loginName)
                                                  .PageAsync(pageSize, pageNumber);


        [HttpGet("~/api/[controller]/[action]/roleName")]
        public async Task<List<UserDetailsDTO>> ListUsersByRoleName(string roleName)
            => await _unitOfWork.UserRoleRepository.GetUserByRoleName(roleName);
    }
}
