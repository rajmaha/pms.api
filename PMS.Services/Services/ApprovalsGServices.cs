using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IApprovalsGServices
    {
        ApprovalModuleSetting GetUserRoles(int UserId);
        Task<ModuleApprovalResults> SaveApprovedData(ApprovalsDto approvalSettingsDtos);
        Task<(IEnumerable<int>, int RoleLevel)> GetApprovalDataRoles(MenuName menuName, bool? Approved);
        Task<IEnumerable<int>> GetFinalApproveData(MenuName menuName);
    }
    public class ApprovalsGServices : IApprovalsGServices
    {
        private IUnitOfWork _unitOfWork;
        private PMSContext _context;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly GetCurrentApplicationUserId _currentApplicationUserId;

        public ApprovalsGServices(IUnitOfWork unitOfWork,
                                  PMSContext context,
                                  IApplicationUserService applicationUserService,
                                  IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _applicationUserService = applicationUserService;
            _httpContextAccessor = httpContextAccessor;
            _currentApplicationUserId = new GetCurrentApplicationUserId(httpContextAccessor);
        }
        public async Task<ModuleApprovalResults> SaveApprovedData(ApprovalsDto approvalsDtos)
        {
            try
            {
                var includes = new[] { nameof(Approvals.ApprovalModuleSetting),
                };

                //check module is registered or not
                if (_context.ApprovalModuleSetting.Where(x => x.ModuleCode == approvalsDtos.ModuleCode).FirstOrDefault() == null)
                    return ModuleApprovalResults.ModuleNotRegisterd;

                //Get RoleId based on UserId
                var usersId = _currentApplicationUserId.Get();
                var Roles = GetUserRoles(usersId ?? 0);
                if (Roles == null)
                {
                    return ModuleApprovalResults.InvalidUserApproval;
                }
                if (Roles.PriorityLevel == 1)
                {
                    foreach (var item in approvalsDtos.IndIds)
                    {
                        var result = (await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x => x.ApprovalModuleSetting.ModuleCode == approvalsDtos.ModuleCode && x.ApprovalModuleSetting.PriorityLevel == Roles.PriorityLevel && x.IndId == item)).SingleOrDefault();

                        if (result != null)
                        {
                            //already approved
                            return ModuleApprovalResults.AlreadyApproved;
                        }
                        else
                        {
                            //save approved 
                            var approvals = approvalsDtos.ToEntity();
                            approvals.IndId = item;
                            approvals.ApprovalModuleSettingId = (_context.ApprovalModuleSetting.Where(x => x.ModuleCode == approvalsDtos.ModuleCode && x.RoleId == Roles.RoleId)).Select(x => x.Id).FirstOrDefault();
                            approvals.ApprovedDate = DateTime.Now;
                            approvals.ApprovedBy = usersId ?? 0;
                            await _unitOfWork.ApprovalsRepository.Insert(approvals);
                            await _unitOfWork.SaveAsync();
                        }
                    }
                }
                else
                {
                    foreach (var item in approvalsDtos.IndIds)
                    {

                        var checkAlreadyApproved = (await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x => x.ApprovalModuleSetting.ModuleCode == approvalsDtos.ModuleCode
                        && x.ApprovalModuleSetting.PriorityLevel == Roles.PriorityLevel
                        && x.IndId == item)).SingleOrDefault();
                        if (checkAlreadyApproved != null)
                        {
                            //already approved
                            return ModuleApprovalResults.AlreadyApproved;
                        }

                        //checking approval pending
                        var result = (await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x => x.ApprovalModuleSetting.ModuleCode == approvalsDtos.ModuleCode
                        && x.ApprovalModuleSetting.PriorityLevel == Roles.PriorityLevel - 1
                        && x.IndId == item)).SingleOrDefault();

                        if (result != null)
                        {
                            //save approved 
                            var approvals = approvalsDtos.ToEntity();
                            approvals.IndId = item;
                            approvals.ApprovalModuleSettingId = (_context.ApprovalModuleSetting.Where(x => x.ModuleCode == approvalsDtos.ModuleCode && x.RoleId == Roles.RoleId)).Select(x => x.Id).FirstOrDefault();
                            approvals.ApprovedDate = DateTime.Now;
                            approvals.ApprovedBy = usersId ?? 0;
                            await _unitOfWork.ApprovalsRepository.Insert(approvals);
                            await _unitOfWork.SaveAsync();
                        }
                        else
                        {
                            //error message cannot approval another must approve first
                            return ModuleApprovalResults.ApprovalPending;
                        }
                    }
                }

                return ModuleApprovalResults.OK;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<(IEnumerable<int>, int RoleLevel)> GetApprovalDataRoles(MenuName menuName, bool? Approved)
        {
            var ModuleCode = menuName.ToString();
            var includes = new[] { nameof(Approvals.ApprovalModuleSetting),
                };


            //throwing error message if moduleis not registered
            if (_context.ApprovalModuleSetting.Where(x => x.ModuleCode == ModuleCode).FirstOrDefault() == null)
                throw new Exception("Module Not Registered in ApprovalModuleSettings.Add Module!!");

            //Get RoleId based on UserId
            var usersId = _currentApplicationUserId.Get();

            var Roles = GetUserRoles(usersId ?? 0);
            IEnumerable<int> result = null;
            if (Roles != null)
            {
                //listing based on RoleLevel i.e roleId
                if (Approved == true)
                {
                    result = (await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x => x.ApprovalModuleSetting.ModuleCode == ModuleCode && x.ApprovalModuleSetting.PriorityLevel == Roles.PriorityLevel)).Select(x => x.IndId);

                }
                //UnApproved Data
                else
                {
                    if (Roles.PriorityLevel == 1)
                    {
                        result = (await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x => x.ApprovalModuleSetting.ModuleCode == ModuleCode && x.ApprovalModuleSetting.PriorityLevel == Roles.PriorityLevel)).Select(x => x.IndId);
                    }
                    else
                    {

                        //get indi module id of current level
                        var idcheck = (await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x => x.ApprovalModuleSetting.ModuleCode == ModuleCode && x.ApprovalModuleSetting.PriorityLevel == Roles.PriorityLevel)).Select(x => x.IndId).ToList();

                        //get indi id which level - 1 of & id not in idcheck
                        result = (await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x => x.ApprovalModuleSetting.ModuleCode == ModuleCode && x.ApprovalModuleSetting.PriorityLevel == Roles.PriorityLevel - 1 && !idcheck.Contains(x.IndId))).Select(x => x.IndId);

                    }
                }
            }
            //other users who don't have any approvals
            else
            {
                var Users = (await _unitOfWork.ApprovalModuleSettingRepository.SelectWhereInclude(new string[] { nameof(ApprovalModuleSetting.Approval) }, x => x.ModuleCode == ModuleCode && x.PriorityLevel == (_context.ApprovalModuleSetting.Where(x => x.ModuleCode == ModuleCode).Select(x => x.PriorityLevel)).Max())).SingleOrDefault();
                return ((await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x =>
                x.ApprovalModuleSetting.ModuleCode == ModuleCode
                && x.ApprovalModuleSetting.PriorityLevel == Users.PriorityLevel
                )).Select(x => x.IndId), 0);

            }
            return (result, Roles.PriorityLevel);
        }
        public ApprovalModuleSetting GetUserRoles(int UserId)
        {
            //Get RoleId based on UserId
            var approvalModule = (from a in _context.UserRoles
                                  join b in _context.ApplicationUsers on a.UserId equals b.UserId
                                  join c in _context.ApprovalModuleSetting on a.RoleId equals c.RoleId
                                  where b.Id == UserId
                                  select c).FirstOrDefault();
            return approvalModule;
        }

        public async Task<IEnumerable<int>> GetFinalApproveData(MenuName menuName)
        {
            var ModuleCode = menuName.ToString();
            var includes = new[] { nameof(Approvals.ApprovalModuleSetting),
                };

            //throwing error message if moduleis not registered
            if (_context.ApprovalModuleSetting.Where(x => x.ModuleCode == ModuleCode).FirstOrDefault() == null)
                throw new Exception("Module Not Registered in ApprovalModuleSettings.Add Module!!");

            var Users = (await _unitOfWork.ApprovalModuleSettingRepository.SelectWhereInclude(new string[] { nameof(ApprovalModuleSetting.Approval) }, x => x.ModuleCode == ModuleCode && x.PriorityLevel == (_context.ApprovalModuleSetting.Where(x => x.ModuleCode == ModuleCode).Select(x => x.PriorityLevel)).Max())).SingleOrDefault();
            return ((await _unitOfWork.ApprovalsRepository.SelectWhereInclude(includes, x =>
               x.ApprovalModuleSetting.ModuleCode == ModuleCode
               && x.ApprovalModuleSetting.PriorityLevel == Users.PriorityLevel
               )).Select(x => x.IndId));

        }
    }
}