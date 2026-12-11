using Microsoft.AspNetCore.Http;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IMeroShareDetailService
    {
        Task<bool> Delete(int Id);
        Task<PagedObject<MeroShareDetailDto>> Filter(MeroShareDetailFilterModel model);
        Task<MeroShareDetailDto> GetById(int Id);
        Task<MeroShareDetailDto> Insert(MeroShareDetailDto dto);
        Task<bool> Update(MeroShareDetailDto dto);
    }

    public class MeroShareDetailService : IMeroShareDetailService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly GetCurrentApplicationUserId _currentApplicationUserId;

        public MeroShareDetailService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _currentApplicationUserId = new GetCurrentApplicationUserId(_httpContextAccessor);
        }
        public async Task<PagedObject<MeroShareDetailDto>> Filter(MeroShareDetailFilterModel model)
        {
            #region Approvals missing
            #endregion

            var includes = new[] 
            {
                $"{nameof(MeroShareDetail.Client)}.{nameof(Client.Customer)}",
                $"{nameof(MeroShareDetail.Client)}.{nameof(Client.Institution)}",
                $"{nameof(MeroShareDetail.Client)}.{nameof(Client.FormStatus)}",
                $"{nameof(MeroShareDetail.DepositoryParticipant)}"
            };

            Expression<Func<MeroShareDetail, bool>> expression = x => (!model.DepositoryParticipantId.HasValue
                                                                       || x.DepositoryParticipantId == model.DepositoryParticipantId)
                                                                      && (!model.ClientId.HasValue
                                                                          || x.ClientId == model.ClientId);

            var pagedEntity = await _unitOfWork.MeroShareDetailRepository.SelectWhereIncludeQuery(includes, expression)
                                                                         .OrderByDescending(x => x.Id)
                                                                         .PageAsync(model.PageSize, model.PageNumber);
            
            return new PagedObject<MeroShareDetailDto>(pagedEntity.Contents.ConvertAll(x => x.ToDto()),
                                                       pagedEntity.TotalPages,
                                                       pagedEntity.CurrentPage);
        }

        public async Task<MeroShareDetailDto> GetById(int Id)
        {
            var includes = new[] 
            {
                $"{nameof(MeroShareDetail.DepositoryParticipant)}",
                $"{nameof(MeroShareDetail.Client)}.{nameof(Client.Customer)}",
                $"{nameof(MeroShareDetail.Client)}.{nameof(Client.FormStatus)}",
                $"{nameof(MeroShareDetail.Client)}.{nameof(Client.Institution)}"
            };

            Expression<Func<MeroShareDetail, bool>> expression = x => x.Id == Id;
            return (await _unitOfWork.MeroShareDetailRepository.SelectWhereInclude(includes, expression)).FirstOrDefault().ToDto();
        }

        public async Task<MeroShareDetailDto> Insert(MeroShareDetailDto dto)
        {
            var entity = dto.ToEntity();
            entity.CreatedDate = DateTime.Now.ToNepalTime();
            entity.CreatedBy = _currentApplicationUserId.Get();
            await _unitOfWork.MeroShareDetailRepository.Insert(entity);
            await _unitOfWork.SaveAsync();
            return await GetById(entity.Id);
        }

        public async Task<bool> Delete(int Id)
        {
            var entity = await _unitOfWork.MeroShareDetailRepository.GetById(Id);
            if (entity is null)
                return false;
            _unitOfWork.MeroShareDetailRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<bool> Update(MeroShareDetailDto dto)
        {
            var entity = await _unitOfWork.MeroShareDetailRepository.GetById(dto.Id);
            if (entity is null)
                return false;
            //change to unapproved
            entity.Password = dto.Password;
            entity.TransactionPin = dto.TransactionPin;
            entity.ChangedDate = DateTime.Now.ToNepalTime();
            entity.CasbaRegistrationNumber = dto.CasbaRegistrationNumber;
            entity.DepositoryParticipantId = dto.DepositoryParticipantId;
            entity.ChangedBy = _currentApplicationUserId.Get();
            entity.ChangedDate = DateTime.Now.ToNepalTime();
            await _unitOfWork.SaveAsync();
            return true;
        }
    }
}
