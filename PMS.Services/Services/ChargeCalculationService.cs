using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Mapping;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IChargeCalculationService
    {
        Task<ChargeCalculationDto> ChargeCalculation(ChargeCalculationDto chargeCalculationDto);
        Task<IEnumerable<ChargeCalculationDto>> AmcWithSeboCommission(ChargeCalculationDto chargeCalculationDto);
        Task<DateTime> LastChargePaidDate(int chargeId, int portfolioAccountId);
        Task<PortfolioTransactionDTO> PostPortfolioCharges(PortfolioTransactionDTO portfolioTransactionDTO);
        Task<DateTime> NextPaymentDate(PortfolioAccountDTO portfolioAccountDTO);
        Task<List<ChargeCalculationDto>> ChargeCalculationBulk(ChargeCalculationDto chargeCalculationDto);
    }
    public class ChargeCalculationService : IChargeCalculationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IFiscalYearService _fiscalYearService;
        public ChargeCalculationService(IUnitOfWork unitOfWork, IConfiguration configuration, IFiscalYearService fiscalYearService)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _fiscalYearService = fiscalYearService;
        }



        public async Task<ChargeCalculationDto> ChargeCalculation(ChargeCalculationDto chargeCalculationDto)
        {
            if (int.Parse(_configuration["ChargeIds:Amc"]) == chargeCalculationDto.ChargeId)
            {
                await AmcCalculation(chargeCalculationDto);
            }

            var chargeRateDetails = (await _unitOfWork.PortfolioTransactionChargesRepository.GetChargeRateDetail(chargeCalculationDto).ToListAsync()).FirstOrDefault();
            chargeCalculationDto.ExpirationDate = null;
            if (int.Parse(_configuration["ChargeIds:Amc"]) == chargeCalculationDto.ChargeId)
            {
                chargeRateDetails.ChargeRate = Convert.ToDecimal(chargeCalculationDto.AmcRate);
                chargeCalculationDto.ExpirationDate = chargeCalculationDto.ChargeTo;
            }
            chargeCalculationDto.TotalAmount = chargeCalculationDto.AmountForCharge;

            if (chargeRateDetails is null)
                return chargeCalculationDto;
            else
            {
                var charge = await _unitOfWork.ChargeRepository.GetById(chargeRateDetails.ChargeId);
                var chargeType = charge.ChargeType;
                chargeCalculationDto.ChargeType = charge.ChargeType;
                var proRata = charge.ProRata;
                decimal dateDifference = Convert.ToDecimal((chargeCalculationDto.ChargeTo - chargeCalculationDto.ChargeFrom).TotalDays);
                chargeCalculationDto.ChargeRateId = chargeRateDetails.ChargeId;
                chargeCalculationDto.ChargeName = chargeRateDetails.ChargeName;
                if (chargeType == ChargeType.Flat)
                    chargeCalculationDto.ChargeAmount = chargeRateDetails.ChargeRate;
                else
                    chargeCalculationDto.ChargeAmount = (proRata ? (((chargeCalculationDto.AmountForCharge * chargeRateDetails.ChargeRate) / 36500) * dateDifference) : (chargeCalculationDto.AmountForCharge * chargeRateDetails.ChargeRate) / 100);
                decimal.Round(chargeCalculationDto.ChargeAmount, 2);
                chargeCalculationDto.ChargeRateId = chargeRateDetails.ChargeRateId;
                chargeCalculationDto.ChargeRate = chargeRateDetails.ChargeRate;
                chargeCalculationDto.ChargeName = chargeRateDetails.ChargeName;
                return chargeCalculationDto;
            }
        }

        public async Task<IEnumerable<ChargeCalculationDto>> AmcWithSeboCommission(ChargeCalculationDto chargeCalculationDto)
        {
            var chargeCalculation = new List<ChargeCalculationDto>();
            chargeCalculation.Add(await ChargeCalculation(chargeCalculationDto.ToNewObject()));
            chargeCalculationDto.AmountForCharge = chargeCalculation.FirstOrDefault().ChargeAmount;
            var SeboCommission = int.Parse(_configuration["ChargeIds:SeboCommission"]);
            chargeCalculationDto.ChargeId = SeboCommission;
            chargeCalculation.Add(await ChargeCalculation(chargeCalculationDto.ToNewObject()));
            return chargeCalculation;
        }

        public async Task<ChargeCalculationDto> AmcCalculation(ChargeCalculationDto chargeCalculationDto)
        {
            chargeCalculationDto.TotalAmount = await AmountForAmcCalculation(chargeCalculationDto);
            return chargeCalculationDto;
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
                    var chargeAmount = await ChargeCalculation(chargeCalculationDto.ToNewObject());
                    var chargeTransactionDto = new PortfolioTransactionCharge
                    {
                        ChargeRateId = chargeAmount.ChargeRateId,
                        ChargeAmount = chargeAmount.ChargeAmount,
                        Rate = chargeAmount.ChargeRate,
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
            totalAmount += chargeCalculationDto.AmountForCharge;
            return totalAmount;
        }

        public async Task<List<ChargeCalculationDto>> ChargeCalculationBulk(ChargeCalculationDto chargeCalculationDto)
        {
            var chargeCalculationList = new List<ChargeCalculationDto>();
            var ChargeRateDetails = await _unitOfWork.PortfolioTransactionChargesRepository.GetChargeRateDetail(chargeCalculationDto).ToListAsync();
            foreach (var chargeRate in ChargeRateDetails)
            {
                chargeCalculationDto.ChargeId = chargeRate.ChargeId;
                chargeCalculationList.Add(await ChargeCalculation(chargeCalculationDto.ToNewObject()));
            }
            if(ChargeRateDetails.Count==0)
            {
                return chargeCalculationList;
            }
            return chargeCalculationList;
        }
    }
}