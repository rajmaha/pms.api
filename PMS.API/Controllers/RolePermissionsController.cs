using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.API.PermissionBasedAuthorization;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public RolePermissionsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("~/api/[controller]/[action]")]
        [AuthorizeAction(MenuName.MAINTAIN_PRIVILEGE, TaskName.READ)]
        public async Task<IEnumerable<object>> GetMenuItems()
            => await _unitOfWork.MenuItemRepository.SelectWhereQuery()
                                                  .Select(x => new MenuItemDTO { Id = x.Id, Name = x.Name })
                                                  .ToListAsync();

        //[AuthorizeAction(MenuName.MAINTAIN_PRIVILEGE, TaskName.READ)]
        [HttpGet("~/api/[controller]/[action]/{roleId}")]
        public async Task<ActionResult> PermissionAllotmentList(string roleId)
        {
            var entity = await _unitOfWork.ApplicationRoleRepository.GetById(roleId);
            return entity?.IsActive == true
                ? Ok(await _unitOfWork.RolePermissionRepository.GetPermissionAllotmentListByRoleId(roleId))
                : NotFound();       
        }

        [HttpPut("~/api/[controller]/[action]/{roleId}")]
        [AuthorizeAction(MenuName.MAINTAIN_PRIVILEGE, TaskName.UPDATE)]
        public async Task<IActionResult> AllotPermissionsForRole(string roleId,
                                                                 [FromBody] List<UpdateRolePermissionDTO> rolePermissionDTO)
        {
            if (ModelState.IsValid)
            {
                var role = await _unitOfWork.ApplicationRoleRepository.GetById(roleId);
                if (role == null || !role.IsActive)
                    return NotFound();

                for (int i = 0; i < rolePermissionDTO.Count; i++)
                {
                    var currentEntity = new RoleMenuItemTaskAction
                    {
                        MenuItemId = rolePermissionDTO[i].MenuItemId,
                        TaskActionId = rolePermissionDTO[i].TaskActionId,
                        RoleId = roleId
                    };
                    var roleHasPermission = await _unitOfWork.RolePermissionRepository.AnyAsync(x => x == currentEntity);

                    if (rolePermissionDTO[i].IsSelected && !roleHasPermission)
                    {
                        await _unitOfWork.RolePermissionRepository.Insert(currentEntity);
                        await _unitOfWork.SaveAsync();
                        
                    }
                    else if (!rolePermissionDTO[i].IsSelected && roleHasPermission)
                    {
                        _unitOfWork.RolePermissionRepository.Delete(currentEntity);
                        await _unitOfWork.SaveAsync();
                        
                    }

                    else
                        continue;
                }
                return NoContent();
            }
            return BadRequest(ModelState);
        }

    }
}
