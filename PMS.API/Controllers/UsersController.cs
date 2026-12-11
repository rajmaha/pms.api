using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PMS.Entity.Entity;
using PMS.Entity.DTO;
using PMS.Repository;
using PMS.Services.Common;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using PMS.Services.Services;
using PMS.Entity.Model;
using PMS.API.PermissionBasedAuthorization;
using Microsoft.AspNetCore.Http;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PMS.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        //private readonly ICacheService _cacheService;
        private IClientKycService _clientService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsersController(IUserService userService,
                               //ICacheService cacheService,
                               IClientKycService clientService,
                               UserManager<IdentityUser> userManager,
                               IApplicationUserService applicationUserService,
                               IEmailService emailService,
                               IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            //_cacheService = cacheService;
            _clientService = clientService;
            _userManager = userManager;
            _applicationUserService = applicationUserService;
            _emailService = emailService;
            this._httpContextAccessor = httpContextAccessor;
        }

        // POST api/<StaffsController>/Register
        /// <summary>
        /// For staff registration
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Register([FromBody] UserRegistrationDTO model)
        {
            if (ModelState.IsValid)
            {
                var registrationResult = await _userService.Register(model);
                if (registrationResult == UserRegistrationResult.InvalidStaffStatus)
                    ModelState.AddModelError(nameof(UserRegistrationDTO.StatusId),
                                             "Please select a valid status.");
                else if (registrationResult == UserRegistrationResult.DuplicateLoginName)
                    ModelState.AddModelError(nameof(UserRegistrationDTO.LoginName),
                                             $"A user with Login Name '{model.LoginName}' is already registered.");
                else if (registrationResult == UserRegistrationResult.Success)
                    return Ok(await _userService.GetUserByLoginName(model.LoginName));
                else
                    return NoContent();
            }
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Login existing staffs
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Login([FromBody] UserLogInDTO logInDTO)
        {
            if (ModelState.IsValid)
            {
                var (token, userSignInResult) = await _userService.SignIn(logInDTO);
                if (userSignInResult == UserSignInResult.Success)
                    return Ok(new { SessionToken = token });
                else if (userSignInResult == UserSignInResult.AccountInactive)
                    ModelState.AddModelError(nameof(UserLogInDTO.LoginName),
                                             "Account has been suspended or closed.");
                else
                {
                    ModelState.AddModelError(nameof(UserLogInDTO.LoginName),
                                             "Invalid Login Name/Password.");
                    ModelState.AddModelError(nameof(UserLogInDTO.Password),
                                             "Invalid Login Name/Password.");
                }
            }
            return BadRequest(ModelState);
        }

        /// <summary>
        /// Logout currently logged in user
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var jwtIdentifier = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            //if (await _cacheService.Remove(jwtIdentifier))
                return Ok();
            //throw new Exception($"Could not remove from redis cache Jti: {jwtIdentifier ?? "NULL"}");
        }


        [HttpGet]
        [Route("{id?}")]
        public async Task<ActionResult> GetUserDetails(string id,string FullName, string RoleId,int pageNumber, int pageSize)
        {
            if (!_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                return Unauthorized();

            if (id == null)
            {
                var userList = await _userService.GetAllUser(FullName, RoleId, pageNumber, pageSize);
                return Ok(userList);
            }
            else
            {
                var user = await _userService.GetUserById(id);
                return Ok(user);
            }
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public async Task<ActionResult> GetKycByUser(string id)
        {
            try
            {
                var client = await _clientService.GetClientKycByUser(id);
                if (client != null)
                {
                    return Ok(client);
                }
                else
                {
                    return NotFound();
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _userManager.GetUserAsync(User);
            if (!await _userManager.CheckPasswordAsync(user, model.CurrentPassword))
            {
                ModelState.AddModelError(nameof(ChangePasswordModel.CurrentPassword), "Old password do not match.");
                return BadRequest(ModelState);
            }
            await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            // Logout user SA
            var jwtIdentifier = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            //if (await _cacheService.Remove(jwtIdentifier))
                return Ok();
            //throw new Exception($"Could not remove from redis cache Jti: {jwtIdentifier ?? "NULL"}");
        }


        //[AuthorizeAction()] //required here only for specific role SA
        [HttpPost]
        public async Task<ActionResult> ChangePasswordByUserId(ChangePasswordByApplicationUserId model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = (await _applicationUserService.GetIdentityUserByApplicationUserId(model.ApplicationUserId)).User;
            await _userManager.RemovePasswordAsync(user);
            await _userManager.AddPasswordAsync(user, model.NewPassword);
            //Logout all users task pending SA
            return Ok();
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> SendPasswordResetLink(string email)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var applicationUser = await _applicationUserService.GetIdentityUserByEmailId(email);
            var user = await _userManager.FindByIdAsync(applicationUser.UserId);
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            //Send token in frontend url query string SA
            var link = $"frontendurlhere.com/?Id={user.Id}&Token={token}";
            if (await _emailService.SendEmail(user.Email, "Nabil PMS: Password Reset Link", link))
                return Ok(new
                {
                    Message = $"An email with password reset link sent successfully to the provided address." +
                              $" Please check your inbox and follow the link."
                });

            ModelState.AddModelError("", "Issue sending email to the provided address. Please try again later.");
            return BadRequest(ModelState);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> ResetPassword(ResetPasswordModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await _userManager.FindByIdAsync(model.Id);
            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
                return Ok();
            else
            {
                result.Errors.ToList().ForEach(x => ModelState.AddModelError(x.Code, x.Description));
                return BadRequest(ModelState);
            }
        }
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> UserDetails(int id, string deleteRemarks)
        {
            var result = await _userService.DeleteUser(id, deleteRemarks);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UserDetails(int id, UserEditDto dto)
        {
            if (id != dto.Id)
                return BadRequest();
            var result = await _userService.EditUser(id, dto);
            return Ok(result);
        }




    }
}
