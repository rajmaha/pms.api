using PMS.Entity.DTO.ApprovalDto;
using PMS.Entity.DTO.SearchDto;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IApprovalService
    {
        Task<IEnumerable<ClientKycApprovalDto>> GetClientKycApprovalList(ClientKycSearchDto searchParam);
    }

    public class ApprovalService : IApprovalService
    {
        public ApprovalService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private IUnitOfWork _unitOfWork { get; }

        public async Task<IEnumerable<ClientKycApprovalDto>> GetClientKycApprovalList(ClientKycSearchDto searchDto)
        {

            if (string.IsNullOrEmpty(searchDto.Name))
                searchDto.Name = null;

            if (string.IsNullOrEmpty(searchDto.MobileNumber))
                searchDto.MobileNumber = null;

            if (string.IsNullOrEmpty(searchDto.Email))
                searchDto.Email = null;

            var approvalList = await _unitOfWork.CustomerRepository.SelectWhereQuery(c =>
                    //!c.IsApproved &&
                    ((searchDto.SubmittedDate == null || c.SubmittedDate == searchDto.SubmittedDate)
                    && (
                    (searchDto.Name == null && searchDto.MobileNumber == null && searchDto.Email == null)
                    || c.FirstName.Contains(searchDto.Name) || c.MiddleName.Contains(searchDto.Name) || c.LastName.Contains(searchDto.Name)
                    || c.ContactNo.Contains(searchDto.MobileNumber) || c.Email.Contains(searchDto.Email))))
                .PageAsync(searchDto.PageSize, searchDto.PageNo);

            return approvalList.Contents.Select(c => c.ToApprovalDto());
        }
    }
}
