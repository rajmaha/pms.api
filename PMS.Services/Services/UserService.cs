using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.Entity;
using PMS.Entity.DTO;
using PMS.Services.Common;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PMS.Services.Infrastructure;
using Microsoft.AspNetCore.Http;
using PMS.Repository;
using PMS.Entity.Model;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PMS.Entity.DTO.APIResultDto;
using Newtonsoft.Json;
using System.Net.Http;
using PMS.Services.Mapping;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace PMS.Services.Services
{
    public class UserService : IUserService
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly PMSContext _context;
        private readonly JwtGenerator _jwtGenerator;
        private readonly IHttpContextAccessor _accessor;
        private readonly IPmsHelper _pmsHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly HttpClient _httpClient;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAccountingApplicationService _accountingApplicationService;
        private readonly IUpdateHistoryService<ApplicationUser> _updateHistoryService;

        public UserService(UserManager<IdentityUser> userManager,
                                PMSContext context,
                                JwtGenerator jwtGenerator,
                                IHttpContextAccessor accessor,
                                IPmsHelper pmsHelper,
                                IUnitOfWork unitOfWork,
                                IEmailService emailService,
                                HttpClient httpClient,
                                IDeleteHistoryService deleteHistoryService,
                                IUpdateHistoryService<ApplicationUser> updateHistoryService,
                                IConfiguration configuration,
                                IHttpContextAccessor httpContextAccessor,
                                IAccountingApplicationService accountingApplicationService)
        {
            _userManager = userManager;
            _context = context;
            _jwtGenerator = jwtGenerator;
            _accessor = accessor;
            _pmsHelper = pmsHelper;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _httpClient = httpClient;
            _deleteHistoryService = deleteHistoryService;
            _updateHistoryService = updateHistoryService;
            _configuration = configuration;
            this._httpContextAccessor = httpContextAccessor;
            this._accountingApplicationService = accountingApplicationService;
        }
        public async Task<PagedObject<UserDetailsDTO>> GetAllUser(string FullName,string RoleId,int pageNumber, int pageSize)
        {
            try
            {
                return await (from u in _context.ApplicationUsers
                              join x in _context.UserRoles
                              on u.UserId equals x.UserId into temp
                              from ur in temp.DefaultIfEmpty()
                              join y in _context.Roles
                              on ur.RoleId equals y.Id into temp1
                              from r in temp1.DefaultIfEmpty()
                              join s in _context.UserStatus
                              on u.StatusId equals s.Id into temp2
                              from us in temp2.DefaultIfEmpty()
                              where (u.Status.Name != "CLOSED"
                              && (string.IsNullOrWhiteSpace(FullName)|| EF.Functions.Like(u.FullName, $"%{FullName}%"))
                              && (string.IsNullOrWhiteSpace(RoleId) || r.Id==RoleId)
                              )

                              orderby u.CreatedOn descending

                              select new UserDetailsDTO
                              {
                                  UserId = u.Id,
                                  FullName = u.FullName,
                                  LoginName = u.LoginName,
                                  Email = u.Email,
                                  RoleName =r.Name,
                                  Status = us.Name
                              }).PageAsync(pageSize, pageNumber);


            }
            catch (Exception ex)
            {
                throw;
            }

        }


        public async Task<UserDetailsDTO> GetUserByLoginName(string loginName)
        {
            return await _context.ApplicationUsers.Where(a => a.LoginName == loginName)
                          .Select(a => new UserDetailsDTO
                          {
                              FullName = a.FullName,
                              LoginName = a.LoginName,
                              Email = a.Email,
                              ApplicationUserId = a.Id
                          }).FirstOrDefaultAsync();
        }

        public bool CheckUserExists(string username)
        {
            return _context.ApplicationUsers.Any(a => a.LoginName == username);
        }

        public async Task<UserDetailsDTO> GetUserById(string id)
        {
            try
            {
                var check = _context.ApplicationUsers.Where(a => a.UserId == id).Select(u => u.UserId).SingleOrDefault();
                if (check != null)
                {
                    return await (from u in _context.ApplicationUsers
                                  join x in _context.UserRoles
                                  on u.UserId equals x.UserId into temp
                                  from ur in temp.DefaultIfEmpty()
                                  join y in _context.Roles
                                  on ur.RoleId equals y.Id into temp1
                                  from r in temp1.DefaultIfEmpty()
                                  join s in _context.UserStatus
                                  on u.StatusId equals s.Id into temp2
                                  from us in temp2.DefaultIfEmpty()

                                  where u.UserId == id && u.Status.Name != "CLOSED"
                                  select new UserDetailsDTO
                                  {
                                      UserId = u.Id,
                                      FullName = u.FullName,
                                      LoginName = u.LoginName,
                                      Email = u.Email,
                                      RoleName = r.Name,
                                      Status = us.Name
                                  }).FirstOrDefaultAsync();
                }
                else
                {
                    return new UserDetailsDTO
                    {
                        FullName = "No Data Found",
                        LoginName = "No Data Found",

                    };
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<UserRegistrationResult> Register(UserRegistrationDTO model)
        {
            int? refUserId = null;
            var staffStatus = await _context.UserStatus.FindAsync(model.StatusId);
            if (staffStatus == null)
                return UserRegistrationResult.InvalidStaffStatus;
            if (_context.ApplicationUsers.Any(x => EF.Functions.Like(x.LoginName, model.LoginName)))
                return UserRegistrationResult.DuplicateLoginName;

            var outerTransaction = _context.Database.CurrentTransaction;
            var txn = outerTransaction
                             ?? await _context.Database.BeginTransactionAsync();
            try
            {
                // var newStaffLogin = new IdentityUser(model.LoginName);
                IdentityUser newStaffLogin = new IdentityUser()
                {
                    UserName = model.LoginName,
                    Email = model.Email
                };

                var identityResult = await _userManager.CreateAsync(newStaffLogin, model.Password);

                if (!identityResult.Succeeded)
                    throw new Exception(string.Join("][", identityResult.Errors));
                _context.ApplicationUsers.Add(new ApplicationUser
                {
                    FullName = model.FullName??string.Empty,
                    LoginName = model.LoginName,
                    StatusId = model.StatusId,
                    UserId = newStaffLogin.Id,
                    CreatedOn = DateTime.Now.ToNepalTime(),
                    Email = model.Email,
                    RererenceUserId = refUserId
                });

                await _context.SaveChangesAsync();


                if (outerTransaction is null)
                    await txn.CommitAsync();
                return UserRegistrationResult.Success;
            }
            catch(Exception ex)
            {
                if(_context.Database.CurrentTransaction is null)
                    await txn.RollbackAsync();
                
                throw new UserNameOrEmailAlreadyExist(ex.Message);
            }
        }

        public async Task<(string, UserSignInResult)> SignIn(UserLogInDTO signInDTO)
        {
            var user = await _userManager.FindByNameAsync(signInDTO.LoginName);
            var x = _accessor.HttpContext;
            var isLoginValid = await _userManager.CheckPasswordAsync(user, signInDTO.Password);
            var isAccountActive = isLoginValid && await IsAccountActive(user?.Id);
            var token = isLoginValid ? await _jwtGenerator.GenerateJwtTokenAsync(user) : string.Empty;
            return (token, isLoginValid
                            ? isAccountActive
                                ? UserSignInResult.Success
                                : UserSignInResult.AccountInactive
                            : UserSignInResult.LoginInvalid);
        }

        private async Task<bool> IsAccountActive(string userId)
            => await _context.ApplicationUsers.Include(x => x.Status)
                                             .AnyAsync(x => x.UserId == userId
                                                            && EF.Functions.Like(x.Status.Name, "active"));


        public async Task<string> CreateUser(string fullName, string loginName, string email, string role)
        {
            var password = _pmsHelper.GetRandomString(8);

            var registration = new UserRegistrationDTO
            {
                FullName = fullName,
                LoginName = loginName,
                Password = password,
                ConfirmPassword = password,
                Email = email,
                StatusId = 1
            };

            var result = await Register(registration);

            if (result == UserRegistrationResult.Success)
            {
                await _emailService.SendLoginCredentialsEmail(email, loginName, password);
                var user = await _userManager.FindByNameAsync(loginName);
                var identityResult = await _userManager.AddToRoleAsync(user, role);

                if (identityResult.Succeeded && !_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                {
                    var token = await SignIn(new UserLogInDTO { LoginName = loginName, Password = password });

                    if (string.IsNullOrEmpty(token.Item1))
                        throw new Exception("Could not sign in.");

                    if (token.Item2 == UserSignInResult.Success)
                    {

                        return token.Item1;
                    }
                }
            }

            return string.Empty;
        }

        public async Task<ApplicationUser> GetApplicationUser(string userId)
        {
            return await _context.ApplicationUsers.Where(u => u.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task<ModelStateDictionary> ValidateRole(RoleDTO roleDto)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();

            var companyList = (await _unitOfWork.ApplicationRoleRepository.SelectWhere(r => r.Id != roleDto.Id && (r.Name == roleDto.Name))).ToList();

            if (companyList.Count > 0)
            {
                modelState.AddModelError(nameof(Role), "Cant have same Role.");

                return modelState;
            }
            else
            {
                return modelState;
            }
        }

        public async Task<ApplicationUser> SyncUser(ApplicationUser user)
        {
            var dto = new UserApiDto
            {
                email = user.Email,
                UserName = user.LoginName
            };

            var refUserId = await _accountingApplicationService.CreateUser(dto);

            user.RererenceUserId = refUserId;
            _unitOfWork.ApplicationUserRepository.Update(user);
            await _unitOfWork.SaveAsync();

            return user;
        }

        public async Task<bool> DeleteUser(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var user = (_context.ApplicationUsers.Where(x => x.Id == id)).SingleOrDefault();
                user.StatusId = _context.UserStatus.Where(x => x.Name == "CLOSED").Select(x => x.Id).SingleOrDefault();
                _context.ApplicationUsers.Update(user);
                await _deleteHistoryService.InsertDeleteHistory(Entity.Infrastructure.EditDeleteHistoryModules.User, id, deleteRemarks);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<UserEditDto> EditUser(int id, UserEditDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var user = (_context.ApplicationUsers.Where(x => x.Id == id)).SingleOrDefault();
                var OldData = user;
                user.FullName = dto.FullName;
                user.Email = dto.Email;
                user.StatusId = dto.StatusId;
                _context.ApplicationUsers.Update(user);
                var NewData = user;
                await _updateHistoryService.InsertUpdateHistory(Entity.Infrastructure.EditDeleteHistoryModules.User, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return dto;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
