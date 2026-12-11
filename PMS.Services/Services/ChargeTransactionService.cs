using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IChargeTransactionService
    {
        Task<IEnumerable<ExpiredChargeReport>> ExpiredCharge(ExpiredChargeFilter expiredChargeFilter);
        Task<PortfolioTransactionDTO> PostPortfolioCharges(PortfolioTransactionDTO portfolioTransactionDTO);
        Task<DateTime> LastChargePaidDate(int chargeId, int portfolioAccountId);
        Task<DateTime> NextPaymentDate(PortfolioAccountDTO portfolioAccountDTO);
    }
    public class ChargeTransactionService : IChargeTransactionService
    {
        private readonly IPortfolioAccountService _portfolioAccountService;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IFiscalYearService _fiscalYearService;
        private readonly IChargeCalculationService _chargeCalculationService;
        public ChargeTransactionService(IPortfolioAccountService portfolioAccountService, IUnitOfWork unitOfWork, IConfiguration configuration, IFiscalYearService fiscalYearService, IChargeCalculationService chargeCalculationService)
        {
            _portfolioAccountService = portfolioAccountService;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _fiscalYearService = fiscalYearService;
            _chargeCalculationService = chargeCalculationService;
        }

        public async Task<PortfolioTransactionDTO> PostPortfolioCharges(PortfolioTransactionDTO portfolioTransactionDTO)
        {
            portfolioTransactionDTO.TransactionTypeId = int.Parse(_configuration["TransactionTypeIds:PortfolioCharges"]);
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var transactionChargesList = new List<PortfolioTransactionCharge>();
                foreach (var item in portfolioTransactionDTO.PortfolioTransactionChargesDTOs)
                {
                    var lastPaidDate = await LastChargePaidDate(item.ChargeId, portfolioTransactionDTO.PortfolioAccountId);
                    var portfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(portfolioTransactionDTO.PortfolioAccountId);
                    var payUpto = await NextPaymentDate(portfolioAccount.ToDTO());
                    if (lastPaidDate > portfolioTransactionDTO.TransactionDate)
                        throw new Exception("Charge Already Paid");
                    // New Charges

                    var chargeCalculationDto = new ChargeCalculationDto();
                    chargeCalculationDto.AmountForCharge = portfolioAccount.InvestmentAmount;
                    chargeCalculationDto.ChargeFrom = lastPaidDate == portfolioAccount.CommencementDate ? lastPaidDate : lastPaidDate.AddDays(1);
                    chargeCalculationDto.ChargeTo = payUpto;
                    chargeCalculationDto.ClientType = portfolioAccount.PortfolioAccountNumber.Contains("IND")
                        ? Entity.Infrastructure.ClientType.Individual
                        : Entity.Infrastructure.ClientType.Institution;
                    chargeCalculationDto.TransactionTypeId = portfolioTransactionDTO.TransactionTypeId;
                    chargeCalculationDto.ChargeId = item.ChargeId;
                    chargeCalculationDto.PortfolioAccountId = portfolioTransactionDTO.PortfolioAccountId;
                    chargeCalculationDto.PortfolioProductId = portfolioAccount.PortfolioProductId;
                    chargeCalculationDto.AmcRate = portfolioAccount.Amc;
                    var chargeAmount = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());
                    var chargeTransactionDto = new PortfolioTransactionCharge
                    {
                        ChargeRateId = chargeAmount.ChargeRateId,
                        ChargeAmount = chargeAmount.ChargeAmount,
                        Rate=chargeAmount.ChargeRate,
                    };
                    transactionChargesList.Add(chargeTransactionDto);
                    portfolioAccount.AvailableAmount -= chargeCalculationDto.ChargeAmount;
                    _unitOfWork.PortfolioAccountRepository.Update(portfolioAccount);
                    await _unitOfWork.SaveAsync();
                }
                //portfolioTransactionDTO.PortfolioTransactionChargesDTOs = transactionChargesDtoList;
                var entity = portfolioTransactionDTO.ToEntity();
                entity.PortfolioTransactionCharges = transactionChargesList;
                await _unitOfWork.PortfolioTransactionRepository.Insert(entity);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return entity.ToDTO();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }

        public async Task<DateTime> LastChargePaidDate(int chargeId, int portfolioAccountId)
        {
            var portfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(portfolioAccountId);
            var startDate = portfolioAccount.CommencementDate;
            var include = new[] { $"{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}" };
            var payChargeDetails = (await _unitOfWork.PortfolioTransactionChargesRepository.SelectWhereInclude(include, pt => pt.ChargeRate.ChargeId == chargeId)).ToList();

            var nextPaymentDate = await NextPaymentDate(portfolioAccount.ToDTO());//

            var lastPaidDate = nextPaymentDate.AddYears(payChargeDetails.Count - 1);
            if (lastPaidDate < portfolioAccount.CommencementDate)
                lastPaidDate = portfolioAccount.CommencementDate;
            return lastPaidDate;
        }
        public async Task<DateTime> NextPaymentDate(PortfolioAccountDTO portfolioAccountDTO)
        {
            var nextPaymentDate = portfolioAccountDTO.CommencementDate.AddYears(1);
            if (portfolioAccountDTO.ChargeDeductionType == ChargeDeductionType.FiscalYear)
            {
                var fiscalYear = await _fiscalYearService.GetFiscalYear(portfolioAccountDTO.CommencementDate);
                nextPaymentDate = fiscalYear.FirstOrDefault().EndDate;
            }
            return nextPaymentDate;
        }


        public async Task<decimal> AmountForAmcCalculation(ChargeCalculationDto chargeCalculationDto)
        {
            var transactionType = new[] { int.Parse(_configuration["TransactionTypeIds:AdditionalInvestment"]), int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]) };
            var portfolioTransactions = await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] { nameof(CashTransaction), nameof(StockTransaction) }, pt => pt.IsActive && pt.PortfolioAccountId == chargeCalculationDto.PortfolioAccountId && transactionType.Contains(pt.TransactionTypeId));
            var totalAmount = portfolioTransactions.Where(p => p.CashTransaction != null).Select(c => c.CashTransaction).Sum(c => c.Amount);
            totalAmount += portfolioTransactions.Where(p => p.StockTransaction != null).Select(c => c.StockTransaction).Sum(c => c.Amount);
            return totalAmount;
        }


        public async Task<IEnumerable<ExpiredChargeReport>> ExpiredCharge(ExpiredChargeFilter expiredChargeFilter)
        {
            var expiredCharges = await _unitOfWork.PortfolioTransactionChargesRepository.ExpiredChargeReports(expiredChargeFilter).ToListAsync();
            return expiredCharges;
        }

       
    }
}
