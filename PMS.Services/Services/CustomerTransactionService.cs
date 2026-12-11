using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface ICustomerTransactionService
    {
        Task<int> TransactionBulkInsert(List<OrderMappingDto> dtos);
        Task<LegacyBillDto> GenerateBill(BillingDto billingDto);

        Task<int> RevertTransaction(List<OrderMappingDto> dto);
    }
    public class CustomerTransactionService : ICustomerTransactionService
    {
        private readonly IChargeSetupService _chargeSetupService;
        private readonly GetCommissionRate _getCommissionRate;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateConverterService _dateConverterService;
        private readonly IBillService _billService;
        private readonly IFiscalYearService _fiscalYearService;
        private readonly IChargeCalculationService _chargeCalcualtionService;
        private readonly PortfolioTransactionDescriptionGenerator _particularsGenerator;
        private readonly IConfiguration _configuration;

        public CustomerTransactionService(IChargeSetupService chargeSetupService,
                                          IUnitOfWork unitOfWork,
                                          IConfiguration configuration,
                                          IDateConverterService dateConverterService,
                                          IBillService billService,
                                          IFiscalYearService fiscalYearService,
                                          IChargeCalculationService chargeCalcualtionService)
        {
            _chargeSetupService = chargeSetupService;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _dateConverterService = dateConverterService;
            _billService = billService;
            _fiscalYearService = fiscalYearService;
            _chargeCalcualtionService = chargeCalcualtionService;
            _getCommissionRate = new GetCommissionRate();
            _particularsGenerator = new PortfolioTransactionDescriptionGenerator(_unitOfWork);
        }


        public async Task<LegacyBillDto> GenerateBill(BillingDto billingDto)
        {
            var transactions = await _unitOfWork.PortfolioTransactionRepository.SelectWhereIncludeWithTracking(new[]
            {
                nameof(PortfolioTransaction.TransactionType),
                nameof(PortfolioTransaction.PortfolioAccount),
                $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
                $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.BrokerClientCodes)}",
                $"{nameof(PortfolioTransaction.PortfolioTransactionCharges)}.{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}"
            }, x => x.StockTransaction != null
                    && x.TransactionType.TransactionMethod == TransactionMethod.Stock
                    && x.PortfolioAccountId == billingDto.PortfolioAccountId
                    && x.TransactionType.TransactionNature == (TransactionNature)billingDto.StockDirection
                    && x.TransactionDate.Date == billingDto.TransactionDate.Date
                    && ((x.PortfolioAccount.Client.BrokerClientCodes.Any(x => x.BrokerId == billingDto.BrokerId))));
            if (transactions?.Any() != true)
                return null;

            DateTime dateAD = billingDto.TransactionDate;
            var direction = billingDto.StockDirection == StockDirection.Buy ? "Buy" : "Sell";


            List<BillTransactionDto> lstbillTransactionDtos = transactions.ToList().ConvertAll(x =>
            {
                var CommissionAmount = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(_configuration["ChargeIds:MinimumBrokerCommission"])
                                                                              || x.ChargeRate.ChargeId == int.Parse(_configuration["ChargeIds:BrokerCommission"]))
                                                                    .Sum(x => x.ChargeAmount);
                var SeboCommission = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(_configuration["ChargeIds:SeboCommission"]))
                                                                  .Sum(y => y.ChargeAmount);
                var dpCommission = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(_configuration["ChargeIds:DpCommission"]))
                                                                  .Sum(y => y.ChargeAmount);
                var CGT = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(_configuration["ChargeIds:CGT"])).Sum(y => y.ChargeAmount);
                var effectiveAmount = (billingDto.StockDirection == StockDirection.Sell)
                                        ? x.StockTransaction.Amount - CommissionAmount - SeboCommission - dpCommission - CGT
                                        : x.StockTransaction.Amount + CommissionAmount + SeboCommission + dpCommission;

                return new BillTransactionDto
                {
                    TransactionNo = x.TransactionNumber,
                    CompanyName = x.StockTransaction.Company.Name,
                    Qty = (int)x.StockTransaction.Quantity,
                    Rate = x.StockTransaction.Rate,
                    Amount = x.StockTransaction.Amount,
                    CommissionRate = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(_configuration["ChargeIds:MinimumBrokerCommission"])
                                                                              || x.ChargeRate.ChargeId == int.Parse(_configuration["ChargeIds:BrokerCommission"]))
                                                                         .FirstOrDefault().ChargeRate.Rate,
                    CommissionAmount = CommissionAmount,
                    DpAmount = dpCommission,
                    SeboCommission = SeboCommission,
                    CGT = CGT,
                    EffectiveRate = effectiveAmount / x.StockTransaction.Quantity,

                    Total = effectiveAmount
                };
            });

            var typeOfClient = transactions.FirstOrDefault().PortfolioAccount.PortfolioAccountNumber.Contains("IND")
                    ? ClientType.Individual
                    : ClientType.Institution;

            var shareAmount = lstbillTransactionDtos.Sum(x => x.Amount);
            var shareQuantity = lstbillTransactionDtos.Sum(x => x.Qty);
            var brokerCommissionAmount = lstbillTransactionDtos.Sum(x => x.CommissionAmount);
            var seboCommissionAmount = lstbillTransactionDtos.Sum(x => x.SeboCommission);
            var dpCommissionAmount = lstbillTransactionDtos.Sum(x => x.DpAmount);
            var cgtAmount = lstbillTransactionDtos.Sum(x => x.CGT);
            var netAmount = lstbillTransactionDtos.Sum(x => x.Total);
            LegacyBillDto billDto = new LegacyBillDto();
            var portfolioAccount = transactions.FirstOrDefault().PortfolioAccount;
            var portfolioAccountDto = portfolioAccount.ToDTO();
            billDto.Name = portfolioAccountDto.ClientName;
            billDto.ClientCode = portfolioAccount.Client.BrokerClientCodes.FirstOrDefault(x => x.BrokerId == billingDto.BrokerId).ClientCode;
            billDto.AccountCode = portfolioAccountDto.PortfolioAccountNumber;
            billDto.BillNumber = "123";
            billDto.BuySell = direction == "Buy" ? "Purchased" : "Sales";
            billDto.BillDate = dateAD.ToString();
            billDto.ShareAmount = shareAmount;
            billDto.ShareQty = shareQuantity;
            billDto.SeboCommission = seboCommissionAmount;
            billDto.CommissionAmount = brokerCommissionAmount;
            billDto.DpAmount = dpCommissionAmount;
            billDto.CGT = lstbillTransactionDtos.Sum(x => x.CGT);
            billDto.AmountInWords = netAmount.GenerateAmountInWords();
            billDto.BillTransactionDtos = lstbillTransactionDtos;
            if (direction == "Buy")
            {
                billDto.NetReceivableAmount = netAmount;
            }
            else
            {
                billDto.NetPayableAmount = netAmount;
            }

            billDto.ClearanceDate = dateAD.ToString();

            var bill = new Bill
            {
                PortfolioAccountId = portfolioAccount.Id,
                StockDirection = billingDto.StockDirection,
                DpAmount = dpCommissionAmount,
                CGTAmount = cgtAmount,
                BrokerCommissionAmount = brokerCommissionAmount,
                SeboCommissionAmount = seboCommissionAmount,
                TotalAmount = shareAmount,
                TotalQuantity = shareQuantity,
                NetAmount = netAmount,
                PortfolioTransactions = transactions.ToList(),
                BillStatus = BillStatus.Generated
            };

            return billDto;

            #region old version
            //int isDpADD = 0, Qty = 0, i = 0, totCompany = 0, companyid = 0;
            //string isBuySell = "Buy"; float Rate = 0; decimal _dpAmt = 1, Amount = 1, capiTalGainTax = 0;
            //decimal indCGT = 0.005M, insCGT = 0.1M;

            //foreach (var item in transactions)
            //{

            //    if (companyid != item.CompanyId)
            //    {
            //        i = 0;
            //        totCompany++;
            //    }

            //    companyid = item.CompanyId;

            //    if (companyid != 0 && i == 0)
            //    {
            //        isDpADD = 1;
            //    }
            //    else
            //    {
            //        isDpADD = 0;
            //    }

            //    Rate = Convert.ToSingle(item.StockTransaction.Rate);
            //    Qty = (int)item.StockTransaction.Quantity;
            //    Amount = Convert.ToDecimal(Qty * Rate);


            //    var BrokerCommissionRate = await _chargeSetupService.GetCharge(7);
            //    var resBcr = _getCommissionRate.GetRate(BrokerCommissionRate, "bcr", Amount, dateAD, typeOfClient);


            //    var SeboCommissionRate = await _chargeSetupService.GetCharge(8);
            //    var resSebo = _getCommissionRate.GetRate(SeboCommissionRate, "scr", 0, dateAD, typeOfClient);


            //    var DpCharge = await _chargeSetupService.GetCharge(9);
            //    var resDp = _getCommissionRate.GetRate(DpCharge, "dp", 0, dateAD, typeOfClient);
            //    _dpAmt = resDp.Item1;


            //    decimal brokerCommission = Amount * resBcr.Item1;

            //    decimal seboCommission = Amount * resSebo.Item1;

            //    var billAmt = 0.0M;

            //    if (isBuySell == "Buy")
            //    {
            //        billAmt = _customerTransactionAmountCalculate.Calculate(Amount, brokerCommission, seboCommission, resDp.Item1, "secondary", isDpADD, isBuySell, 0);
            //    }
            //    else
            //    {
            //        if (typeOfClient == ClientType.Institution)
            //        {
            //            capiTalGainTax = item.PortfolioAccount.PortfolioAccountCompanies.FirstOrDefault(x => x.CompanyId == item.CompanyId).WACC * insCGT;

            //        }
            //        else
            //        {
            //            capiTalGainTax = capiTalGainTax * indCGT;
            //        }

            //        billAmt = _customerTransactionAmountCalculate.Calculate(Amount, brokerCommission, seboCommission, resDp.Item1, "secondary", isDpADD, isBuySell, capiTalGainTax);
            //    }


            //    BillTransactionDto billTransactionDto = new BillTransactionDto();

            //    billTransactionDto.TransactionNo = item.StockTransaction.TransactionNumber;
            //    billTransactionDto.CompanyName = item.Company.Name.ToString();
            //    billTransactionDto.Qty = Qty;
            //    billTransactionDto.Rate = Rate;
            //    billTransactionDto.Amount = Amount;
            //    billTransactionDto.CommissionRate = Convert.ToSingle(resBcr.Item1 * 100);
            //    billTransactionDto.CommissionAmount = brokerCommission;
            //    billTransactionDto.NTAmount = 0;
            //    billTransactionDto.SeboCommission = seboCommission;
            //    billTransactionDto.EffectiveRate = Convert.ToSingle(billAmt / Qty);
            //    billTransactionDto.Total = billAmt;

            //    lstbillTransactionDtos.Add(billTransactionDto);

            //    i = 1;
            //}

            //var _shareAmt = lstbillTransactionDtos.Sum(x => x.Amount);
            //var _shareQty = lstbillTransactionDtos.Sum(x => x.Qty);
            //var _seboComm = lstbillTransactionDtos.Sum(x => x.SeboCommission);
            //var _commAmt = lstbillTransactionDtos.Sum(x => x.CommissionAmount);
            //var _netRevAmt = lstbillTransactionDtos.Sum(x => x.Total);

            //BillDto billDto = new BillDto();
            //var portfolioAccount = transactions.FirstOrDefault().PortfolioAccount;
            //var portfolioAccountDto = portfolioAccount.ToDTO();
            //billDto.Name = portfolioAccountDto.CustomerName;
            //billDto.ClientCode = typeOfClient == ClientType.Individual
            //                        ? portfolioAccount.Customer.BrokerClientCodes.FirstOrDefault(x => x.BrokerId == brokerId).ClientCode
            //                        : portfolioAccount.Institution.BrokerClientCodes.FirstOrDefault(x => x.BrokerId == brokerId).ClientCode;
            //billDto.AccountCode = portfolioAccountDto.PortfolioAccountNumber;
            //billDto.BuyBillNumber = "123";
            //billDto.BuySell = isBuySell == "Buy" ? "Purchased" : "Sales";
            //billDto.BillDate = dateAD.ToString();
            //billDto.ShareAmount = _shareAmt;
            //billDto.ShareQty = _shareQty;
            //billDto.SeboCommission = _seboComm;
            //billDto.CommissionAmount = _commAmt;
            //billDto.NameTransferAmount = 0;
            //billDto.DPAmount = _dpAmt * totCompany;
            //billDto.AmountInWords = _netRevAmt.AmountInWords();
            //if (isBuySell == "Buy")
            //{
            //    billDto.NetReceivableamount = _netRevAmt;
            //}
            //else
            //{
            //    billDto.NetPayableAmount = _netRevAmt;
            //}

            //billDto.ClearanceDate = dateAD.ToString();
            //return billDto;
            #endregion
        }

        public async Task<int> RevertTransaction(List<OrderMappingDto> dtos)
        {
            int isDpADD = 0, i = 0, companyid = 0;
            uint Qty = 0;
            decimal Rate = 0, Amount = 1;
            string isBuySell = "Buy";
            foreach (var dto in dtos.OrderBy(x => x.FloorsheetImportDetail.StockSymbol))
            {
                //TODO convert datetime from floorsheet from BS to AD
                DateTime dateAD = _dateConverterService.NepToEng(new NepDate
                {
                    Day = dto.FloorsheetImportDetail.DateBS.Day,
                    Month = dto.FloorsheetImportDetail.DateBS.Month,
                    Year = dto.FloorsheetImportDetail.DateBS.Year
                });
                isBuySell = dto.FloorsheetImportDetail.FloorsheetImport.StockDirection == StockDirection.Buy ? "Buy" : "Sell";
                var currentCompanyId = (await _unitOfWork.CompanyRepository.SelectWhereQuery(x => x.StockSymbol == dto.FloorsheetImportDetail.StockSymbol)
                                                                           .FirstOrDefaultAsync()).Id;
                if (companyid != currentCompanyId)
                {
                    i = 0;
                }

                companyid = currentCompanyId;

                if (companyid != 0 && i == 0)
                {
                    isDpADD = 1;
                }
                else
                {
                    isDpADD = 0;
                }

                Rate = dto.FloorsheetImportDetail.Rate;
                Qty = dto.FloorsheetImportDetail.Quantity;
                Amount = Convert.ToDecimal(Qty * Rate);
                var typeOfClient = dto.PortfolioAccount.PortfolioAccountNumber.Contains("IND")
                                    ? ClientType.Individual
                                    : ClientType.Institution;

                var txn = new PortfolioTransaction()
                {
                    PortfolioAccountId = dto.PortfolioAccountId,
                    PortfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(dto.PortfolioAccountId),
                    TransactionTypeId = isBuySell == "Buy"
                                            ? int.Parse(_configuration["TransactionTypeIds:StockPurchase"])
                                            : int.Parse(_configuration["TransactionTypeIds:StockSell"])
                };

                #region transaction charges for current transaction

                // New Charges
                var fiscalYear = await _fiscalYearService.GetFiscalYear(dateAD);
                var chargeCalculationDto = new ChargeCalculationDto();
                chargeCalculationDto.AmountForCharge = dto.FloorsheetImportDetail.Amount;
                chargeCalculationDto.ChargeFrom = dateAD;
                chargeCalculationDto.ChargeTo = fiscalYear.FirstOrDefault().EndDate;
                chargeCalculationDto.ClientType = typeOfClient;
                chargeCalculationDto.TransactionTypeId = txn.TransactionTypeId;
                chargeCalculationDto.PortfolioProductId = txn.PortfolioAccount.PortfolioProductId;
                chargeCalculationDto.AmcRate = txn.PortfolioAccount.Amc;

                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:BrokerCommission"]);

                var brokerCommission = await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject());

                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:MinimumBrokerCommission"]);

                var minBrokerCommission = await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject());


                var brokerCommissionAmount = brokerCommission.ChargeAmount;
                var minBrokerCommissionAmount = minBrokerCommission.ChargeAmount;

                if (brokerCommissionAmount < minBrokerCommissionAmount)
                { txn.PortfolioTransactionCharges.Add(minBrokerCommission.TransactionCharge()); }
                else
                { txn.PortfolioTransactionCharges.Add(brokerCommission.TransactionCharge()); }

                //Sebo
                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:SeboCommission"]);

                txn.PortfolioTransactionCharges.Add((await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                //dp
                if (isDpADD > 0)
                {
                    chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:DpCommission"]);

                    txn.PortfolioTransactionCharges.Add((await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                }               
                #endregion

                #region updating PortfolioAccount payable & receivable
                if (dto.FloorsheetImportDetail.FloorsheetImport.StockDirection == StockDirection.Buy)
                {
                    txn.PortfolioAccount.Payable -= txn.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                }
                else
                {
                    txn.PortfolioAccount.Receivable -= txn.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                }
                _unitOfWork.PortfolioAccountRepository.Update(txn.PortfolioAccount);
            }
            return await _unitOfWork.SaveAsync();
            #endregion
        }



        public async Task<int> TransactionBulkInsert(List<OrderMappingDto> dtos)
        {
            int isDpADD = 0, i = 0, companyid = 0, portfolio = 0;
            uint Qty = 0;
            string isBuySell = "Buy"; decimal Rate = 0, Amount = 1;
            var transactionList = new List<PortfolioTransaction>();
            bool addDp = false;

            int dpChargeId = int.Parse(_configuration["ChargeIds:DpCommission"]);
            var todaysTransactions = new List<PortfolioTransaction>();

            foreach (var item in dtos.OrderBy(x => x.PortfolioAccountId).OrderBy(x => x.FloorsheetImportDetail.StockSymbol))
            {

                //TODO convert datetime from floorsheet from BS to AD
                DateTime dateAD = _dateConverterService.NepToEng(new NepDate
                {
                    Day = item.FloorsheetImportDetail.DateBS.Day,
                    Month = item.FloorsheetImportDetail.DateBS.Month,
                    Year = item.FloorsheetImportDetail.DateBS.Year
                });
                isBuySell = item.FloorsheetImportDetail.FloorsheetImport.StockDirection == StockDirection.Buy ? "Buy" : "Sell";


                if(portfolio != item.PortfolioAccountId)
                {
                    todaysTransactions = (await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new string[] { nameof(StockTransaction), nameof(PortfolioTransaction.PortfolioTransactionCharges)}, t => t.PortfolioAccountId == item.PortfolioAccountId && t.TransactionDate == dateAD && t.IsActive && t.PortfolioTransactionCharges.Any(c => c.ChargeRate.ChargeId == dpChargeId))).ToList();
                }
                

                
                var currentCompanyId = (await _unitOfWork.CompanyRepository.SelectWhereQuery(x => x.StockSymbol == item.FloorsheetImportDetail.StockSymbol)
                                                                           .FirstOrDefaultAsync()).Id;

                //Check for each company if dp is already charged for the company from the same broker on that day 
                if (companyid != currentCompanyId && !(todaysTransactions.Where(t => t.StockTransaction.CompanyId == currentCompanyId && t.StockTransaction.BrokerId == item.FloorsheetImportDetail.FloorsheetImport.BrokerId).Count() > 0))
                {
                    addDp = true;
                }
                else //dp charged only once
                {
                    addDp = false;
                }

                companyid = currentCompanyId;

                //if (companyid != 0 && i == 0)
                //{
                //    isDpADD = 1;
                //}
                //else
                //{
                //    isDpADD = 0;
                //}

                Rate = item.FloorsheetImportDetail.Rate;
                Qty = item.FloorsheetImportDetail.Quantity;
                Amount = Convert.ToDecimal(Qty * Rate);
                var typeOfClient = item.PortfolioAccount.ClientType;

                var portfolioAccountCompany = await _unitOfWork.PortfolioAccountCompanyRepository
                                                    .GetById(item.PortfolioAccountId, currentCompanyId);

                var txn = new PortfolioTransaction
                {
                    PortfolioAccountId = item.PortfolioAccountId,
                    PortfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(item.PortfolioAccountId),
                    TransactionNumber = item.FloorsheetImportDetail.TransactionNumber,
                    StockTransaction = new StockTransaction
                    {
                        Amount = Amount,
                        CompanyId = currentCompanyId,
                        BrokerId = item.FloorsheetImportDetail.FloorsheetImport.BrokerId,
                        Quantity = Qty,
                        Rate = Rate
                    },
                    TransactionDate = dateAD,
                    //store in app settings
                    TransactionTypeId = isBuySell == "Buy"
                                            ? int.Parse(_configuration["TransactionTypeIds:StockPurchase"])
                                            : int.Parse(_configuration["TransactionTypeIds:StockSell"])
                };

                #region transaction charges for current transaction
              
                 // New Charge Calculation -------------------------------------

                var fiscalYear = await _fiscalYearService.GetFiscalYear(dateAD);
                var PortfolioAccount = await _unitOfWork.PortfolioAccountRepository.GetById(item.PortfolioAccountId);
                var chargeCalculationDto = new ChargeCalculationDto();
                chargeCalculationDto.AmountForCharge = item.FloorsheetImportDetail.Amount;
                chargeCalculationDto.TotalAmount = item.FloorsheetImportDetail.Amount;
                chargeCalculationDto.ChargeFrom = dateAD;
                chargeCalculationDto.ChargeTo = fiscalYear.FirstOrDefault().EndDate;
                chargeCalculationDto.ClientType = typeOfClient;
                chargeCalculationDto.TransactionTypeId = txn.TransactionTypeId;
                chargeCalculationDto.PortfolioProductId = PortfolioAccount.PortfolioProductId;
                chargeCalculationDto.AmcRate = PortfolioAccount.Amc;

                // Broker Commission

                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:BrokerCommission"]);

                var brokerCommission = await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject());

                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:MinimumBrokerCommission"]);

                var minBrokerCommission = await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject());


                var brokerCommissionAmount = brokerCommission.ChargeAmount;
                var minBrokerCommissionAmount = minBrokerCommission.ChargeAmount;

                if (brokerCommissionAmount < minBrokerCommissionAmount)
                { txn.PortfolioTransactionCharges.Add(minBrokerCommission.TransactionCharge()); }
                else
                { txn.PortfolioTransactionCharges.Add(brokerCommission.TransactionCharge()); }

                //Sebo
                chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:SeboCommission"]);

                txn.PortfolioTransactionCharges.Add((await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                //dp
                if (addDp)
                {
                    chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:DpCommission"]);

                    txn.PortfolioTransactionCharges.Add((await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject())).TransactionCharge());
                }
                #endregion

                #region Insert or update Quantity and WACC for current script in PortfolioAccountCompany table and update investment amount for current PortfolioAccount
                if (portfolioAccountCompany is not null)
                {
                    if (item.FloorsheetImportDetail.FloorsheetImport.StockDirection == StockDirection.Buy)
                    {
                        var previousInvestment = portfolioAccountCompany.WACC * portfolioAccountCompany.Quantity;
                        var newInvestment = Amount + txn.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                        portfolioAccountCompany.Quantity += txn.StockTransaction.Quantity;
                        txn.PortfolioAccount.AvailableAmount -= newInvestment;
                        //INX Payable during Buy
                        txn.PortfolioAccount.Payable += newInvestment;
                        portfolioAccountCompany.WACC = (previousInvestment + newInvestment) / portfolioAccountCompany.Quantity;
                    }
                    else
                    {
                        if (portfolioAccountCompany.Quantity - txn.StockTransaction.Quantity < 0)
                            throw new Exception("Stock currently not in possession");
                        portfolioAccountCompany.Quantity -= txn.StockTransaction.Quantity;
                        var previousInvestment = portfolioAccountCompany.WACC * portfolioAccountCompany.Quantity;
                        var previousCostForCurrentQuantity = portfolioAccountCompany.WACC * txn.StockTransaction.Quantity;
                        var newReturn = txn.StockTransaction.Amount - txn.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                        #region capital gain tax
                        var profitAmount = newReturn - previousCostForCurrentQuantity;
                        if (profitAmount > 0)
                        {
                            chargeCalculationDto.ChargeId = int.Parse(_configuration["ChargeIds:CGT"]);
                            chargeCalculationDto.AmountForCharge = profitAmount;
                            var cgtAmount = await _chargeCalcualtionService.ChargeCalculation(chargeCalculationDto.ToNewObject());
                            txn.PortfolioTransactionCharges.Add((cgtAmount).TransactionCharge());
                            //var CGTRate = _getCommissionRate.GetRate(CGT, "cgt", 0, dateAD, typeOfClient);
                            //var cgtAmount = CGT.ChargeType == ChargeType.Percent
                            //                    ? profitAmount * CGTRate.Item1 / 100
                            //                    : CGTRate.Item1;
                            //txn.PortfolioTransactionCharges.Add(new PortfolioTransactionCharge
                            //{
                            //    ChargeRateId = CGTRate.Item2,
                            //    ChargeAmount = cgtAmount
                            //}); ;
                            newReturn -= cgtAmount.ChargeAmount;
                        }
                        #endregion
                        txn.PortfolioAccount.AvailableAmount += newReturn;
                        //INX Receivable during Sell
                        txn.PortfolioAccount.Receivable += newReturn;
                        portfolioAccountCompany.WACC = portfolioAccountCompany.Quantity == 0
                                                        ? 0
                                                        : (previousInvestment - newReturn) / portfolioAccountCompany.Quantity;
                    }

                    _unitOfWork.PortfolioAccountCompanyRepository.Update(portfolioAccountCompany);
                }
                else
                {
                    if (item.FloorsheetImportDetail.FloorsheetImport.StockDirection == StockDirection.Sell)
                        throw new Exception("Stock currently not in possession.");
                    var newInvestment = txn.StockTransaction.Amount + txn.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                    txn.PortfolioAccount.AvailableAmount -= newInvestment;
                    await _unitOfWork.PortfolioAccountCompanyRepository.Insert(new PortfolioAccountCompany
                    {
                        PortfolioAccountId = txn.PortfolioAccountId,
                        CompanyId = txn.StockTransaction.CompanyId,
                        Quantity = txn.StockTransaction.Quantity,
                        WACC = newInvestment / txn.StockTransaction.Quantity
                    });
                    await _unitOfWork.SaveAsync();
                }
                #endregion

                #region Journal Entry
                var journalEntry = new JournalEntry();
                if (isBuySell == "Buy")
                {
                    journalEntry.JournalVoucherType = TransactionNature.Payable;
                    journalEntry.Credit = txn.StockTransaction.Amount + txn.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                }
                else
                {
                    journalEntry.JournalVoucherType = TransactionNature.Receivable;
                    journalEntry.Debit = txn.StockTransaction.Amount - txn.PortfolioTransactionCharges.Sum(x => x.ChargeAmount);
                }
                journalEntry.PortfolioTransaction = txn;
                journalEntry.Particulars = await _particularsGenerator.GenerateDescription(journalEntry);
                txn.JournalEntry = journalEntry;
                #endregion

                transactionList.Add(txn);
                i = 1;
            }
            await _unitOfWork.PortfolioTransactionRepository.AddRange(transactionList);
            return await _unitOfWork.SaveAsync();

        }
    }
}
