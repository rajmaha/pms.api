using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IAnnouncementService
    {
        Task<bool> DeleteAnnouncement(int id);
        Task<AnnouncementDto> GetAnnouncementById(int id);
        Task<IEnumerable<AnnouncementDto>> GetAnnouncementAll();
        Task<PagedObject<AnnouncementDto>> SearchAnnouncement(SearchAnnouncementModel model);
        Task<AnnouncementDto> SaveAnnouncement(AnnouncementDto announcementDto);
        Task<AnnouncementDto> UpdateAnnouncement(int id, AnnouncementDto announcementDto);
        Task<bool> CheckIfAnnouncementExist(int id, AnnouncementType announcementType);
        Task<IEnumerable<PortfolioClient>> SearchPortfolioAccountByCompany(int companyId);
    }

    public class AnnouncementService : IAnnouncementService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IFiscalYearService _fiscalYearService;
        private readonly GetCurrentApplicationUserId _currentApplicationUserId;

        public AnnouncementService(IUnitOfWork unitOfWork, IFiscalYearService fiscalYearService, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fiscalYearService = fiscalYearService;
            _currentApplicationUserId = new GetCurrentApplicationUserId(httpContextAccessor);
        }

        //get all....
        public async Task<IEnumerable<AnnouncementDto>> GetAnnouncementAll()
        {
            var announcementList = await _unitOfWork.AnnouncementRepository.GetAnnouncementsWithFiscalYearQuery()
                                                                           .ToListAsync();
            return announcementList.Select(a => a.ToAnnouncementDto());
        }

        //check if exists and active SA
        public async Task<bool> CheckIfAnnouncementExist(int id, AnnouncementType announcementType)
            => id != 0
               && await _unitOfWork.AnnouncementRepository.AnyAsync(x => x.Id == id
                                                                         && x.IsActive
                                                                         && x.AnnouncementType == announcementType);

        // get by id
        public async Task<AnnouncementDto> GetAnnouncementById(int id)
            => (await _unitOfWork.AnnouncementRepository.GetAnnouncementsWithFiscalYearQuery()
                                                        .FirstOrDefaultAsync(x => x.Announcement.Id == id)).ToAnnouncementDto();


        //Search....
        public async Task<PagedObject<AnnouncementDto>> SearchAnnouncement(SearchAnnouncementModel model)
        {
            var pagedEntity = await _unitOfWork.AnnouncementRepository.SearchIncludeFiscalYearQuery(model)
                                                                      .PageAsync(model.PageSize, model.PageNumber);

            return new PagedObject<AnnouncementDto>(pagedEntity.Contents.ConvertAll(x => x.ToAnnouncementDto()),
                                                    pagedEntity.TotalPages,
                                                    pagedEntity.CurrentPage);
        }

        //post...
        public async Task<AnnouncementDto> SaveAnnouncement(AnnouncementDto announcementDto)
        {
            var announcement = announcementDto.ToEntity();
            await _unitOfWork.AnnouncementRepository.Insert(announcement);
            announcement.CreatedDate = DateTime.Now;
            announcement.CreatedBy = _currentApplicationUserId.Get();
            announcement.IsActive = true;
            await _unitOfWork.SaveAsync();
            return announcement.ToDto();
        }

        //update....
        public async Task<AnnouncementDto> UpdateAnnouncement(int id, AnnouncementDto announcementDto)
        {
            var announcement = await _unitOfWork.AnnouncementRepository.GetById(id);
            if (announcement == null)
                return null;

            try
            {
                announcement.BonusPercent = announcementDto.BonusPercent;
                announcement.CashDividentPercent = announcementDto.CashDividendPercent;
                announcement.RightSharePercet = announcementDto.RightSharePercent;
                announcement.AnnouncedDate = announcementDto.AnnouncedDate;
                announcement.ChangedDate = DateTime.Now.ToNepalTime();
                announcement.ChangedBy = _currentApplicationUserId.Get();
                _unitOfWork.AnnouncementRepository.Update(announcement);
                await _unitOfWork.SaveAsync();
                return announcement.ToDto();
            }
            catch (Exception ex)
            {

                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        //delete....
        public async Task<bool> DeleteAnnouncement(int id)
        {
            var announcement = await _unitOfWork.AnnouncementRepository.GetById(id);
            if (announcement == null)
                return false;

            announcement.IsActive = false;
            _unitOfWork.AnnouncementRepository.Update(announcement);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<IEnumerable<PortfolioClient>> SearchPortfolioAccountByCompany(int companyId)
        {
            var includes = new[]
            {
                $"{nameof(PortfolioAccountCompany.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioAccountCompany.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}"
            };
            var portfolioAccounts = await _unitOfWork.PortfolioAccountCompanyRepository.SelectWhereInclude(includes,
                p => p.CompanyId == companyId && p.PortfolioAccount.IsActive);

            return portfolioAccounts.Select(x => new PortfolioClient
            {
                PortfolioAccountId = x.PortfolioAccountId,
                PortfolioAccountNumber = x.PortfolioAccount.PortfolioAccountNumber,
                Name = (x.PortfolioAccount.Client.ClientType == ClientType.Individual) ? x.PortfolioAccount.Client.Customer.FullName() : x.PortfolioAccount.Client.Institution.Name
            });
        }

    }
}
