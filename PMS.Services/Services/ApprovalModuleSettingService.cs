using PMS.Entity.DTO;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IApprovalModuleSetting
    {
        Task<ApprovalModuleSettingDto> SaveApprovedData(ApprovalModuleSettingDto dto);
    }
    public class ApprovalModuleSettingService : IApprovalModuleSetting
    {
        private IUnitOfWork _unitOfWork;
        public ApprovalModuleSettingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApprovalModuleSettingDto> SaveApprovedData(ApprovalModuleSettingDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                int i = 1;
                foreach (var item in dto.Roles)
                {
                    var approvalmodulesetting = dto.ToEntity();
                    approvalmodulesetting.PriorityLevel = i++;
                    approvalmodulesetting.RoleId = item;
                    await _unitOfWork.ApprovalModuleSettingRepository.Insert(approvalmodulesetting);
                    await _unitOfWork.SaveAsync();
                }
                await _unitOfWork.CommitAsync();
                return dto;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }
    }
}