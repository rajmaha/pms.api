using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PMS.API.PermissionBasedAuthorization;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;

        public RolesController(IUnitOfWork unitOfWork, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        // GET: api/<UserViewsController>
        [HttpGet]
        [AuthorizeAction(MenuName.SETUP_ROLE, TaskName.READ)]
        public async Task<IEnumerable<RoleDTO>> Get()
            => await _unitOfWork.ApplicationRoleRepository.SelectWhereQuery(x => x.IsActive)
                                             .Select(x => new RoleDTO { Id = x.Id, Name = x.Name }).ToListAsync();

        // GET api/<UserViewsController>/5
        [HttpGet("{id}")]
        [AuthorizeAction(MenuName.SETUP_ROLE, TaskName.READ)]
        public async Task<ActionResult> Get(string id)
        {
            var entity = await _unitOfWork.ApplicationRoleRepository.GetById(id);
            return entity?.IsActive == true
                ? Ok(new RoleDTO { Id = entity.Id, Name = entity.Name })
                : NotFound();
        }

        // POST api/<UserViewsController>
        [HttpPost]
        [AuthorizeAction(MenuName.SETUP_ROLE, TaskName.CREATE)]
        public async Task<ActionResult> Post([FromBody] RoleDTO userGroupDTO)
        {
            if (ModelState.IsValid)
            {
                var userGroup = new ApplicationRole
                {
                    Name = userGroupDTO.Name,
                    IsActive = true
                };

                //This condition is checked by framework itself SA.
                var RoleValidationModelState = await _userService.ValidateRole(userGroupDTO);

                //ModelState.Merge(RoleValidationModelState);

                //if (ModelState.IsValid)
                //{
                (var identityResult, var Id) = await _unitOfWork.ApplicationRoleRepository.Insert(userGroup);
                if (identityResult.Succeeded)
                {
                    userGroupDTO.Id = Id;
                    return CreatedAtAction(nameof(Get), new { id = userGroupDTO.Id }, userGroupDTO);
                }
                identityResult.Errors.ToList()
                                     .ForEach(e => ModelState.AddModelError(nameof(RoleDTO.Name), e.Description));
                //}
            }

            return BadRequest(ModelState);
        }

        // PUT api/<UserViewsController>/5
        [HttpPut("{id}")]
        [AuthorizeAction(MenuName.SETUP_ROLE, TaskName.UPDATE)]
        public async Task<IActionResult> Put(string id, [FromBody] RoleDTO userGroupDTO)
        {
            if (ModelState.IsValid)
            {
                if (id != userGroupDTO.Id)
                    return NotFound();
                var entityToEdit = await _unitOfWork.ApplicationRoleRepository.GetById(id);
                if (entityToEdit == null || !entityToEdit.IsActive)
                    return NotFound();

                var RoleValidationModelState = await _userService.ValidateRole(userGroupDTO);

                ModelState.Merge(RoleValidationModelState);

                if (ModelState.IsValid)
                {
                    var identityResult = await _unitOfWork.ApplicationRoleRepository.Update(entityToEdit, userGroupDTO.Name);
                    if (identityResult.Succeeded)
                        return NoContent();
                }
            }

            return BadRequest(ModelState);
        }

        // DELETE api/<UserViewsController>/5
        /// <summary>
        /// Delete existing role. Deleting role removes user-roles mappings for that role.
        /// Show warning in frontend before calling api.
        /// </summary>
        /// <param name="id">id of role to be deleted</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [AuthorizeAction(MenuName.SETUP_ROLE, TaskName.DELETE)]
        public async Task<ActionResult> Delete(string id)
        {
            var userGroup = (await _unitOfWork.ApplicationRoleRepository.SelectWhereIncludeWithTracking(Array.Empty<string>(), x => x.Id == id)).FirstOrDefault();
            if (userGroup == null || !userGroup.IsActive)
                return NotFound();
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _unitOfWork.UserRoleRepository.RemoveUsersFromRole(id);
                await _unitOfWork.UserRoleRepository.RemovePermissionsFromRole(id);
                await _unitOfWork.ApplicationRoleRepository.Delete(userGroup);
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
            return Ok();
        }
    }
}
