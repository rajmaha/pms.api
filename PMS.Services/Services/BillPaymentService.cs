using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using PMS.Data.Migrations;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IBillPaymentService
    {
        Task<IEnumerable<BillPaymentDto>> SaveBillPayment(IEnumerable<BillPaymentDto> billPaymentDtos, bool? CreateJournal);
        Task<BillPaymentDto> UpdateBillPayment(int id, BillPaymentDto billPaymentDto);
        Task<PagedObject<BillPaymentDto>> GetBillPayment(BillPaymentFilterModel model);
        Task<BillPaymentDto> GetBillPaymentById(int id);
        Task<bool> DeleteBillPayment(int billId, string deleteRemarks);
        Task<ModelStateDictionary> CheckRemaingAmountValidation(IEnumerable<BillPaymentDto> billPaymentDtos);
    }
    public class BillPaymentService : IBillPaymentService
    {
        public BillPaymentService(IUnitOfWork unitOfWork,
                                  IDataCollectionMapping dataCollectionMapping,
                                  IPortfolioTransactionService portfolioTransactionService,
                                  IConfiguration configuration,
                                  IVoucherDetailService voucherDetailService,
                                  IVoucherService voucherService,
                                  IAccountHeadService accountHeadService,
                                  IApplicationUserService applicationUserService,
                                  IDeleteHistoryService deleteHistoryService,
                                  IUpdateHistoryService<BillPayment> updateHistoryService
                                  )
        {
            _unitofWork = unitOfWork;
            _dataCollectionMapping = dataCollectionMapping;
            _portfolioTransactionService = portfolioTransactionService;
            _configuration = configuration;
            _applicationUserService = applicationUserService;
            _deleteHistoryService = deleteHistoryService;
            _updateHistoryService = updateHistoryService;
            _voucherDetailService = voucherDetailService;
            _accountHeadService = accountHeadService;
            _voucherService = voucherService;
        }

        private IUnitOfWork _unitofWork;
        private readonly IDataCollectionMapping _dataCollectionMapping;
        private readonly IPortfolioTransactionService _portfolioTransactionService;
        private readonly IConfiguration _configuration;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IUpdateHistoryService<BillPayment> _updateHistoryService;
        private readonly IVoucherDetailService _voucherDetailService;
        private readonly IAccountHeadService _accountHeadService;
        private readonly IVoucherService _voucherService;



        public async Task<PagedObject<BillPaymentDto>> GetBillPayment(BillPaymentFilterModel model)
        {
            try
            {
                var includes = new[]
                {
                    $"{nameof(BillPayment.Bank)}",
                    $"{nameof(BillPayment.Bill)}.{nameof(Bill.Broker)}",
                    $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                    $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}"
                };
                Expression<Func<BillPayment, bool>> expression = x => (!model.From.HasValue || x.Bill.BillDate.Date >= model.From.Value.Date)
                                                                      && (!model.StockDirection.HasValue || x.Bill.StockDirection == model.StockDirection)
                                                                      && (!model.To.HasValue || x.Bill.BillDate.Date <= model.To.Value.Date)
                                                                      && (!model.PortfolioAccountId.HasValue || x.Bill.PortfolioAccountId == model.PortfolioAccountId)
                                                                      && (string.IsNullOrWhiteSpace(model.BillNumber) || EF.Functions.Like(x.Bill.BillNumber, $"%{model.BillNumber}%"))
                                                                      && (!model.BrokerId.HasValue || x.Bill.BrokerId == model.BrokerId)
                                                                      && (!model.PaymentMethod.HasValue || x.PaymentMethod == model.PaymentMethod) && x.IsActive == true;
                var pagedResult = await _unitofWork.BillPaymentRepository.SelectWhereIncludeQuery(includes, expression)
                                                                    .PageAsync(model.PageSize, model.PageNumber);

                return new PagedObject<BillPaymentDto>(pagedResult.Contents.ConvertAll(x =>
                {
                    var dto = x.ToDTO();
                    dto.BankDto = _dataCollectionMapping.GetBankDto(x.Bank);
                    return dto;
                }), pagedResult.TotalPages, pagedResult.CurrentPage);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<BillPaymentDto>> SaveBillPayment(IEnumerable<BillPaymentDto> billPaymentDtos, bool? CreateJournal)
        {
            var outerTransaction = _unitofWork.CurrentTransaction;
            if (outerTransaction is null)
                await _unitofWork.BeginTransactionAsync();
            try
            {
                if (!CreateJournal.HasValue || CreateJournal == true)
                    billPaymentDtos.ToList().ForEach(x => x.CreateJournal = true);

                var billPayment = billPaymentDtos.Select(x => x.ToEntity());
                #region 1 payment transaction with bill reference type for each bill
                var billIdList = billPayment.Select(bp => bp.BillId).ToList();
                //Journal entry required here
                var includes = new[]
                {
                    nameof(Bill.Broker),
                    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioAccount.AccountHead)}"
                };
                Expression<Func<Bill, bool>> expression = bill => billIdList.Contains(bill.Id);
                var payableOrReceivableBills = await _unitofWork.BillRepository.SelectWhereIncludeWithTracking(includes, expression);

                var billPaymentTransactions = payableOrReceivableBills.ToList().ConvertAll(payableOrReceivableBill => new PortfolioTransaction
                {
                    PortfolioAccountId = payableOrReceivableBill.PortfolioAccountId,
                    TransactionTypeId = payableOrReceivableBill.StockDirection == StockDirection.Buy
                                            ? int.Parse(_configuration["TransactionTypeIds:StockPurchasePayment"])
                                            : int.Parse(_configuration["TransactionTypeIds:StockSellReceipt"]),
                    ReferenceNumber = payableOrReceivableBill.BillNumber,
                    ReferenceType = Entity.ReferenceType.Bill,
                    TransactionDate = DateTime.Now.ToNepalTime(),
                    CashTransaction = new CashTransaction
                    {
                        Amount = billPayment.FirstOrDefault(bp => bp.BillId == payableOrReceivableBill.Id).Amount
                    }
                });
                #endregion

                #region journal
                //Journal entry Start
                if (!CreateJournal.HasValue || CreateJournal == true)
                    await JournalCreate(billPaymentDtos, payableOrReceivableBills);
                // Journal Entry End
                #endregion

                await _portfolioTransactionService.AddRange(billPaymentTransactions);

                //DCR payable amount of portfolioAccount associated with each bill SA
                foreach (var bill in payableOrReceivableBills)
                {
                    if (bill.StockDirection == StockDirection.Buy)
                        bill.PortfolioAccount.Payable -= billPayment.FirstOrDefault(bp => bp.BillId == bill.Id).Amount;
                    else if (bill.StockDirection == StockDirection.Sell)
                        bill.PortfolioAccount.Receivable -= billPayment.FirstOrDefault(bp => bp.BillId == bill.Id).Amount;
                }

                await _unitofWork.BillPaymentRepository.AddRange(billPayment);
                await _unitofWork.SaveAsync();
                if (outerTransaction is null)
                    await _unitofWork.CommitAsync();
                return billPayment.Select(x => x.ToDTO());
            }
            catch (Exception ex)
            {
                await _unitofWork.RollbackAsync();
                throw;
            }
        }

        private async Task JournalCreate(IEnumerable<BillPaymentDto> billPaymentDtos, IEnumerable<Bill> payableOrReceivableBills)
        {
            foreach (var transaction in billPaymentDtos)
            {
                var billDetail = payableOrReceivableBills.FirstOrDefault(x => x.Id == transaction.BillId);
                VoucherDto voucherDto = new VoucherDto();
                voucherDto.Amount = transaction.Amount;
                voucherDto.JournalVoucherType = TransactionNature.Payment;
                if (payableOrReceivableBills.FirstOrDefault().StockDirection == StockDirection.Buy)
                    voucherDto.JournalVoucherType = TransactionNature.Receipt;
                voucherDto.ReferenceNo = billDetail.BillNumber;
                voucherDto.TransactionDate = transaction.Date;
                voucherDto.IsActive = true;
                voucherDto.VoucherDetails = new List<VoucherDetailsDto>();
                var NabilInvestment = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                string BrokerName = billDetail.Broker?.BrokerName;
                string BrokerNo = billDetail.Broker?.BrokerNo;
                string customerName = billDetail.PortfolioAccount.Client.FullName();
                var FromAccountHeadId = billDetail.Broker != null ? billDetail.Broker.AccountHeadId : NabilInvestment;
                var ToAccountHead = billDetail.PortfolioAccount.AccountHead;



                string narration = "";

                if (payableOrReceivableBills.FirstOrDefault().StockDirection == StockDirection.Sell)
                {
                    narration = $@"Receipt of amount {transaction.Amount} of bill No {voucherDto.ReferenceNo} to { customerName} ({ billDetail.PortfolioAccount.PortfolioAccountNumber})";
                    if (!string.IsNullOrEmpty(BrokerName))
                        narration += $@" from { BrokerName} ({ BrokerNo})";
                }
                else
                {
                    narration = $@"Payment of amount {transaction.Amount} of bill No {voucherDto.ReferenceNo} from {customerName}";
                    if (!string.IsNullOrEmpty(BrokerName))
                        narration += $"({billDetail.PortfolioAccount.PortfolioAccountNumber}) to {BrokerName} ({BrokerNo})";
                }

                if (!string.IsNullOrEmpty(transaction.ChequeNo))
                {
                    var Bank = (await _unitofWork.BankRepository.GetById(transaction.BankId));
                    //   transaction.BankAccountNo = Bank.fir;

                    narration += $" from Bank {Bank.BankName} through cheque {transaction.ChequeNo}";
                }
                else if (!string.IsNullOrEmpty(transaction.CashReceiptNo))
                    narration += $" through Receipt No {transaction.CashReceiptNo}";
                else if (!string.IsNullOrEmpty(transaction.PaidBy))
                {
                    narration += $" by {transaction.PaidBy}";
                }


                var AccountHeadFromInfo = await _accountHeadService.GetAccountHeadById(FromAccountHeadId ?? 0);

                var voucherDetailDto = new VoucherDetailsDto();
                voucherDetailDto.Narration = narration;
                voucherDetailDto.FloorSheetImportId = null;
                voucherDetailDto.BillNo = billDetail.BillNumber;
                voucherDetailDto.IsActive = true;

                //Payment Dr
                if (payableOrReceivableBills.FirstOrDefault().StockDirection == StockDirection.Buy)
                {
                    voucherDetailDto.AccountHeadId = ToAccountHead.Id;
                    voucherDetailDto.DrAmount = voucherDto.Amount;
                    voucherDetailDto.CrAmount = 0;
                    voucherDetailDto.AccountCode = ToAccountHead.AccountCode;
                    voucherDetailDto.AccountName = ToAccountHead.Name;
                    voucherDetailDto.ClientId = ToAccountHead.ClientId;
                }
                // Receipt Cr              
                else
                {
                    voucherDetailDto.AccountHeadId = FromAccountHeadId.HasValue ? FromAccountHeadId.Value : 0;
                    voucherDetailDto.DrAmount = voucherDto.Amount;
                    voucherDetailDto.CrAmount = 0;
                    voucherDetailDto.AccountCode = AccountHeadFromInfo.AccountCode;
                    voucherDetailDto.AccountName = AccountHeadFromInfo.Name;
                    voucherDetailDto.ClientId = AccountHeadFromInfo.ClientId;
                }
                voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());




                // Payment Cr
                if (payableOrReceivableBills.FirstOrDefault().StockDirection == StockDirection.Buy)
                {
                    voucherDetailDto.AccountHeadId = FromAccountHeadId.HasValue ? FromAccountHeadId.Value : 0;
                    voucherDetailDto.DrAmount = 0;
                    voucherDetailDto.CrAmount = voucherDto.Amount;
                    voucherDetailDto.AccountCode = AccountHeadFromInfo.AccountCode;
                    voucherDetailDto.AccountName = AccountHeadFromInfo.Name;
                    voucherDetailDto.ClientId = AccountHeadFromInfo.ClientId;
                }

                // Receipt Dr
                else
                {
                    voucherDetailDto.AccountHeadId = ToAccountHead.Id;
                    voucherDetailDto.DrAmount = 0;
                    voucherDetailDto.CrAmount = voucherDto.Amount;
                    voucherDetailDto.AccountCode = ToAccountHead.AccountCode;
                    voucherDetailDto.AccountName = ToAccountHead.Name;
                    voucherDetailDto.ClientId = ToAccountHead.ClientId;
                }

                voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());
                await _voucherDetailService.CreateVoucher(voucherDto);
            }
        }

        public async Task<BillPaymentDto> GetBillPaymentById(int id)
        {
            try
            {
                //  var result = await _unitofWork.BillPaymentRepository.GetById(id);
                var result = (await _unitofWork.BillPaymentRepository.SelectWhere(x => x.Id == id && x.IsActive == true)).SingleOrDefault();
                return result.ToDTO();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<BillPaymentDto> UpdateBillPayment(int id, BillPaymentDto billPaymentDto)
        {
            try
            {
                await _unitofWork.BeginTransactionAsync();
                var billPayment = await _unitofWork.BillPaymentRepository.GetById(id);

                var OldData = billPayment;

                billPayment.Date = billPaymentDto.Date;
                billPayment.Amount = billPaymentDto.Amount;
                billPayment.PaymentMethod = billPaymentDto.PaymentMethod;
                billPayment.ChequeNo = billPaymentDto.ChequeNo;
                billPayment.ChequeDate = billPaymentDto.ChequeDate;
                billPayment.BankAccountNo = billPaymentDto.BankAccountNo;
                billPayment.BankId = billPaymentDto.BankId;
                billPayment.PaidBy = billPaymentDto.PaidBy;
                _unitofWork.BillPaymentRepository.Update(billPayment);
                var NewData = billPayment;//after entitychanged

                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.BillPayment, id, OldData, NewData, null);//oldData & New Data in jsonstring format
                await _unitofWork.SaveAsync();
                await _unitofWork.CommitAsync();
                return billPayment.ToDTO();
            }
            catch (Exception ex)
            {
                await _unitofWork.RollbackAsync();
                throw ex;
            }
        }

        public async Task<bool> DeleteBillPayment(int billId, string deleteRemarks)
        {
            try
            {
                await _unitofWork.BeginTransactionAsync();
                var billPayment = await _unitofWork.BillPaymentRepository.GetById(billId);
                if (billPayment is null)
                    return false;
                billPayment.IsActive = false;
                _unitofWork.BillPaymentRepository.Update(billPayment);

                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.BillPayment, billId, deleteRemarks);
                await _unitofWork.SaveAsync();
                await _unitofWork.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await _unitofWork.RollbackAsync();
                throw;
            }

        }
        public async Task<ModelStateDictionary> CheckRemaingAmountValidation(IEnumerable<BillPaymentDto> billPaymentDtos)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            foreach (var billPayment in billPaymentDtos)
            {
                //billNetpayment
                var BillNetAmount = (await _unitofWork.BillRepository.SelectWhere(x => x.IsActive && x.Id == billPayment.BillId)).Select(x => x.NetAmount).SingleOrDefault();
                //Paid bill Amount
                var BillPaidAmount = (await _unitofWork.BillPaymentRepository.SelectWhere(x => x.IsActive && x.BillId == billPayment.BillId)).Sum(x => x.Amount);
                if (billPayment.Amount > BillNetAmount - BillPaidAmount)//Amount greater than remaining amount then error
                    modelState.AddModelError("", "Cannot Pay Bill! Check Amount !");
            }
            return modelState;
        }

    }
}
