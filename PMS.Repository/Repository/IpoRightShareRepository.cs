using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
    public class IpoRightShareRepository : Repository<IpoRightShare>, IIpoRightShareRepository
    {
        private readonly PMSContext _context;

        public IpoRightShareRepository(PMSContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<IpoRightShare> GetWithApplicationListQuery(IpoRightShareFilterModelWithApplicationListAndApproval model,
                                                                     (IEnumerable<int>, int roleLevel) approvalsdata,
                                                                     int? announcementId = null)
        {
            var result = from portfolioAccount in _context.PortfolioAccounts.Include(pa => pa.Client).ThenInclude(c => c.Institution)
                                                                            .Include(x => x.Client).ThenInclude(c => c.Customer)
                         //join client in _context.Client
                         //on new
                         //{
                         //    Id = portfolioAccount.Customer != null
                         //       ? portfolioAccount.Customer.ClientId.Value
                         //       : portfolioAccount.Institution.ClientId
                         //}
                         //equals new
                         //{
                         //    client.Id
                         //}
                         join irs in _context.IpoRightShare
                         on portfolioAccount.Id equals irs.PortfolioAccountId into temp1
                         from ipoRightShare in temp1.DefaultIfEmpty()
                         join xAnnouncement in _context.Announcement
                         on ipoRightShare.AnnouncementId equals xAnnouncement.Id into temp2
                         from announcement in temp2.DefaultIfEmpty()
                         join xPortfolioAccountCompany in _context.PortfolioAccountCompanies
                         on announcement.CompanyId equals xPortfolioAccountCompany.CompanyId into temp3
                         from portfolioAccountCompany in temp3.DefaultIfEmpty()
                         join xMeroShareDetail in _context.MeroShareDetail.Include(x => x.DepositoryParticipant)
                         on portfolioAccount.ClientId equals xMeroShareDetail.ClientId into temp4
                         from meroShareDetail in temp4.DefaultIfEmpty()
                         where
                            (!model.CashBalanceLimit.HasValue
                             || (portfolioAccount.AvailableAmount - portfolioAccount.Payable) >= model.CashBalanceLimit)
                            && (!model.ClientId.HasValue || portfolioAccount.ClientId == model.ClientId)
                            && ((model.IsApplicationList && ipoRightShare == null)
                                || (!model.IsApplicationList
                                    && ipoRightShare != null
                                    && (!model.IsApplied.HasValue || ipoRightShare.IsApplied == model.IsApplied.Value)
                                    && (!announcementId.HasValue || ipoRightShare.AnnouncementId == announcementId)
                                    && (announcement.AnnouncementType != AnnouncementType.RightShare
                                        || (portfolioAccountCompany != null && portfolioAccountCompany.Quantity > 0))))
                            && (!model.IsApproved.HasValue
                                || (!model.IsApproved.Value
                                      ? (approvalsdata.roleLevel == 1 || approvalsdata.roleLevel == 0)
                                          ? !approvalsdata.Item1.Contains(ipoRightShare.Id)
                                          : approvalsdata.Item1.Contains(ipoRightShare.Id)
                                      : approvalsdata.Item1.Contains(ipoRightShare.Id)))
                           && (!model.HasMeroshareCredentials.HasValue
                               || (model.HasMeroshareCredentials.Value && meroShareDetail != null)
                               || (!model.HasMeroshareCredentials.Value && meroShareDetail == null))
                         select (new IpoRightShare
                         {
                             Id = ipoRightShare != null ? ipoRightShare.Id : 0,
                             PortfolioAccountId = portfolioAccount.Id,
                             PortfolioAccount = portfolioAccount,
                             AppliedQuantity = ipoRightShare != null
                                                ? ipoRightShare.AppliedQuantity
                                                : 0,
                             Rate = ipoRightShare != null
                                      ? ipoRightShare.Rate
                                      : 0,
                             CreatedDate = ipoRightShare != null
                                              ? ipoRightShare.CreatedDate
                                              : DateTime.MinValue,
                             IsApplied = ipoRightShare != null && ipoRightShare.IsApplied,
                             HasMeroShareCredentials = meroShareDetail != null
                         });
            return result;
        }

        public IQueryable<IpoRightShare> GetApprovedListQuery(IpoRightShareFilterModel model,
                                                                     IEnumerable<int> approvalsdata,
                                                                     int? announcementId = null)
        {
            var result = from portfolioAccount in _context.PortfolioAccounts.Include(pa => pa.Client).ThenInclude(c => c.Institution)
                                                                            .Include(x => x.Client).ThenInclude(c => c.Customer)
                         join ipoRightShare in _context.IpoRightShare
                         on portfolioAccount.Id equals ipoRightShare.PortfolioAccountId
                         join announcement in _context.Announcement
                         on ipoRightShare.AnnouncementId equals announcement.Id
                         join xPortfolioAccountCompany in _context.PortfolioAccountCompanies
                         on announcement.CompanyId equals xPortfolioAccountCompany.CompanyId into temp3
                         from portfolioAccountCompany in temp3.DefaultIfEmpty()
                         join xMeroShareDetail in _context.MeroShareDetail.Include(x => x.DepositoryParticipant)
                         on portfolioAccount.ClientId equals xMeroShareDetail.ClientId into temp4
                         from meroShareDetail in temp4.DefaultIfEmpty()
                         where
                            (!model.CashBalanceLimit.HasValue
                             || (portfolioAccount.AvailableAmount - portfolioAccount.Payable) >= model.CashBalanceLimit)
                            && (!model.ClientId.HasValue || portfolioAccount.ClientId == model.ClientId)
                            && (!announcementId.HasValue || ipoRightShare.AnnouncementId == announcementId)
                            && (!model.IsApplied.HasValue || ipoRightShare.IsApplied == model.IsApplied)
                            && (announcement.AnnouncementType != AnnouncementType.RightShare
                                || (portfolioAccountCompany != null && portfolioAccountCompany.Quantity > 0))
                            && approvalsdata.Contains(ipoRightShare.Id)
                         select (new IpoRightShare
                         {
                             Id = ipoRightShare.Id,
                             PortfolioAccountId = portfolioAccount.Id,
                             PortfolioAccount = portfolioAccount,
                             AppliedQuantity = ipoRightShare.AppliedQuantity,
                             Rate = ipoRightShare.Rate,
                             CreatedDate = ipoRightShare.CreatedDate,
                             IsApplied = ipoRightShare.IsApplied
                         });
            return result;
        }

        public IQueryable<MeroShareApplicationModel> MeroshareApplicationList(string stockSymbol, IEnumerable<int> approvalsdata)
        {
            var result = from ipoRightShare in _context.IpoRightShare.Where(x => !x.IsApplied)
                   join announcement in _context.Announcement
                   on ipoRightShare.AnnouncementId equals announcement.Id
                   join company in _context.Company
                   on announcement.CompanyId equals company.Id
                   join portfolioAccount in _context.PortfolioAccounts
                   on ipoRightShare.PortfolioAccountId equals portfolioAccount.Id
                   join client in _context.Client.Include(c => c.Customer).Include(c => c.Institution)
                   on portfolioAccount.ClientId equals client.Id //into temp1
                         //from institution in temp2.DefaultIfEmpty()
                         //join client in _context.Client
                         //on new
                         //{
                         //    Id = customer != null
                         //       ? customer.ClientId.Value
                         //       : institution.ClientId
                         //}
                         //equals new
                         //{
                         //    client.Id
                         //}
                         join meroShareDetail in _context.MeroShareDetail.Include(x => x.DepositoryParticipant)
                   on client.Id equals meroShareDetail.ClientId

                   where
                        (string.IsNullOrWhiteSpace(stockSymbol) || EF.Functions.Like(company.StockSymbol, stockSymbol))
                        //&& ((customer != null && customer.DematNumber != null)
                        //    || institution.DematNumber != null)
                        && approvalsdata.Contains(ipoRightShare.Id)

                         select new MeroShareApplicationModel
                   {
                       IpoRightShareId = ipoRightShare.Id,
                       MeroshareDpId = meroShareDetail.DepositoryParticipant.Code,
                       DematNumber = client.Customer != null ? client.Customer.DematNumber : client.Institution.DematNumber,
                       Password = meroShareDetail.Password,
                       CasbaRegistrationNumber = meroShareDetail.CasbaRegistrationNumber,
                       TransactionPin = meroShareDetail.TransactionPin,
                       StockSymbol = company.StockSymbol,
                       AppliedQuantity = ipoRightShare.AppliedQuantity
                   };
            return result;
        }
    }
}
