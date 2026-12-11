using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{

    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationUserService(IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
        {
            _httpContextAccessor = httpContextAccessor;
            _unitOfWork = unitOfWork;
        }

        private IHttpContextAccessor _httpContextAccessor { get; }

        public async Task<ApplicationUser> GetApplicationUser()
        {
            return (await _unitOfWork.ApplicationUserRepository.SelectWhere(u => u.UserId == _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier))).FirstOrDefault();
        }

        public async Task<ApplicationUser> GetIdentityUserByApplicationUserId(int applicationUserId)
        {
            var includes = new[]
            {
                nameof(ApplicationUser.User)
            };
            return (await _unitOfWork.ApplicationUserRepository.SelectWhereIncludeWithTracking(includes, x => x.Id == applicationUserId))
                                                              .FirstOrDefault();
        }

        public async Task<ApplicationUser> GetIdentityUserByEmailId(string email)
        {
            var includes = new[]
            {
                nameof(ApplicationUser.User)
            };
            return (await _unitOfWork.ApplicationUserRepository.SelectWhereIncludeWithTracking(includes, x => x.Email == email))
                                                              .FirstOrDefault();
        }

        public IEnumerable<Claim> GetClaim(string claimType)
        {
            return _httpContextAccessor.HttpContext.User.Claims.Where(c => c.Type == MenuName.CLIENT_MANAGEMENT.ToString());
        }
    }
}
