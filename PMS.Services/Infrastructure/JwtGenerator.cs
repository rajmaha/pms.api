using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PMS.Data;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Services.Common;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Infrastructure
{
    public class JwtGenerator
    {
        private readonly IConfiguration _configuration;
        //private readonly ICacheService _cacheService;
        private readonly PMSContext _context;

        public JwtGenerator(IConfiguration configuration,
                            //ICacheService cacheService,
                            PMSContext context)
        {
            _configuration = configuration;
            //_cacheService = cacheService;
            _context = context;
        }
        public async Task<string> GenerateJwtTokenAsync(IdentityUser identityUser)
        {
            var isSuperAdmin = await (from user in _context.Users
                                      join userRole in _context.UserRoles
                                      on user.Id equals userRole.UserId
                                      join role in _context.Roles
                                      on userRole.RoleId equals role.Id
                                      where
                                      user.Id == identityUser.Id
                                      && EF.Functions.Like(role.Name, "Super Admin")
                                      select user.Id).AnyAsync();

            //select all created menu items and task actions for "Super Admin" role
            var rolePermissions = !isSuperAdmin
                                    ? await (from appUser in _context.ApplicationUsers
                                             join user in _context.Users
                                             on appUser.UserId equals user.Id
                                             join userRole in _context.UserRoles
                                             on user.Id equals userRole.UserId
                                             join role in _context.Roles
                                             on userRole.RoleId equals role.Id
                                             join rolePermission in _context.RoleMenuItemTaskActions
                                             on role.Id equals rolePermission.RoleId
                                             where
                                             user.Id == identityUser.Id
                                             && role.IsActive
                                             select new RolePermission
                                             {
                                                 MenuItemCode = rolePermission.MenuItemTaskAction.MenuItem.Code,
                                                 TaskActionCode = rolePermission.MenuItemTaskAction.TaskAction.Code,
                                                 RoleId = role.Id
                                             }).ToListAsync()
                                    : await (from x in _context.MenuItemTaskActions
                                             select new RolePermission
                                             {
                                                 MenuItemCode = x.MenuItem.Code,
                                                 TaskActionCode = x.TaskAction.Code,
                                                 RoleId = "SA"
                                             }).ToListAsync();

            var jti = Guid.NewGuid().ToString();
            var applicationUser = await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.UserId == identityUser.Id);
            var authClaims = new List<Claim>
                {
                    new Claim("ApplicationUserId", $"{applicationUser.Id}"),
                    new Claim(ClaimTypes.NameIdentifier, identityUser.Id),
                    new Claim(JwtRegisteredClaimNames.Jti, jti),
                    new Claim("LoginName", identityUser.UserName),
                    new Claim("RefUserId", (applicationUser.RererenceUserId is null)?string.Empty: applicationUser.RererenceUserId.ToString())
                };

            //add permitted menu items and task actions as claims for later authorization
            foreach (var rolePermission in rolePermissions)
            {
                authClaims.Add(new Claim(rolePermission.MenuItemCode, rolePermission.TaskActionCode));
                if (!authClaims.Any(x => x.Type == rolePermission.MenuItemCode && x.Value == "APPROVE"))
                {
                    authClaims.Add(new Claim(rolePermission.MenuItemCode, "APPROVE"));
                }
            }
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

            var issuedToken = new JwtSecurityTokenHandler().WriteToken(token);
            //if (!await _cacheService.Set(jti, identityUser.Id))
            //    throw new Exception($"Could not insert userId to redis cache. Jti:{jti ?? "NULL"} and user.Id:{identityUser.Id ?? "NULL"} ");
            return issuedToken;
        }
    }
}
