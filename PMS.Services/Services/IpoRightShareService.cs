using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Repository.Interfaces;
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
    public interface IIpoRightShareService
    {
        Task<List<IpoRightShareDto>> Save(AnnouncementDto announcementDto, List<IpoRightShareDto> portfolioAccountApplyQuantityDtos);

        /// <summary>
        /// Get IPO/Right Share list
        /// </summary>
        /// <param name="announcementId">Required to get right share list (to check if account has announcement company's stock).
        /// Not required in case of IPO list</param>
        /// <returns></returns>
        Task<PagedObject<IpoRightShareDto>> GetApplicationList(IpoRightShareFilterModelWithApplicationListAndApproval model, int? announcementId = null);
        Task<int> Apply(List<int> ipoRightShareIds);
        Task<bool> Update(IpoRightShareDto dto);
        Task<bool> Delete(int Id);
        Task<IEnumerable<MeroShareApplicationModel>> MeroshareApplicationList(string stockSymbol);
        Task<IEnumerable<DepositoryParticipantDto>> GetDpList();
        Task<PagedObject<IpoRightShareDto>> GetApprovedApplicationList(IpoRightShareFilterModel model, int? announcementId = null);
        Task<IEnumerable<IpoRightShareDto>> GetIpoRightShare(int portFolioAccountId);
    }

    public class IpoRightShareService : IIpoRightShareService
    {
        private readonly IPortfolioAccountService _portfolioAccountService;
        private readonly IPortfolioTransactionService _transactionService;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IApprovalsGServices _approvalsGServices;
        private readonly GetCurrentApplicationUserId _currentApplicationUserId;

        public IpoRightShareService(IPortfolioAccountService portfolioAccountService,
                                    IPortfolioTransactionService transactionService,
                                    IConfiguration configuration,
                                    IUnitOfWork unitOfWork,
                                    IHttpContextAccessor httpContextAccessor,
                                    IApplicationUserService applicationUserService,
                                    IApprovalsGServices approvalsGServices)
        {
            _portfolioAccountService = portfolioAccountService;
            _transactionService = transactionService;
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _applicationUserService = applicationUserService;
            _approvalsGServices = approvalsGServices;
            _currentApplicationUserId = new GetCurrentApplicationUserId(httpContextAccessor);
        }

        public async Task<PagedObject<IpoRightShareDto>> GetApplicationList(IpoRightShareFilterModelWithApplicationListAndApproval model, int? announcementId = null)
        {
            #region Approvals
            var applicationUser = new ApplicationUser();
            if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                applicationUser = await _applicationUserService.GetApplicationUser();
            var approvalsdata = await _approvalsGServices.GetApprovalDataRoles(MenuName.IPO_RIGHTSHARE_APPLICATION_LIST,
                                                                               model.IsApproved);
            #endregion
            var pagedEntity = await _unitOfWork.IpoRightShareRepository.GetWithApplicationListQuery(model, approvalsdata, announcementId)
                                                                       .PageAsync(model.PageSize, model.PageNumber);

            return new PagedObject<IpoRightShareDto>(pagedEntity.Contents.ConvertAll(irs =>
            {
                irs.Rate = announcementId.HasValue
                            ? decimal.Parse(_configuration["Rates:RightShareRate"])
                            : decimal.Parse(_configuration["Rates:IpoRate"]);
                return irs.ToDto();
            }), pagedEntity.TotalPages, pagedEntity.CurrentPage);
        }

        public async Task<PagedObject<IpoRightShareDto>> GetApprovedApplicationList(IpoRightShareFilterModel model, int? announcementId = null)
        {
            #region Approvals
            var applicationUser = new ApplicationUser();
            if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                applicationUser = await _applicationUserService.GetApplicationUser();
            var approvalsdata = await _approvalsGServices.GetFinalApproveData(MenuName.IPO_RIGHTSHARE_APPLICATION_LIST);
            #endregion
            var pagedEntity = await _unitOfWork.IpoRightShareRepository.GetApprovedListQuery(model, approvalsdata, announcementId)
                                                                       .PageAsync(model.PageSize, model.PageNumber);

            return new PagedObject<IpoRightShareDto>(pagedEntity.Contents.ConvertAll(irs =>
            {
                irs.Rate = announcementId.HasValue
                            ? decimal.Parse(_configuration["Rates:RightShareRate"])
                            : decimal.Parse(_configuration["Rates:IpoRate"]);
                return irs.ToDto();
            }), pagedEntity.TotalPages, pagedEntity.CurrentPage);
        }

        public async Task<IEnumerable<MeroShareApplicationModel>> MeroshareApplicationList(string stockSymbol)
        {
            #region Approvals
            var applicationUser = new ApplicationUser();
            if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                applicationUser = await _applicationUserService.GetApplicationUser();
            var approvalsdata = await _approvalsGServices.GetFinalApproveData(MenuName.IPO_RIGHTSHARE_APPLICATION_LIST);
            #endregion

            return await _unitOfWork.IpoRightShareRepository.MeroshareApplicationList(stockSymbol, approvalsdata).ToListAsync();
        }

        public async Task<List<IpoRightShareDto>> Save(AnnouncementDto announcementDto,
                                                       List<IpoRightShareDto> dto)
        {
            var entityList = dto.ConvertAll(x => new IpoRightShare
            {
                PortfolioAccountId = x.PortfolioAccountId,
                IsApplied = false,
                AnnouncementId = announcementDto.Id,
                Rate = (announcementDto.AnnouncementType == AnnouncementType.IPO)
                            ? decimal.Parse(_configuration["Rates:IpoRate"])
                            : decimal.Parse(_configuration["Rates:RightShareRate"]),
                 AppliedQuantity = x.AppliedQuantity,
                 CreatedDate = DateTime.Now.ToNepalTime(),
                 CreatedBy = _currentApplicationUserId.Get()
            });
            await _unitOfWork.IpoRightShareRepository.AddRange(entityList);
            await _unitOfWork.SaveAsync();
            return entityList.ConvertAll(x => x.ToDto());
        }

        public async Task<int> Apply(List<int> ipoRightShareIds)
        {
            var entityList = await _unitOfWork.IpoRightShareRepository.SelectWhereIncludeWithTracking(Array.Empty<string>(),
                                                                                                      x => ipoRightShareIds.Contains(x.Id));

            entityList.ToList().ForEach(el =>
            {
                el.IsApplied = true;
                el.AppliedDate = DateTime.Now.ToNepalTime();
            });
            return await _unitOfWork.SaveAsync();
        }

        public async Task<bool> Delete(int Id)
        {
            var entity = await _unitOfWork.IpoRightShareRepository.GetById(Id);
            if (entity is null)
                return false;
            _unitOfWork.IpoRightShareRepository.Delete(entity);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<bool> Update(IpoRightShareDto dto)
        {
            var entity = await _unitOfWork.IpoRightShareRepository.GetById(dto.Id);
            if (entity is null || entity.IsApplied)
                return false;

            entity.AppliedQuantity = dto.AppliedQuantity;
            entity.ChangedBy = _currentApplicationUserId.Get();
            entity.ChangedDate = DateTime.Now.ToNepalTime();
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<IEnumerable<DepositoryParticipantDto>> GetDpList()
            => (await _unitOfWork.DepositoryParticipantRepository.GetAll()).Select(x => x.ToDto());

        public async Task<IEnumerable<IpoRightShareDto>> GetIpoRightShare(int portFolioAccountId)
        {
            var IpoDto = await _unitOfWork.IpoRightShareRepository.SelectWhereInclude( new[] {nameof(IpoRightShare.Announcement),
            $"{nameof(IpoRightShare.Announcement)}.{nameof(Announcement.Company)}"}, i => i.IsApplied && i.PortfolioAccountId == portFolioAccountId);

            return IpoDto.Select(i => i.ToDto());
        }

    }
}
