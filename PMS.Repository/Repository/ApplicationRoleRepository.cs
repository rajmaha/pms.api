using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using PMS.Data;
using PMS.Entity.Entity;
using PMS.Entity.DTO;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PMS.Repository.Repository
{
    public class ApplicationRoleRepository : Repository<ApplicationRole>, IApplicationRoleRepository
    {
        private readonly PMSContext _context;
        private readonly RoleManager<ApplicationRole> roleManager;

        public ApplicationRoleRepository(PMSContext context,
                                   RoleManager<ApplicationRole> roleManager) : base(context)
        {
            _context = context;
            this.roleManager = roleManager;
        }

      
        async Task<IdentityResult> IApplicationRoleRepository.Delete(ApplicationRole entityToDelete)
        {
            entityToDelete.IsActive = false;
            return await roleManager.UpdateAsync(entityToDelete);
        }

        //Return identity result as well as related Id of entity.
        async Task<(IdentityResult, string)> IApplicationRoleRepository.Insert(ApplicationRole entity)
        {
            var existingRole = await roleManager.FindByNameAsync(entity.Name);

            //if role with targeted name already exist but inactive ie IsActive = false then reactive it -SA
            if (existingRole?.IsActive == false)
            {
                existingRole.IsActive = true;
                return (await roleManager.UpdateAsync(existingRole), existingRole.Id);
            }

            return (await roleManager.CreateAsync(entity), entity.Id);
        }

        async Task<IdentityResult> IApplicationRoleRepository.Update(ApplicationRole entity, string name)
        {
            var oldName = entity.Name;
            entity.Name = name;
            var result = await roleManager.UpdateAsync(entity);
            if (result.Errors.Any(x => x.Code == "DuplicateRoleName"))
            {
                var existingRole = await roleManager.FindByNameAsync(name);

                //if role with targeted name already exist but inactive ie IsActive = false then reactive it
                //and deactivate current role -SA
                if (existingRole?.IsActive == false)
                {
                    existingRole.IsActive = true;
                    entity.IsActive = false;
                    entity.Name = oldName;
                    return await roleManager.UpdateAsync(existingRole);
                }
            }
            return result;
        }

    }
}
