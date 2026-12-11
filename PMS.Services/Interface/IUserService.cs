using Microsoft.AspNetCore.Mvc.ModelBinding;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using PMS.Services.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMS.Services.Interface
{
    public interface IUserService
    {
        Task<UserRegistrationResult> Register(UserRegistrationDTO model);
        Task<(string, UserSignInResult)> SignIn(UserLogInDTO model);

        Task<UserDetailsDTO> GetUserById(string id);
        Task<PagedObject<UserDetailsDTO>> GetAllUser(string FullName, string RoleId,int pageNumber, int pageSize);
        Task<string> CreateUser(string fullName, string loginName, string email, string role);
        Task<ApplicationUser> GetApplicationUser(string userId);
        Task<UserDetailsDTO> GetUserByLoginName(string loginName);
        Task<ModelStateDictionary> ValidateRole(RoleDTO roleDto);
        Task<bool> DeleteUser(int id, string deleteRemarks);
        Task<UserEditDto> EditUser(int id, UserEditDto dto);
        bool CheckUserExists(string username);
        Task<ApplicationUser> SyncUser(ApplicationUser user);
    }
}
