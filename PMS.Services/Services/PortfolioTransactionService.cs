using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Entity.Model.TransactionSummary;
using PMS.Repository;
using PMS.Repository.Repository;
using PMS.Services.Common;
using PMS.Services.Infrastructure;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace PMS.Services.Services
{
    public interface IPortfolioTransactionService
    {
        /// <summary>
        /// Use within transaction scope. Throws InvalidOperationException if used outside any transaction scope -SA
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        Task AddRange(IEnumerable<PortfolioTransaction> portfolioTransactions);
        Task<IEnumerable<PortfolioTransaction>> CreateInitialTransaction(PortfolioAccountDTO dto);
        Task<PagedObject<PortfolioTransactionDTO>> Filter(int pageSize,
                                                          int pageNumber,
                                                          DateTime? from,
                                                          DateTime? to,
                                                          int? PortfolioAccountId,
                                                          int? transactionTypeId,
                                                          ClientType? clientType);
        Task<IEnumerable<PortfolioTransactionDTO>> GetAll();
        Task<PortfolioTransactionDTO> GetById(int Id);
        Task<PortfolioTransactionDTO> Insert(PortfolioTransactionDTO dTO);
        Task<PortfolioTransactionSummary> SummarizeByDateAndPortfolioAccountId(DateTime? dateTime, int? portfolioAccountId);
        Task<bool> DeletePortfolioTransaction(int id, string deleteRemarks);
        public Task<ModelStateDictionary> ValidatePortfolioTransactionDelete(int id);
        Task<PortfolioTransactionDTO> Update(int id, PortfolioTransactionDTO entityToEdit);

        Task<PortfolioTransactionDTO> Edit(int id, PortfolioTransactionDTO dTO);

        Task<IEnumerable<PortfolioTransactionDTO>> CreateWithdraw(IEnumerable<PortfolioTransactionDTO> portfolioTransactionDto);
        Task<PortfolioTransactionChargeDTO> CalculateExitLoadFee(InvestmentTransactionModel investmentTransactionModel);

    }


    public class PortfolioTransactionService : IPortfolioTransactionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntryService _journalEntryService;
        private readonly GetCommissionRate _getCommissionRate;
        private readonly IChargeSetupService _chargeSetupService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IUpdateHistoryService<PortfolioTransaction> _updateHistoryService;
        private readonly PMSContext _pMSContext;
        private readonly IAccountHeadService _accountHeadService;
        private readonly IVoucherDetailService _voucherDetailService;
        private readonly IFiscalYearService _fiscalYearService;
        private readonly IChargeCalculationService _chargeCalculationService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IConfiguration _configuration { get; private set; }

        public PortfolioTransactionService(IUnitOfWork unitOfWork,
                                           IJournalEntryService journalEntryService,
                                           IChargeSetupService chargeSetupService,
                                           IConfiguration configuration,
                                           IApplicationUserService applicationUserService,
                                           IDeleteHistoryService deleteHistoryService,
                                           IUpdateHistoryService<PortfolioTransaction> updateHistoryService,
                                           PMSContext pMSContext,
                                           IAccountHeadService accountHeadService,
                                           IVoucherDetailService voucherDetailService,
                                           IFiscalYearService fiscalYearService,
                                           IChargeCalculationService chargeCalculationService,
                                           IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _journalEntryService = journalEntryService;
            _chargeSetupService = chargeSetupService;
            _getCommissionRate = new GetCommissionRate();
            _applicationUserService = applicationUserService;
            _deleteHistoryService = deleteHistoryService;
            _updateHistoryService = updateHistoryService;
            _pMSContext = pMSContext;
            _configuration = configuration;
            _accountHeadService = accountHeadService;
            _voucherDetailService = voucherDetailService;
            _fiscalYearService = fiscalYearService;
            _chargeCalculationService = chargeCalculationService;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<PortfolioTransactionDTO> Insert(PortfolioTransactionDTO dTO)
        {
            var entity = dTO.ToEntity();
            entity.PortfolioAccount = (await _unitOfWork.PortfolioAccountRepository.SelectWhereInclude(new[] { $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
             $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}"}, p=>p.Id == dTO.PortfolioAccountId)).FirstOrDefault();
            dTO.PortfolioAccountDTO = entity.PortfolioAccount.ToDTO();
            var AccountHead = await _unitOfWork.AccountHeadRepository.SelectWhere(ah => ah.PortfolioAccountId == dTO.PortfolioAccountId);
            entity.TransactionType = await _unitOfWork.TransactionTypeRepository.GetById(dTO.TransactionTypeId);
            //foreach (var chargeDTO in dTO.PortfolioTransactionChargesDTOs)
            //    entity.PortfolioTransactionCharges.Add(chargeDTO.ToEntity());

            var journalEntry = new JournalEntry
            {
                JournalVoucherType = entity.TransactionType.TransactionNature
            };
            var typeOfClient = entity.PortfolioAccount.PortfolioAccountNumber.Contains("IND")
                    ? ClientType.Individual
                    : ClientType.Institution;
            var outertransaction = _unitOfWork.CurrentTransaction;
            if (outertransaction is null)
                await _unitOfWork.BeginTransactionAsync();
            try
            {
                int fromAccountHead = 0;
                int toAccountHead = 0;
                string narration = "";

                string customerName = dTO.PortfolioAccountDTO.ClientName;

                VoucherDto voucherDto = new VoucherDto();
                voucherDto.TransactionDate = entity.TransactionDate;
                voucherDto.ReferenceNo = dTO.ReferenceNumber;
                voucherDto.IsActive = true;

                if (entity.TransactionType.TransactionMethod == TransactionMethod.Stock
                    && entity.StockTransaction != null)
                {
                    entity.CashTransaction = null;
                    entity.StockTransaction.Broker = await _unitOfWork.BrokerRepository.GetById(entity.StockTransaction.BrokerId);
                    entity.StockTransaction.Company = await _unitOfWork.CompanyRepository.GetById(entity.StockTransaction.CompanyId);
                    entity.StockTransaction.Amount = Convert.ToDecimal(entity.StockTransaction.Quantity * entity.StockTransaction.Rate);

                    #region transaction charges for current transaction
                    //dp charge application during stock purchase only once in a day for a particular company
                    var isDpChargeApplicable = !await _unitOfWork.PortfolioTransactionRepository.AnyAsync(x => x.TransactionDate.Date == entity.TransactionDate.Date
                                                                                                               && x.TransactionType.TransactionMethod == TransactionMethod.Stock
                                                                                                               && x.StockTransaction.CompanyId == entity.StockTransaction.CompanyId
                                                                                                               && x.PortfolioAccountId == entity.PortfolioAccountId
                                                                                                               && x.IsActive);

                    // New Charge Calculation -------------------------------------
                    var chargeCalculationDto = new ChargeCalculationDto();
                    chargeCalculationDto.AmountForCharge = entity.StockTransaction.Amount;
                    chargeCalculationDto.TotalAmount = entity.StockTransaction.Amount;
                    chargeCalculationDto.ChargeFrom = entity.TransactionDate;
                    chargeCalculationDto.ChargeTo = chargeCalculationDto.ChargeFrom.AddYears(1);
                    if (entity.PortfolioAccount.ChargeDeductionType == ChargeDeductionType.FiscalYear)
                    {
                        var fiscalYear = await _fiscalYearService.GetFiscalYear(entity.TransactionDate);
                        chargeCalculationDto.ChargeTo = fiscalYear.FirstOrDefault().EndDate;
                    }
                    chargeCalculationDto.ClientType = typeOfClient;
                    chargeCalculationDto.TransactionTypeId = entity.TransactionTypeId;
                    chargeCalculationDto.PortfolioProductId = entity.PortfolioAccount.PortfolioProductId;
                    chargeCalculationDto.PortfolioAccountId = dTO.PortfolioAccountId;
                    chargeCalculationDto.AmcRate= entity.PortfolioAccount.Amc;

                    // Broker Commission

                    chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:BrokerCommission"]);

                    var brokerCommission = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());

                    chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:MinimumBrokerCommission"]);

                    var minBrokerCommission = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());


                    var brokerCommissionAmount = brokerCommission.ChargeAmount;
                    var minBrokerCommissionAmount = minBrokerCommission.ChargeAmount;

                    if (brokerCommissionAmount < minBrokerCommissionAmount)
                    { entity.PortfolioTransactionCharges.Add(minBrokerCommission.TransactionCharge()); }
                    else
                    { entity.PortfolioTransactionCharges.Add(brokerCommission.TransactionCharge()); }

                    //Sebo
                    chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:SeboCommission"]);

                    entity.PortfolioTransactionCharges.Add((await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());

                    ////dp
                    if (isDpChargeApplicable)
                    {

                        chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:DpCommission"]);

                        entity.PortfolioTransactionCharges.Add((await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                    }
                    #endregion

                    #region Insert or update Quantity and WACC for current script in PortfolioAccountCompany, update investment amount for current PortfolioAccount & Journal Entry
                    var portfolioAccountCompany = await _unitOfWork.PortfolioAccountCompanyRepository
                                                                    .GetById(entity.PortfolioAccountId, entity.StockTransaction.CompanyId);

                    //company traded in past

                    if(dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:StockDeposit"]))
                    {
                        await _unitOfWork.PortfolioAccountCompanyRepository.Insert(new PortfolioAccountCompany
                        {
                            PortfolioAccountId = entity.PortfolioAccountId,
                            CompanyId = entity.StockTransaction.CompanyId,
                            Quantity = entity.StockTransaction.Quantity,
                            WACC = entity.StockTransaction.Rate
                        });
                    }
                    else if (portfolioAccountCompany is not null)
                    {

                        //Buy stock
                        if (entity.TransactionType.TransactionNature == TransactionNature.Payable)
                        {
                            var previousInvestment = portfolioAccountCompany.WACC * portfolioAccountCompany.Quantity;
                            var newInvestment = entity.StockTransaction.Amount + entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                            //INX Payable during Buy stock
                            entity.PortfolioAccount.Payable += newInvestment;

                            journalEntry.Credit = newInvestment;

                            portfolioAccountCompany.Quantity += entity.StockTransaction.Quantity;
                            entity.PortfolioAccount.AvailableAmount -= newInvestment;
                            portfolioAccountCompany.WACC = (previousInvestment + newInvestment) / portfolioAccountCompany.Quantity;

                            #region Voucher Section
                            voucherDto.JournalVoucherType = TransactionNature.Payable;
                            voucherDto.TransactionDate = entity.TransactionDate;
                            voucherDto.ReferenceNo = dTO.ReferenceNumber;
                            voucherDto.IsActive = true;
                            //Additional Investment
                            if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]))
                            {
                                voucherDto.Amount = newInvestment;
                                fromAccountHead = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                                toAccountHead = AccountHead.FirstOrDefault().Id;
                                narration = $@"Payable of Amount {voucherDto.Amount} from {customerName} as Investment Amount";
                            }
                            //Stock Deposit
                            if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:StockDeposit"]))
                            {
                                voucherDto.Amount = dTO.StockTransactionDTO.Amount;
                                fromAccountHead = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                                toAccountHead = AccountHead.FirstOrDefault().Id;
                                narration = $@"Payable of Amount {voucherDto.Amount} from {customerName} as Investment Amount";
                            }

                            // For Stock Purchase
                            else if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:StockPurchase"]))
                            {
                                voucherDto.Amount = dTO.StockTransactionDTO.Amount;
                                fromAccountHead = AccountHead.FirstOrDefault().Id;
                                toAccountHead = entity.StockTransaction.Broker.AccountHeadId.Value;
                                narration = $@"Payable {customerName} ({dTO.PortfolioAccountDTO.PortfolioAccountNumber}) for stock purchase to Broker {entity.StockTransaction.Broker.BrokerName} ({entity.StockTransaction.Broker.BrokerNo}) of amount {dTO.StockTransactionDTO.Amount} ({entity.StockTransaction.Company.StockSymbol} {dTO.StockTransactionDTO.Quantity} kitta @{dTO.StockTransactionDTO.Rate})";
                            }
                            voucherDto.VoucherDetails = new List<VoucherDetailsDto>();

                            var AccountHeadFromInfo = await _accountHeadService.GetAccountHeadById(fromAccountHead);
                            var AccountHeadToInfo = await _accountHeadService.GetAccountHeadById(toAccountHead);


                            var voucherDetailDto = new VoucherDetailsDto();
                            voucherDetailDto.Narration = narration;
                            voucherDetailDto.FloorSheetImportId = null;
                            voucherDetailDto.BillNo = "";
                            voucherDetailDto.IsActive = true;

                            // For Dr
                            voucherDetailDto.AccountHeadId = fromAccountHead;
                            voucherDetailDto.DrAmount = voucherDto.Amount;
                            voucherDetailDto.CrAmount = 0;
                            voucherDetailDto.AccountCode = AccountHeadFromInfo.AccountCode;
                            voucherDetailDto.AccountName = AccountHeadFromInfo.Name;
                            voucherDetailDto.ClientId = AccountHeadToInfo.ClientId;
                            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());


                            // For Cr
                            voucherDetailDto.AccountHeadId = toAccountHead;
                            voucherDetailDto.DrAmount = 0;
                            voucherDetailDto.CrAmount = voucherDto.Amount;
                            voucherDetailDto.AccountCode = AccountHeadToInfo.AccountCode;
                            voucherDetailDto.AccountName = AccountHeadToInfo.Name;
                            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());
                            if (dTO.TransactionTypeId != int.Parse(_configuration["TransactionTypeIds:StockPurchase"]))
                                await _voucherDetailService.CreateVoucher(voucherDto);

                            #endregion Voucher

                        }
                        //Sell stock
                        else if (entity.TransactionType.TransactionNature == TransactionNature.Receivable)
                        {
                            voucherDto.JournalVoucherType = TransactionNature.Receivable;
                            //no stocks left
                            if (portfolioAccountCompany.Quantity - entity.StockTransaction.Quantity <= 0)
                                throw new StockNotInPossessionException();

                            portfolioAccountCompany.Quantity -= entity.StockTransaction.Quantity;
                            var previousInvestment = portfolioAccountCompany.WACC * portfolioAccountCompany.Quantity;
                            var previousCostForCurrentQuantity = portfolioAccountCompany.WACC * entity.StockTransaction.Quantity;
                            var newReturn = entity.StockTransaction.Amount - entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);

                            #region capital gain tax
                            var profitAmount = newReturn - previousCostForCurrentQuantity;
                            if (profitAmount > 0)
                            {
                                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:CGT"]);
                                chargeCalculationDto.AmountForCharge = profitAmount;
                                var cgtAmount = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());
                                entity.PortfolioTransactionCharges.Add((cgtAmount).TransactionCharge());
                                newReturn -= cgtAmount.ChargeAmount;
                            }
                            #endregion

                            journalEntry.Debit = newReturn;

                            entity.PortfolioAccount.AvailableAmount += newReturn;

                            //INX Receivable during Sell stock
                            entity.PortfolioAccount.Receivable += newReturn;
                            portfolioAccountCompany.WACC = portfolioAccountCompany.Quantity == 0
                                                            ? 0
                                                            : (previousInvestment - newReturn) / portfolioAccountCompany.Quantity;

                            #region Voucher Section




                            // For Stock Sell
                            if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:StockSell"]))
                            {
                                voucherDto.Amount = dTO.StockTransactionDTO.Amount;
                                fromAccountHead = entity.StockTransaction.Broker.AccountHeadId.Value;
                                toAccountHead = AccountHead.FirstOrDefault().Id;
                                narration = $@"Payable {entity.StockTransaction.Broker.BrokerName} ({entity.StockTransaction.Broker.BrokerNo}) for stock sell to {customerName} ({dTO.PortfolioAccountDTO.PortfolioAccountNumber}) of amount {dTO.StockTransactionDTO.Amount} ({entity.StockTransaction.Company.StockSymbol} {dTO.StockTransactionDTO.Quantity} kitta @{dTO.StockTransactionDTO.Rate})";
                            }
                            // Initial Deposit Payment
                            else if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDepositPayment"]))
                            {
                                voucherDto.Amount = dTO.CashTransactionDTO.Amount;
                                fromAccountHead = AccountHead.FirstOrDefault().Id;
                                toAccountHead = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                                narration = $@"Initial Payable Investment Received of Amount {voucherDto.Amount} from {customerName}.";
                            }

                            voucherDto.VoucherDetails = new List<VoucherDetailsDto>();

                            var AccountHeadFromInfo = await _accountHeadService.GetAccountHeadById(fromAccountHead);
                            var AccountHeadToInfo = await _accountHeadService.GetAccountHeadById(toAccountHead);


                            var voucherDetailDto = new VoucherDetailsDto();
                            voucherDetailDto.Narration = narration;
                            voucherDetailDto.FloorSheetImportId = null;
                            voucherDetailDto.BillNo = "";
                            voucherDetailDto.IsActive = true;

                            // For Dr
                            voucherDetailDto.AccountHeadId = fromAccountHead;
                            voucherDetailDto.DrAmount = voucherDto.Amount;
                            voucherDetailDto.CrAmount = 0;
                            voucherDetailDto.AccountCode = AccountHeadFromInfo.AccountCode;
                            voucherDetailDto.AccountName = AccountHeadFromInfo.Name;
                            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());


                            // For Cr
                            voucherDetailDto.AccountHeadId = toAccountHead;
                            voucherDetailDto.DrAmount = 0;
                            voucherDetailDto.CrAmount = voucherDto.Amount;
                            voucherDetailDto.AccountCode = AccountHeadToInfo.AccountCode;
                            voucherDetailDto.AccountName = AccountHeadToInfo.Name;
                            voucherDetailDto.ClientId = AccountHeadToInfo.ClientId;
                            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());
                            if (dTO.TransactionTypeId != int.Parse(_configuration["TransactionTypeIds:StockSell"]))
                                await _voucherDetailService.CreateVoucher(voucherDto);

                            #endregion

                        }

                        _unitOfWork.PortfolioAccountCompanyRepository.Update(portfolioAccountCompany);
                    }
                    //company not traded in past
                    else
                    {
                        //sell stock never traded in past (obviously not in possession)
                        if (entity.TransactionType.TransactionNature == TransactionNature.Receivable)
                            throw new StockNotInPossessionException();

                        //buy stock
                        else if (entity.TransactionType.TransactionNature == TransactionNature.Payable)
                        {
                            var newInvestment = dTO.StockTransactionDTO.Amount + dTO.PortfolioTransactionChargesDTOs.Sum(x => x.ChargeAmount);
                            journalEntry.Credit = newInvestment;

                            entity.PortfolioAccount.AvailableAmount -= newInvestment;
                            //INX Payable during Buy stock
                            entity.PortfolioAccount.Payable += newInvestment;

                            await _unitOfWork.PortfolioAccountCompanyRepository.Insert(new PortfolioAccountCompany
                            {
                                PortfolioAccountId = entity.PortfolioAccountId,
                                CompanyId = entity.StockTransaction.CompanyId,
                                Quantity = entity.StockTransaction.Quantity,
                                WACC = newInvestment / entity.StockTransaction.Quantity
                            });

                            //---------------Voucher---------------------
                            voucherDto.JournalVoucherType = TransactionNature.Payable;
                            // For Stock Purchase
                            if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:StockPurchase"]))
                            {
                                voucherDto.Amount = dTO.StockTransactionDTO.Amount;
                                fromAccountHead = AccountHead.FirstOrDefault().Id;
                                toAccountHead = entity.StockTransaction.Broker.AccountHeadId.Value;
                                narration = $@"Payable {customerName} ({dTO.PortfolioAccountDTO.PortfolioAccountNumber}) for stock purchase to Broker {entity.StockTransaction.Broker.BrokerName} ({entity.StockTransaction.Broker.BrokerNo}) of amount {dTO.StockTransactionDTO.Amount} ({entity.StockTransaction.Company.StockSymbol} {dTO.StockTransactionDTO.Quantity} kitta @{dTO.StockTransactionDTO.Rate})";
                            }
                            voucherDto.VoucherDetails = new List<VoucherDetailsDto>();

                            var AccountHeadFromInfo = await _accountHeadService.GetAccountHeadById(fromAccountHead);
                            var AccountHeadToInfo = await _accountHeadService.GetAccountHeadById(toAccountHead);


                            var voucherDetailDto = new VoucherDetailsDto();
                            voucherDetailDto.Narration = narration;
                            voucherDetailDto.FloorSheetImportId = null;
                            voucherDetailDto.BillNo = "";
                            voucherDetailDto.IsActive = true;

                            // For Dr
                            voucherDetailDto.AccountHeadId = fromAccountHead;
                            voucherDetailDto.DrAmount = voucherDto.Amount;
                            voucherDetailDto.CrAmount = 0;
                            voucherDetailDto.AccountCode = AccountHeadFromInfo.AccountCode;
                            voucherDetailDto.AccountName = AccountHeadFromInfo.Name;
                            voucherDetailDto.ClientId = AccountHeadToInfo.ClientId;
                            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());


                            // For Cr
                            voucherDetailDto.AccountHeadId = toAccountHead;
                            voucherDetailDto.DrAmount = 0;
                            voucherDetailDto.CrAmount = voucherDto.Amount;
                            voucherDetailDto.AccountCode = AccountHeadToInfo.AccountCode;
                            voucherDetailDto.AccountName = AccountHeadToInfo.Name;
                            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());
                            if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:StockPurchase"]))
                                await _voucherDetailService.CreateVoucher(voucherDto);

                        }
                    }
                    #endregion
                }
                else if (entity.TransactionType.TransactionMethod == TransactionMethod.Cash
                        && entity.CashTransaction != null)
                {
                    entity.StockTransaction = null;

                    #region transaction charges for current transaction
                    // New Charge

                    var chargeCalculationDto = new ChargeCalculationDto();
                    chargeCalculationDto.AmountForCharge = entity.CashTransaction.Amount;
                    chargeCalculationDto.PortfolioProductId = entity.PortfolioAccount.PortfolioProductId;
                    chargeCalculationDto.ClientType = typeOfClient;
                    chargeCalculationDto.TransactionTypeId = entity.TransactionTypeId;
                    chargeCalculationDto.ChargeFrom = entity.TransactionDate.Date;
                    chargeCalculationDto.TotalAmount = entity.CashTransaction.Amount;
                    chargeCalculationDto.PortfolioAccountId = entity.PortfolioAccountId;
                    var ChargeRateDetails = await _unitOfWork.PortfolioTransactionChargesRepository.GetChargeRateDetail(chargeCalculationDto).ToListAsync();

                    foreach (var chargeRate in ChargeRateDetails)
                    {
                        chargeCalculationDto.ChargeId = chargeRate.ChargeId;
                        if (int.Parse(_configuration["ChargeIds:Amc"]) == chargeCalculationDto.ChargeId)
                        {
                            var chargeRateFromRange = chargeRate.ChargeRate; 
                            var portfolioAccount =await _unitOfWork.PortfolioAccountRepository.GetById(chargeCalculationDto.PortfolioAccountId);
                            var amcrate =Convert.ToDecimal(portfolioAccount.Amc);
                            amcrate = chargeRateFromRange < amcrate ? chargeRateFromRange : amcrate;
                            ChargeRateDetails.Where(c => c.ChargeId == chargeCalculationDto.ChargeId).ToList().ForEach(a => a.ChargeRate = Convert.ToDecimal(amcrate));
                            portfolioAccount.Amc = (float)amcrate;
                            _unitOfWork.PortfolioAccountRepository.Update(portfolioAccount);
                            await _unitOfWork.SaveAsync();
                            chargeCalculationDto.AmcRate = (float)amcrate;
                        }
                        entity.PortfolioTransactionCharges.Add((await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                    }
                    #endregion
                    #region update investment amount for current PortfolioAccount and Journal Entry

                    //+ve for Return(bonuses) and -ve for cash charges
                    var newInvestmentOrReturn = entity.TransactionType.TransactionNature == TransactionNature.Receivable
                                                || entity.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDeposit"])
                                                    ? entity.CashTransaction.Amount - entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount)
                                                    : entity.TransactionType.TransactionNature == TransactionNature.Payable
                                                        ? -(entity.CashTransaction.Amount + entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount))
                                                        : 0;

                    if (entity.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]))
                    {
                        entity.PortfolioAccount.Payable += newInvestmentOrReturn;
                        journalEntry.Credit = newInvestmentOrReturn;
                    }
                    else if (entity.TransactionType.TransactionNature == TransactionNature.Payable)
                    {
                        entity.PortfolioAccount.Payable += -newInvestmentOrReturn;
                        journalEntry.Credit = -newInvestmentOrReturn;
                    }
                    else if (entity.TransactionType.TransactionNature == TransactionNature.Receivable)
                    {
                        entity.PortfolioAccount.Receivable += newInvestmentOrReturn;
                        journalEntry.Debit = newInvestmentOrReturn;
                    }
                    else if (entity.TransactionType.TransactionNature == TransactionNature.Payment)
                    {
                        entity.PortfolioAccount.Payable -= entity.CashTransaction.Amount;
                        journalEntry.Debit = entity.CashTransaction.Amount;
                    }
                    else
                    {
                        entity.PortfolioAccount.Receivable -= entity.CashTransaction.Amount;
                        journalEntry.Credit = entity.CashTransaction.Amount;
                    }

                    if ((entity.TransactionType.TransactionNature == TransactionNature.Receipt
                        || entity.TransactionType.TransactionNature == TransactionNature.Payment) && entity.TransactionType.TransactionMethod == TransactionMethod.Stock)
                    {
                        if (entity.ReferenceNumber is null)
                            throw new ReferenceNumberRequiredException();
                        var referenceTransaction = await _unitOfWork.PortfolioTransactionRepository.SelectWhereQuery(x => x.TransactionNumber == entity.ReferenceNumber)
                                                                                                   .FirstOrDefaultAsync();
                        if (referenceTransaction is null)
                            throw new InvalidReferenceNumberException();
                        journalEntry.ReferencePortfolioTransactionId = referenceTransaction.Id;
                    }

                    entity.PortfolioAccount.AvailableAmount += newInvestmentOrReturn;
                    #endregion

                    //Additional Investment Voucher
                    if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]))
                    {
                        voucherDto.Amount = newInvestmentOrReturn;
                        fromAccountHead = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                        toAccountHead = AccountHead.FirstOrDefault().Id;
                        narration = $@"Payable of Amount {voucherDto.Amount} from {customerName} as Investment Amount";
                    }
                    // Initial Deposit Payment
                    else if (dTO.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDepositPayment"]))
                    {
                        voucherDto.Amount = dTO.CashTransactionDTO.Amount;
                        fromAccountHead = AccountHead.FirstOrDefault().Id;
                        toAccountHead = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                        narration = $@"Initial Payable Investment Received of Amount {voucherDto.Amount} from {customerName}.";
                    }
                    else
                    {
                        voucherDto.Amount = dTO.CashTransactionDTO.Amount;
                        fromAccountHead = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                        toAccountHead = AccountHead.FirstOrDefault().Id;
                        narration = $@"Receipt of Amount {voucherDto.Amount} from {customerName}.";
                    }
                    voucherDto.VoucherDetails = new List<VoucherDetailsDto>();
                    var AccountHeadFromInfo = await _accountHeadService.GetAccountHeadById(fromAccountHead);
                    var AccountHeadToInfo = await _accountHeadService.GetAccountHeadById(toAccountHead);


                    var voucherDetailDto = new VoucherDetailsDto();
                    voucherDetailDto.Narration = narration;
                    voucherDetailDto.FloorSheetImportId = null;
                    voucherDetailDto.BillNo = "";
                    voucherDetailDto.IsActive = true;

                    // For Dr
                    voucherDetailDto.AccountHeadId = fromAccountHead;
                    voucherDetailDto.DrAmount = voucherDto.Amount;
                    voucherDetailDto.CrAmount = 0;
                    voucherDetailDto.AccountCode = AccountHeadFromInfo.AccountCode;
                    voucherDetailDto.AccountName = AccountHeadFromInfo.Name;
                    voucherDetailDto.ClientId = AccountHeadToInfo.ClientId;
                    voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());


                    // For Cr
                    voucherDetailDto.AccountHeadId = toAccountHead;
                    voucherDetailDto.DrAmount = 0;
                    voucherDetailDto.CrAmount = voucherDto.Amount;
                    voucherDetailDto.AccountCode = AccountHeadToInfo.AccountCode;
                    voucherDetailDto.AccountName = AccountHeadToInfo.Name;
                    voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());
                    await _voucherDetailService.CreateVoucher(voucherDto);
                }
                //await _unitOfWork.SaveAsync();
                journalEntry.PortfolioTransaction = entity;
                journalEntry.PortfolioTransaction.Id = 0;
                journalEntry.PortfolioTransactionId = 0;
                journalEntry.PortfolioTransaction.PortfolioAccount = null;
                await _unitOfWork.PortfolioTransactionRepository.Insert(journalEntry.PortfolioTransaction);
                await _unitOfWork.SaveAsync();
                if (outertransaction is null)
                    await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

            return entity.ToDTO();
        }

        public async Task<IEnumerable<PortfolioTransactionDTO>> GetAll()
            => (await _unitOfWork.PortfolioTransactionRepository.GetAllInclude(nameof(PortfolioTransaction.CashTransaction),
                                                                                   nameof(PortfolioTransaction.PortfolioAccount),
                                                                                   nameof(PortfolioTransaction.PortfolioTransactionCharges),
                                                                                   nameof(PortfolioTransaction.StockTransaction),
                                                                                   nameof(PortfolioTransaction.TransactionType)))
                                                                .ToList()
                                                                .ConvertAll(x => x.ToDTO());

        public async Task<PagedObject<PortfolioTransactionDTO>> Filter(int pageSize,
                                                                       int pageNumber,
                                                                       DateTime? from,
                                                                       DateTime? to,
                                                                       int? portfolioAccountId,
                                                                       int? transactionTypeId,
                                                                       ClientType? clientType)
        {
            var result =  await _unitOfWork.PortfolioTransactionRepository.Get(include: t => t.Include(t => t.CashTransaction)
            .Include(t => t.TransactionType)
            .Include(t => t.StockTransaction).ThenInclude(st => st.Company)
            .Include(t => t.PortfolioAccount).ThenInclude(pa => pa.Client).ThenInclude(c => c.Customer)
            .Include(t => t.PortfolioAccount).ThenInclude(pa => pa.Client).ThenInclude(c => c.Institution)
            .Include(t => t.PortfolioTransactionCharges).ThenInclude(t => t.ChargeRate).ThenInclude(cr => cr.Charge),
            predicate: t => (!from.HasValue || t.TransactionDate.Date >= from.Value.Date)
                   && (!to.HasValue || t.TransactionDate.Date <= to.Value.Date)
                   && (!portfolioAccountId.HasValue || t.PortfolioAccountId == portfolioAccountId)
                   && (!transactionTypeId.HasValue || t.TransactionTypeId == transactionTypeId)
                   && (!clientType.HasValue || t.PortfolioAccount.Client.ClientType == clientType.Value)
                   && t.PortfolioAccount.IsActive && t.PortfolioAccount.IsApproved && t.IsActive,
            orderBy: t => t.OrderByDescending(t => t.TransactionDate)
            ).PageAsync(pageSize, pageNumber);

            //var result = await _unitOfWork.PortfolioTransactionRepository.SelectWhereIncludeQuery(new[]
            //{
            //    nameof(PortfolioTransaction.CashTransaction),
            //    nameof(PortfolioTransaction.TransactionType),
            //    $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
            //    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioTransaction.PortfolioAccount.Client)}",
            //    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioTransaction.PortfolioAccount.Client)}.{nameof(Client.Customer)}",
            //    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioTransaction.PortfolioAccount.Client)}.{nameof(Client.Institution)}",
            //    $"{nameof(PortfolioTransaction.PortfolioTransactionCharges)}.{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}"
            //}, x => (!from.HasValue || x.TransactionDate.Date >= from.Value.Date)
            //        && (!to.HasValue || x.TransactionDate.Date <= to.Value.Date)
            //        && (!portfolioAccountId.HasValue || x.PortfolioAccountId == portfolioAccountId)
            //        && (!transactionTypeId.HasValue || x.TransactionTypeId == transactionTypeId)
            //        && (!clientType.HasValue || x.PortfolioAccount.Client.ClientType == clientType.Value))
            //    .OrderByDescending(x => x.TransactionDate)
            //    .PageAsync(pageSize, pageNumber);

            return new PagedObject<PortfolioTransactionDTO>(result.Contents.ConvertAll(x => x.ToDTO()),
                                                            result.TotalPages,
                                                            result.CurrentPage);
        }

        public async Task<PortfolioTransactionDTO> GetById(int Id)
    => (await _unitOfWork.PortfolioTransactionRepository
            .SelectWhereIncludeQuery(new[]
            {
                    nameof(PortfolioTransaction.CashTransaction),
                    nameof(PortfolioTransaction.TransactionType),
                    $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
                $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioTransaction.PortfolioAccount.Client)}",
                $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioTransaction.PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioTransaction.PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                    $"{nameof(PortfolioTransaction.PortfolioTransactionCharges)}.{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}"
            }, x => x.Id == Id).FirstOrDefaultAsync()).ToDTO();

        public async Task<PortfolioTransactionSummary> SummarizeByDateAndPortfolioAccountId(DateTime? dateTime, int? portfolioAccountId)
        {
            //get for supplied date if dateTime is not null else get for current date
            dateTime = dateTime.HasValue ? dateTime : DateTime.Now;

            var transactions = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[]
            {
                nameof(PortfolioTransaction.TransactionType),
                $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
                $"{nameof(PortfolioTransaction.PortfolioTransactionCharges)}.{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}"
            }, x => x.TransactionDate.Date == dateTime.Value.Date
                    && x.StockTransaction != null
                    && (!portfolioAccountId.HasValue || x.PortfolioAccountId == portfolioAccountId))).ToList();


            var charges = new Dictionary<string, decimal>();

            transactions.ForEach(transaction => transaction.PortfolioTransactionCharges.ToList().ForEach(transactionCharge =>
            {
                if (charges.ContainsKey(transactionCharge.ChargeRate.Charge.ChargeName))
                    charges[transactionCharge.ChargeRate.Charge.ChargeName] += transactionCharge.ChargeAmount;
                else
                    charges.Add(transactionCharge.ChargeRate.Charge.ChargeName, transactionCharge.ChargeAmount);
            }));

            // Quantity -ve for sell, +ve for buy
            // Amount -ve for buy, +ve for sell
            var scripts = transactions.GroupBy(x => x.StockTransaction.Company.Name).Select(x => new ScriptSummary
            {
                CompanyName = x.Key,
                Quantity = (uint)x.Sum(x => x.TransactionType.TransactionNature == TransactionNature.Receivable
                                        ? x.StockTransaction.Quantity
                                        : -x.StockTransaction.Quantity),
                Amount = (decimal)x.Sum(x => x.StockTransaction.Quantity * (x.TransactionType.TransactionNature == TransactionNature.Receivable
                                                                    ? -x.StockTransaction.Rate
                                                                    : x.StockTransaction.Rate))
            });

            var scriptsTotal = scripts.Sum(x => x.Amount);
            // ChargeAmount -ve
            var chargesTotal = charges.Sum(x => -x.Value);



            var result = new PortfolioTransactionSummary
            {
                Scripts = scripts.ToList(),
                Charges = charges.ToList().ConvertAll(x => new ChargeSummary
                {
                    Name = x.Key,
                    ChargeAmount = -x.Value
                }),
                ScriptsTotalAmount = scriptsTotal,
                ChargesTotalAmount = chargesTotal,
                SumTotalAmount = scriptsTotal + chargesTotal
            };
            return result;
        }

        public async Task AddRange(IEnumerable<PortfolioTransaction> portfolioTransactions)
        {
            if (portfolioTransactions.Any())
            {
                if (_unitOfWork.CurrentTransaction is null)
                    throw new InvalidOperationException("Use this method inside transaction");
                //Insert first transaction. Get Id, increment TransactionNumber by 1 for next
                var firstTransaction = portfolioTransactions.First();
                await _unitOfWork.PortfolioTransactionRepository.Insert(firstTransaction);
                await _unitOfWork.SaveAsync();

                var remainingTransactions = portfolioTransactions.Skip(1).ToList();
                var currentId = firstTransaction.Id + 1;
                for (int i = 0; i < remainingTransactions.Count; i++)
                {
                    remainingTransactions[i].TransactionNumber = $"INT{currentId:D8}";
                    currentId += 1;
                }
                await _unitOfWork.PortfolioTransactionRepository.AddRange(remainingTransactions);
                await _unitOfWork.SaveAsync();
            }
        }

        public async Task<bool> DeletePortfolioTransaction(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var portfolioTransaction = await _unitOfWork.PortfolioTransactionRepository.GetById(id);
                if (portfolioTransaction is null)
                    return false;
                portfolioTransaction.IsActive = false;

                //removing unrelated 
                var cashTransaction = _pMSContext.CashTransactions.Where(x => x.PortfolioTransactionId == id);
                if (cashTransaction != null)
                    _pMSContext.RemoveRange(cashTransaction);
                var stockTransaction = _pMSContext.StockTransactions.Where(x => x.PortfolioTransactionId == id);
                if (stockTransaction != null)
                    _pMSContext.RemoveRange(stockTransaction);
                var portFolioTransactionCharge = _pMSContext.PortfolioTransactionCharges.Where(x => x.PortfolioTransactionId == id);
                if (portFolioTransactionCharge != null)
                    _pMSContext.RemoveRange(portFolioTransactionCharge);
                //


                _unitOfWork.PortfolioTransactionRepository.Update(portfolioTransaction);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.PortfolioTransactions, id, deleteRemarks);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<ModelStateDictionary> ValidatePortfolioTransactionDelete(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[] {
                nameof(PortfolioTransaction.JournalEntry),

            };
            var portfolioTransactionList = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();
            if (portfolioTransactionList.JournalEntry != null)
                modelState.AddModelError(nameof(PortfolioTransaction), "Cannot Delete Portfolio Transaction! Exists in JournalEntry");
            return modelState;
        }

        public async Task<PortfolioTransactionDTO> Update(int id, PortfolioTransactionDTO entityToEdit)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var portfolioTransaction = (await _unitOfWork.PortfolioTransactionRepository.GetById(id));

                //Data for Update History 
                var OldData = portfolioTransaction; //entity before change

                portfolioTransaction.PortfolioAccountId = entityToEdit.PortfolioAccountId;
                portfolioTransaction.PortfolioAccount = entityToEdit.PortfolioAccountDTO.ToEntity();
                portfolioTransaction.TransactionTypeId = entityToEdit.TransactionTypeId;
                portfolioTransaction.TransactionType = entityToEdit.TransactionTypeDto.ToEntity();
                portfolioTransaction.Remarks = entityToEdit.Remarks;
                portfolioTransaction.ReferenceNumber = entityToEdit.ReferenceNumber;
                portfolioTransaction.TransactionNumber = entityToEdit.TransactionNumber;
                portfolioTransaction.TransactionDate = entityToEdit.TransactionDate;
                portfolioTransaction.CashTransaction = entityToEdit.CashTransactionDTO.ToEntity();
                portfolioTransaction.StockTransaction = entityToEdit.StockTransactionDTO.ToEntity();

                _unitOfWork.PortfolioTransactionRepository.Update(portfolioTransaction);
                var NewData = portfolioTransaction;//entity after changed
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.PortfolioTransactions, id, OldData, NewData, entityToEdit.EditRemarks);

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return portfolioTransaction.ToDTO();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<PortfolioTransaction>> CreateInitialTransaction(PortfolioAccountDTO dto)
        {
            var client = await _unitOfWork.ClientRepository.GetById(dto.ClientId);
            var transactionTypeIdList = dto.Transactions.Select(t => t.TransactionTypeId).Distinct().ToList();
            var transactionTypeList = await _unitOfWork.TransactionTypeRepository.SelectWhere(tt => transactionTypeIdList.Contains(tt.Id));
            var transactions = new List<PortfolioTransaction>();

            //create stock deposit transactions
            var stockDeposits = dto.Transactions.Where(t => t.Quantity > 0 && t.Rate > 0).GroupBy(t => t.CompanyId);

            foreach (var stockDeposit in stockDeposits)
            {
                var stockTransaction = new PortfolioTransaction();
                stockTransaction.TransactionTypeId = int.Parse(_configuration["TransactionTypeIds:StockDeposit"]);
                stockTransaction.StockTransaction = new StockTransaction
                {
                    Amount = stockDeposit.Sum(s => s.Quantity * s.Rate),
                    Quantity = Convert.ToUInt32(stockDeposit.Sum(s => s.Quantity)),
                    Rate = stockDeposit.Sum(s => s.Quantity * s.Rate) / stockDeposit.Sum(s => s.Quantity),
                    CompanyId = stockDeposit.Key,
                };
                stockTransaction.TransactionDate = dto.CommencementDate;
                stockTransaction.CreatedDate = DateTime.Now;

                transactions.Add(stockTransaction);
            }

            //create transaction for cash investment
            var investment = dto.Transactions.Where(t => t.Quantity == 0 && t.Rate == 0).FirstOrDefault();
            if (investment != null)
            {
                var cashTransaction = new PortfolioTransaction();
                cashTransaction.ReferenceNumber = investment.ReferenceNumber;
                cashTransaction.Remarks = investment.Remarks;
                cashTransaction.TransactionDate = dto.CommencementDate;
                cashTransaction.CreatedDate = DateTime.Now;
                cashTransaction.TransactionNumber = investment.TransactionNumber;
                cashTransaction.TransactionTypeId = int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]);
                cashTransaction.CashTransaction = new CashTransaction
                {
                    Amount = investment.Amount
                };
                cashTransaction.TransactionDate = dto.CommencementDate;
                cashTransaction.CreatedDate = DateTime.Now;

                transactions.Add(cashTransaction);
            }

            return transactions;
        }


        public async Task<PortfolioTransactionDTO> Edit(int id, PortfolioTransactionDTO dTO)
        {
            var includes = new[]
            {
                 nameof(PortfolioTransaction.PortfolioAccount),
                 nameof(PortfolioTransaction.TransactionType)
            };
            var portfolioTransaction = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();

            portfolioTransaction.PortfolioAccountId = dTO.PortfolioAccountId;
            // portfolioTransaction.PortfolioAccount = entityToEdit.PortfolioAccountDTO.ToEntity();
            portfolioTransaction.TransactionTypeId = dTO.TransactionTypeId;
            // portfolioTransaction.TransactionType = entityToEdit.TransactionTypeDto.ToEntity();
            portfolioTransaction.Remarks = dTO.Remarks;
            portfolioTransaction.ReferenceNumber = dTO.ReferenceNumber;
            portfolioTransaction.TransactionNumber = dTO.TransactionNumber;
            portfolioTransaction.TransactionDate = dTO.TransactionDate;
            // portfolioTransaction.CashTransaction = entityToEdit.CashTransactionDTO.ToEntity();
            // portfolioTransaction.StockTransaction = entityToEdit.StockTransactionDTO.ToEntity();

            _unitOfWork.PortfolioTransactionRepository.Update(portfolioTransaction);



            var entity = dTO.ToEntity();
            entity.PortfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(dTO.PortfolioAccountId);
            entity.TransactionType = await _unitOfWork.TransactionTypeRepository.GetById(dTO.TransactionTypeId);


            var journalEntry = new JournalEntry
            {
                JournalVoucherType = entity.TransactionType.TransactionNature
            };

            var typeOfClient = entity.PortfolioAccount.PortfolioAccountNumber.Contains("IND")
                    ? ClientType.Individual
                    : ClientType.Institution;

            if (entity.TransactionType.TransactionMethod == TransactionMethod.Stock
                && entity.StockTransaction != null)
            {
                entity.CashTransaction = null;
                entity.StockTransaction.Broker = await _unitOfWork.BrokerRepository.GetById(entity.StockTransaction.BrokerId);
                entity.StockTransaction.Company = await _unitOfWork.CompanyRepository.GetById(entity.StockTransaction.CompanyId);
                entity.StockTransaction.Amount = Convert.ToDecimal(entity.StockTransaction.Quantity * entity.StockTransaction.Rate);

                #region transaction charges for current transaction
                //dp charge application during stock purchase only once in a day for a particular company
                var isDpChargeApplicable = !await _unitOfWork.PortfolioTransactionRepository.AnyAsync(x => x.TransactionDate.Date == entity.TransactionDate.Date
                                                                                                           && x.TransactionType.TransactionMethod == TransactionMethod.Stock
                                                                                                           && x.StockTransaction.CompanyId == entity.StockTransaction.CompanyId
                                                                                                           && x.PortfolioAccountId == entity.PortfolioAccountId);



                // New Charge Calculation -------------------------------------
                var fiscalYear = await _fiscalYearService.GetFiscalYear(entity.TransactionDate);
                var PortfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(entity.PortfolioAccountId);
                var chargeCalculationDto = new ChargeCalculationDto();
                chargeCalculationDto.AmountForCharge = entity.StockTransaction.Amount;
                chargeCalculationDto.ChargeFrom = entity.TransactionDate;
                chargeCalculationDto.ChargeTo = fiscalYear.FirstOrDefault().EndDate;
                chargeCalculationDto.ClientType = typeOfClient;
                chargeCalculationDto.TransactionTypeId = entity.TransactionTypeId;
                chargeCalculationDto.PortfolioProductId = PortfolioAccount.PortfolioProductId;
                chargeCalculationDto.AmcRate = PortfolioAccount.Amc;
                //var chargeCalculation = new List<ChargeCalculationDto>();

                // Broker Commission

                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:BrokerCommission"]);

                var brokerCommission = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());

                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:MinimumBrokerCommission"]);

                var minBrokerCommission = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());


                var brokerCommissionAmount = brokerCommission.ChargeAmount;
                var minBrokerCommissionAmount = minBrokerCommission.ChargeAmount;

                if (brokerCommissionAmount < minBrokerCommissionAmount)
                { entity.PortfolioTransactionCharges.Add(minBrokerCommission.TransactionCharge()); }
                else
                { entity.PortfolioTransactionCharges.Add(brokerCommission.TransactionCharge()); }

                //Sebo
                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:SeboCommission"]);

                entity.PortfolioTransactionCharges.Add((await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());



                //dp
                if (isDpChargeApplicable)
                {
                    chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:DpCommission"]);

                    entity.PortfolioTransactionCharges.Add((await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                }
                #endregion

                #region Insert or update Quantity and WACC for current script in PortfolioAccountCompany, update investment amount for current PortfolioAccount & Journal Entry
                var portfolioAccountCompany = await _unitOfWork.PortfolioAccountCompanyRepository
                                                                .GetById(entity.PortfolioAccountId, entity.StockTransaction.CompanyId);

                //company traded in past
                if (portfolioAccountCompany is not null)
                {
                    //Buy stock
                    if (entity.TransactionType.TransactionNature == TransactionNature.Payable)
                    {
                        var previousInvestment = portfolioAccountCompany.WACC * portfolioAccountCompany.Quantity;
                        var newInvestment = entity.StockTransaction.Amount + entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                        //INX Payable during Buy stock
                        entity.PortfolioAccount.Payable += newInvestment;

                        journalEntry.Credit = newInvestment;

                        portfolioAccountCompany.Quantity += entity.StockTransaction.Quantity;
                        entity.PortfolioAccount.InvestmentAmount -= newInvestment;
                        portfolioAccountCompany.WACC = (previousInvestment + newInvestment) / portfolioAccountCompany.Quantity;
                    }
                    //Sell stock
                    else if (entity.TransactionType.TransactionNature == TransactionNature.Receivable)
                    {
                        //no stocks left
                        if (portfolioAccountCompany.Quantity - entity.StockTransaction.Quantity <= 0)
                            throw new StockNotInPossessionException();

                        portfolioAccountCompany.Quantity -= entity.StockTransaction.Quantity;
                        var previousInvestment = portfolioAccountCompany.WACC * portfolioAccountCompany.Quantity;
                        var previousCostForCurrentQuantity = portfolioAccountCompany.WACC * entity.StockTransaction.Quantity;
                        var newReturn = entity.StockTransaction.Amount - entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);

                        #region capital gain tax
                        var profitAmount = newReturn - previousCostForCurrentQuantity;
                        if (profitAmount > 0)
                        {
                            chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:CGT"]);
                            chargeCalculationDto.AmountForCharge = profitAmount;
                            var cgtAmount = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());
                            entity.PortfolioTransactionCharges.Add((cgtAmount).TransactionCharge());
                            newReturn -= cgtAmount.ChargeAmount;
                        }
                        #endregion

                        journalEntry.Debit = newReturn;

                        entity.PortfolioAccount.InvestmentAmount += newReturn;

                        //INX Receivable during Sell stock
                        entity.PortfolioAccount.Receivable += newReturn;
                        portfolioAccountCompany.WACC = portfolioAccountCompany.Quantity == 0
                                                        ? 0
                                                        : (previousInvestment - newReturn) / portfolioAccountCompany.Quantity;
                    }

                    _unitOfWork.PortfolioAccountCompanyRepository.Update(portfolioAccountCompany);
                }
                //company not traded in past
                else
                {
                    //sell stock never traded in past (obviously not in possession)
                    if (entity.TransactionType.TransactionNature == TransactionNature.Receivable)
                        throw new StockNotInPossessionException();

                    //buy stock
                    else if (entity.TransactionType.TransactionNature == TransactionNature.Payable)
                    {
                        var newInvestment = dTO.StockTransactionDTO.Amount + dTO.PortfolioTransactionChargesDTOs.Sum(x => x.ChargeAmount);
                        journalEntry.Credit = newInvestment;

                        entity.PortfolioAccount.InvestmentAmount -= newInvestment;
                        //INX Payable during Buy stock
                        entity.PortfolioAccount.Payable += newInvestment;

                        await _unitOfWork.PortfolioAccountCompanyRepository.Insert(new PortfolioAccountCompany
                        {
                            PortfolioAccountId = entity.PortfolioAccountId,
                            CompanyId = entity.StockTransaction.CompanyId,
                            Quantity = entity.StockTransaction.Quantity,
                            WACC = newInvestment / entity.StockTransaction.Quantity
                        });
                    }
                }
                #endregion
            }
            else if (entity.TransactionType.TransactionMethod == TransactionMethod.Cash
                    && entity.CashTransaction != null)
            {
                entity.StockTransaction = null;

                #region transaction charges for current transaction
                // New Charge

                var chargeCalculationDto = new ChargeCalculationDto();
                chargeCalculationDto.PortfolioAccountId = dTO.PortfolioAccountId;
                chargeCalculationDto.AmountForCharge = entity.CashTransaction.Amount;
                chargeCalculationDto.PortfolioProductId = entity.PortfolioAccount.PortfolioProductId;
                chargeCalculationDto.ClientType = typeOfClient;
                chargeCalculationDto.TransactionTypeId = entity.TransactionTypeId;
                chargeCalculationDto.ChargeFrom = entity.TransactionDate.Date;
                chargeCalculationDto.TotalAmount = entity.CashTransaction.Amount;
                chargeCalculationDto.AmcRate = entity.PortfolioAccount.Amc;
                var fiscalYear = await _fiscalYearService.GetFiscalYear(entity.TransactionDate.Date);
                chargeCalculationDto.ChargeTo = fiscalYear.FirstOrDefault().EndDate;
                var ChargeRateDetails = await _unitOfWork.PortfolioTransactionChargesRepository.GetChargeRateDetail(chargeCalculationDto).ToListAsync();
                foreach (var chargeRate in ChargeRateDetails)
                {
                    chargeCalculationDto.ChargeId = chargeRate.ChargeId;
                    entity.PortfolioTransactionCharges.Add((await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                }
                #endregion
                #region update investment amount for current PortfolioAccount and Journal Entry

                //+ve for Return(bonuses) and -ve for cash charges
                var newInvestmentOrReturn = entity.TransactionType.TransactionNature == TransactionNature.Receivable
                                            || entity.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDeposit"])
                                                ? entity.CashTransaction.Amount - entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount)
                                                : entity.TransactionType.TransactionNature == TransactionNature.Payable
                                                    ? -(entity.CashTransaction.Amount + entity.PortfolioTransactionCharges.Sum(x => x.ChargeAmount))
                                                    : 0;

                if (entity.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]))
                {
                    entity.PortfolioAccount.Payable += newInvestmentOrReturn;
                    journalEntry.Credit = newInvestmentOrReturn;
                }
                else if (entity.TransactionType.TransactionNature == TransactionNature.Payable)
                {
                    entity.PortfolioAccount.Payable += -newInvestmentOrReturn;
                    journalEntry.Credit = -newInvestmentOrReturn;
                }
                else if (entity.TransactionType.TransactionNature == TransactionNature.Receivable)
                {
                    entity.PortfolioAccount.Receivable += newInvestmentOrReturn;
                    journalEntry.Debit = newInvestmentOrReturn;
                }
                else if (entity.TransactionType.TransactionNature == TransactionNature.Payment)
                {
                    entity.PortfolioAccount.Payable -= entity.CashTransaction.Amount;
                    journalEntry.Debit = entity.CashTransaction.Amount;
                }
                else
                {
                    entity.PortfolioAccount.Receivable -= entity.CashTransaction.Amount;
                    journalEntry.Credit = entity.CashTransaction.Amount;
                }

                if (entity.TransactionType.TransactionNature == TransactionNature.Receipt
                    || entity.TransactionType.TransactionNature == TransactionNature.Payment)
                {
                    if (entity.ReferenceNumber is null)
                        throw new ReferenceNumberRequiredException();
                    var referenceTransaction = await _unitOfWork.PortfolioTransactionRepository.SelectWhereQuery(x => x.TransactionNumber == entity.ReferenceNumber)
                                                                                               .FirstOrDefaultAsync();
                    if (referenceTransaction is null)
                        throw new InvalidReferenceNumberException();
                    journalEntry.ReferencePortfolioTransactionId = referenceTransaction.Id;
                }

                entity.PortfolioAccount.InvestmentAmount += newInvestmentOrReturn;
                #endregion
            }
            journalEntry.PortfolioTransaction = entity;
            //await _journalEntryService.Insert(journalEntry);
            await _unitOfWork.SaveAsync();
            return entity.ToDTO();
        }
        public async Task<IEnumerable<PortfolioTransactionDTO>> CreateWithdraw(IEnumerable<PortfolioTransactionDTO> portfolioTransactionDto)
        {
            //var totalInvestmentTransactionType = new[] { int.Parse(_configuration["TransactionTypeIds:StockDeposit"]), int.Parse(_configuration["TransactionTypeIds:AdditionalInvestment"]), int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]) };
            //var totalInvestment = await TotalAmounByTransactionType(portfolioTransaction.PortfolioAccountId, portfolioTransaction.TransactionDate, totalInvestmentTransactionType);
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                decimal refundAmount = 0, exitLoadFee = 0;
                var entityList = new List<PortfolioTransaction>();
                foreach (var item in portfolioTransactionDto)
                {
                    var transactionType = _unitOfWork.TransactionTypeRepository.SelectWhere(t => t.IsActive);
                    var purchaseTransactionType = new[] { int.Parse(_configuration["TransactionTypeIds:StockPurchase"]) };
                    var purchaseAmount = await TotalAmounByTransactionType(item.PortfolioAccountId, item.TransactionDate, purchaseTransactionType);

                    var purchaseCharge = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] { nameof(PortfolioTransaction.PortfolioTransactionCharges) }, pt => pt.PortfolioAccountId == item.PortfolioAccountId && pt.TransactionDate <= item.TransactionDate && purchaseTransactionType.Contains(pt.TransactionTypeId) && pt.PortfolioTransactionCharges != null)).Select(pt => pt.PortfolioTransactionCharges.Sum(c => c.ChargeAmount));
                    var saleTransactionType = new[] { int.Parse(_configuration["TransactionTypeIds:StockSell"]) };
                    var salesAmount = await TotalAmounByTransactionType(item.PortfolioAccountId, item.TransactionDate, saleTransactionType);
                    var profitAmount = salesAmount - (purchaseAmount + purchaseCharge.FirstOrDefault());
                    profitAmount = profitAmount < 0 ? 0 : profitAmount;
                    var totalReceipt = _unitOfWork.PortfolioTransactionRepository.TotalReceipt(item.PortfolioAccountId);
                    var receiptAmount = totalReceipt.Where(r => r.StockTransaction != null).Select(r => r.StockTransaction.Amount).Sum(r => r);
                    receiptAmount += totalReceipt.Where(r => r.CashTransaction != null).Select(r => r.CashTransaction.Amount).Sum(r => r);
                    var totalPayment = _unitOfWork.PortfolioTransactionRepository.TotalPayment(item.PortfolioAccountId);
                    var paymentAmount = totalPayment.Where(r => r.StockTransaction != null).Select(r => r.StockTransaction.Amount).Sum(r => r);
                    paymentAmount += totalPayment.Where(r => r.CashTransaction != null).Select(r => r.CashTransaction.Amount).Sum(r => r);
                    var availableBalance = receiptAmount - paymentAmount;
                    item.TransactionTypeId = int.Parse(_configuration["TransactionTypeIds:Withdraw"]);
                    var entity = item.ToEntity();                   
                    var portfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(entity.PortfolioAccountId);
                    if (item.PortfolioTransactionChargesDTOs != null && item.PortfolioTransactionChargesDTOs.Count>0)
                    {
                        entity.TransactionTypeId = int.Parse(_configuration["TransactionTypeIds:ChargesRefund"]);
                        portfolioAccount.AvailableAmount += item.PortfolioTransactionChargesDTOs.FirstOrDefault().ChargeAmount;
                        refundAmount= item.PortfolioTransactionChargesDTOs.FirstOrDefault().ChargeAmount;
                        _unitOfWork.PortfolioAccountRepository.Update(portfolioAccount);
                        await _unitOfWork.SaveAsync();
                    }
                    else
                    {
                        ModelStateDictionary modelState = new ModelStateDictionary();
                        if (availableBalance - item.CashTransactionDTO.Amount < 0)
                        {
                            modelState.AddModelError(nameof(entity), "Available Balance is low");
                            return null;
                        }
                        if (entity.CashTransaction.Amount > profitAmount)
                        {

                            var chargeCalculationDto = new ChargeCalculationDto();
                            chargeCalculationDto.AmountForCharge = entity.CashTransaction.Amount - profitAmount;
                            chargeCalculationDto.ChargeFrom = entity.TransactionDate;
                            chargeCalculationDto.ChargeTo = portfolioAccount.ExpiryDate;
                            chargeCalculationDto.ClientType = portfolioAccount.PortfolioAccountNumber.Contains("IND")
                                ? ClientType.Individual
                                : ClientType.Institution;
                            chargeCalculationDto.TransactionTypeId = entity.TransactionTypeId;
                            chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:ExitLoadFee"]);
                            chargeCalculationDto.PortfolioAccountId = entity.PortfolioAccountId;
                            chargeCalculationDto.PortfolioProductId = portfolioAccount.PortfolioProductId;
                            chargeCalculationDto.AmcRate = portfolioAccount.Amc;
                            var chargeAmount = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());
                            var chargeTransactionDto = new PortfolioTransactionCharge
                            {
                                ChargeRateId = chargeAmount.ChargeRateId,
                                ChargeAmount = chargeAmount.ChargeAmount,
                            };
                            entity.PortfolioTransactionCharges.Add(chargeTransactionDto);
                            portfolioAccount.AvailableAmount -= item.CashTransactionDTO.Amount;
                            portfolioAccount.InvestmentAmount -= item.CashTransactionDTO.Amount;
                            exitLoadFee = chargeTransactionDto.ChargeAmount;
                            _unitOfWork.PortfolioAccountRepository.Update(portfolioAccount);
                            await _unitOfWork.SaveAsync();
                        }
                        entityList.Add(entity);
                    }

                    await _unitOfWork.PortfolioTransactionRepository.Insert(entity);
                    await _unitOfWork.SaveAsync();
                    if(refundAmount>exitLoadFee)
                    {
                        ModelStateDictionary modelState = new ModelStateDictionary();
                        modelState.AddModelError(nameof(entity), "Refund amount must be less than exit load fee");
                        return null;
                    }
                    
                }
                await _unitOfWork.CommitAsync();
                return entityList.ConvertAll(x=>x.ToDTO());
            }
            catch(Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


        public async Task<decimal> TotalAmounByTransactionType(int portfolioAccountId, DateTime upto, int[] transactionType)
        {
            var include = new[] { nameof(StockTransaction), nameof(CashTransaction) };
            var transactions = await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(include, pt => pt.PortfolioAccountId == portfolioAccountId && pt.TransactionDate <= upto && transactionType.Contains(pt.TransactionTypeId));
            var totalAmount = transactions.Where(x => x.StockTransaction != null).Select(x => x.StockTransaction.Amount).Sum(x => x);
            totalAmount += transactions.Where(x => x.CashTransaction != null).Select(x => x.CashTransaction.Amount).Sum(x => x);
            return totalAmount;
        }

        public async Task<PortfolioTransactionChargeDTO> CalculateExitLoadFee(InvestmentTransactionModel investmentTransactionModel)
        {
            var purchaseTransactionType = new[] { int.Parse(_configuration["TransactionTypeIds:StockPurchase"]) };
            var purchaseAmount = await TotalAmounByTransactionType(investmentTransactionModel.PortfolioAccountId, investmentTransactionModel.TransactionDate, purchaseTransactionType);

            var purchaseCharge = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] { nameof(PortfolioTransaction.PortfolioTransactionCharges) }, pt => pt.PortfolioAccountId == investmentTransactionModel.PortfolioAccountId && pt.TransactionDate <= investmentTransactionModel.TransactionDate && purchaseTransactionType.Contains(pt.TransactionTypeId) && pt.PortfolioTransactionCharges != null)).Select(pt => pt.PortfolioTransactionCharges.Sum(c => c.ChargeAmount));
            var saleTransactionType = new[] { int.Parse(_configuration["TransactionTypeIds:StockSell"]) };
            var salesAmount = await TotalAmounByTransactionType(investmentTransactionModel.PortfolioAccountId, investmentTransactionModel.TransactionDate, saleTransactionType);
            var profitAmount = salesAmount - (purchaseAmount + purchaseCharge.FirstOrDefault());
            profitAmount = profitAmount < 0 ? 0 : profitAmount;
            var portfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(investmentTransactionModel.PortfolioAccountId);
            var chargeCalculationDto = new ChargeCalculationDto();
            chargeCalculationDto.AmountForCharge = investmentTransactionModel.Amount - profitAmount;
            chargeCalculationDto.ChargeFrom = investmentTransactionModel.TransactionDate;
            chargeCalculationDto.ChargeTo = portfolioAccount.ExpiryDate;
            chargeCalculationDto.ClientType = portfolioAccount.PortfolioAccountNumber.Contains("IND")
                ? ClientType.Individual
                : ClientType.Institution;
            chargeCalculationDto.TransactionTypeId = investmentTransactionModel.TransactionTypeId;
            chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:ExitLoadFee"]);
            chargeCalculationDto.PortfolioAccountId = investmentTransactionModel.PortfolioAccountId;
            chargeCalculationDto.PortfolioProductId = portfolioAccount.PortfolioProductId;
            chargeCalculationDto.AmcRate = portfolioAccount.Amc;
            var chargeAmount = await _chargeCalculationService.ChargeCalculation(chargeCalculationDto.ToNewObject());
            var chargeTransactionDto = new PortfolioTransactionChargeDTO
            {
                ChargeRateId = chargeAmount.ChargeRateId,
                ChargeAmount = chargeAmount.ChargeAmount,
            };
            return chargeTransactionDto;
        }
    }
}
