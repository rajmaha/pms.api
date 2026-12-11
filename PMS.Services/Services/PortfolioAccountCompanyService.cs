using Microsoft.EntityFrameworkCore;
using PMS.Data.Migrations;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Repository.Interfaces;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IPortfolioAccountCompanyService
    {
        Task<IEnumerable<PayableDto>> GetPayableDetails(int portfolioAccountId);
        Task<PortfolioValuationSummary> GetSummaryValuation(int portfolioAccountId);
        Task<IEnumerable<ReceivableDto>> GetReceivableDetails(int portfolioAccountId);
        Task<PortfolioAccountDetailDto> GetByPortfolioAccountIdAsync(int Id);
    }

    public class PortfolioAccountCompanyService : IPortfolioAccountCompanyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIpoRightShareService _ipoRightShareService;
        private readonly IBillService _billService;
        private readonly IVoucherService _voucherService;

        public PortfolioAccountCompanyService(IUnitOfWork unitOfWork,
            IIpoRightShareService ipoRightShareService,
            IBillService billService,
            IVoucherService voucherService)
        {
            _unitOfWork = unitOfWork;
            _ipoRightShareService = ipoRightShareService;
            this._billService = billService;
            this._voucherService = voucherService;
        }
        public async Task<PortfolioAccountDetailDto> GetByPortfolioAccountIdAsync(int Id)
        {
            var portfolioAccount = (await _unitOfWork.PortfolioAccountRepository.SelectWhereInclude(new[] {
                nameof(PortfolioAccount.PortfolioAccountCompanies),
                $"{nameof(PortfolioAccount.PortfolioAccountCompanies)}.{nameof(PortfolioAccountCompany.Company)}",
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                nameof(PortfolioAccount.AccountHead)
            }, x => x.Id == Id && (x.PortfolioAccountCompanies.Count==0 || x.PortfolioAccountCompanies.Any(c => c.Quantity > 0))))  .FirstOrDefault();

            return await portfolioAccount.ToPortfolioAccountDetailDto().IncludeMarketValueCalculationsAsync();
        }


        public async Task<IEnumerable<PayableDto>> GetPayableDetails(int portfolioAccountId)
        {
            var scripts = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] {
            nameof(PortfolioTransaction.StockTransaction),
            $"{nameof(PortfolioTransaction.TransactionType)}",
             $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
               $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Broker)}",
             $"{nameof(PortfolioTransaction.CashTransaction)}",
            }, p => p.PortfolioAccountId == portfolioAccountId && p.ReferenceNumber == null && p.TransactionType.TransactionNature == TransactionNature.Payable));
            return scripts.Select(p => p.ToPayableDto());
        }

        public async Task<IEnumerable<ReceivableDto>> GetReceivableDetails(int portfolioAccountId)
        {
            var scripts = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] {
            nameof(PortfolioTransaction.StockTransaction),
            $"{nameof(PortfolioTransaction.TransactionType)}",
             $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
             $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Broker)}",
               $"{nameof(PortfolioTransaction.CashTransaction)}",
            }, p => p.PortfolioAccountId == portfolioAccountId && p.ReferenceNumber == null && p.TransactionType.TransactionNature == TransactionNature.Receivable));
            return scripts.Select(p => p.ToReceivableDto());
        }

        public async Task<IEnumerable<PayableDto>> GetUnbilledPayableDetails(int portfolioAccountId)
        {
            var scripts = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] {
            nameof(PortfolioTransaction.StockTransaction),
            $"{nameof(PortfolioTransaction.TransactionType)}",
             $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
               $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Broker)}",
             $"{nameof(PortfolioTransaction.CashTransaction)}",
            }, p => p.PortfolioAccountId == portfolioAccountId && p.BillId == null && p.TransactionType.TransactionNature == TransactionNature.Payable));

            var payables = scripts.Select(p => p.ToPayableDto());

            //var stockPayables = scripts.Where(p => p.StockTransaction != null)
            //    .GroupBy(p => new { p.StockTransaction.BrokerId, p.TransactionTypeId })
            //    .Select(g => new PayableDto
            //    {
            //        BrokerName = g.Key.BrokerId.
            //    });

            var stockPayables = payables.Where(p => !string.IsNullOrEmpty(p.BrokerNo)).GroupBy(p => new { p.BrokerNo, p.TransactionType }).Select(g => new PayableDto
            {
                BrokerNo = g.Key.BrokerNo,
                //BrokerName = g.GetEnumerator().Current.BrokerName,
                Amount = g.Sum(p => p.Amount),
                TransactionType = g.Key.TransactionType,
            });

            var otherPayables = scripts.Where(p => p.CashTransaction != null).Select(p => p.ToPayableDto()).ToList();

            return stockPayables.Concat(otherPayables);
        }

        public async Task<IEnumerable<ReceivableDto>> GetUnbilledReceivableDetails(int portfolioAccountId)
        {
            var scripts = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] {
            nameof(PortfolioTransaction.StockTransaction),
            $"{nameof(PortfolioTransaction.TransactionType)}",
             $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
             $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Broker)}",
               $"{nameof(PortfolioTransaction.CashTransaction)}",
            }, p => p.PortfolioAccountId == portfolioAccountId && p.BillId == null && p.TransactionType.TransactionNature == TransactionNature.Receivable));
            return scripts.Select(p => p.ToReceivableDto());
        }


        public async Task<PortfolioValuationSummary> GetSummaryValuation(int portfolioAccountId)
        {
            var billDetails = (await _billService.Filter(new BillFilterModel
            {
                PortfolioAccountId = portfolioAccountId,
                PageSize = int.MaxValue
            })).Contents;

            var payable = billDetails.Where(b => b.BuySell == "Purchased" && b.RemainingAmount > 0).ToList();
            var receivable = billDetails.Where(b => b.BuySell == "Sales" && b.RemainingAmount > 0).ToList();

            var unbilledPayables = (await GetUnbilledPayableDetails(portfolioAccountId)).Select(p => p.ToBillDto());

            var unbilledReceivables = (await GetUnbilledReceivableDetails(portfolioAccountId)).Select(r => r.ToBillDto()).ToList();

            payable = payable.Concat(unbilledPayables).ToList();
            receivable = receivable.Concat(unbilledReceivables).ToList();

            var portfolioAccountDetail = await GetByPortfolioAccountIdAsync(portfolioAccountId);
            var AccountHead= (await _unitOfWork.AccountHeadRepository.SelectWhere(ah => ah.PortfolioAccountId == portfolioAccountId)).FirstOrDefault();
            
            
            var voucherDetails = (AccountHead is null)?null :  await _voucherService.GetJournalVoucher(AccountHead.Id);

            var portfolioSummary = new PortfolioValuationSummary()
            {
                PortfolioAccountCompanyDto = portfolioAccountDetail,
                PayableDtos = payable,
                ReceivableDtos = receivable,
                HoldAmountDtos = (await _ipoRightShareService.GetIpoRightShare(portfolioAccountId)).Select(i => i.ToHoldDto()),
                LedgerBalance = (voucherDetails == null) ? 0 : voucherDetails.Sum(v => v.CrAmount) - voucherDetails.Sum(v => v.DrAmount)
            };
            return portfolioSummary;
        }

    }
}
