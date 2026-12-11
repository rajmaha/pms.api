using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IReceiptServices
    {
        public Task<IEnumerable<TransactionTypeDto>> GetReceiptType();
        public Task<ReceiptDto> SaveReceipt(ReceiptDto dto);
        public Task<PagedObject<ReceiptDto>> GetReceipt(ReceiptFilterModel filter);
        public Task<bool> DeleteReceipt(int id, string deleteRemarks);
        public Task<ReceiptDto> UpdateReceipt(int id, ReceiptDto dto);
    }
    public class ReceiptServices : IReceiptServices
    {
        public IUnitOfWork _unitofWork;
        private readonly ITransactionTypeMapping _transactionTypeMapping;
        private readonly IPortfolioTransactionService _portfolioTransactionService;
        private readonly IBillPaymentService _billPaymentService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IUpdateHistoryService<BillPayment> _updateHistoryService;

        private readonly IVoucherDetailService _voucherDetailService;
        private readonly IAccountHeadService _accountHeadService;
        private readonly IConfiguration _configuration;
        private readonly IVoucherService _voucherService;

        public ReceiptServices(IUnitOfWork unitOfWork,
                               ITransactionTypeMapping transactionTypeMapping,
                               IPortfolioTransactionService portfolioTransactionService,
                               IBillPaymentService billPaymentService,
                               IDeleteHistoryService deleteHistoryService,
                               IUpdateHistoryService<BillPayment> updateHistoryService,
                               IVoucherDetailService voucherDetailService,
                               IVoucherService voucherService,
                               IAccountHeadService accountHeadService,
                               IConfiguration configuration
                               )
        {
            _unitofWork = unitOfWork;
            _transactionTypeMapping = transactionTypeMapping;
            _portfolioTransactionService = portfolioTransactionService;
            _billPaymentService = billPaymentService;
            _deleteHistoryService = deleteHistoryService;
            _updateHistoryService = updateHistoryService;
            _voucherDetailService = voucherDetailService;
            _accountHeadService = accountHeadService;
            _configuration = configuration;
            _voucherService = voucherService;
        }
        public async Task<IEnumerable<TransactionTypeDto>> GetReceiptType()
        {
            var ReceiptType = await _unitofWork.TransactionTypeRepository.SelectWhere(x => x.TransactionMethod == TransactionMethod.Cash && x.TransactionNature == TransactionNature.Receipt);
            return ReceiptType.Select(x => _transactionTypeMapping.GetTransactionTypeDto(x));
        }

        public async Task<ReceiptDto> SaveReceipt(ReceiptDto dto)
        {
            //insert data to portfolioTransaction first
            var portfolioTransactionDto = new PortfolioTransactionDTO()
            {
                PortfolioAccountId = dto.PortfolioAccountId,
                TransactionDate = dto.TransactionDate,
                TransactionTypeId = dto.TransactionTypeId,
                Remarks = dto.Remarks,
                CashTransactionDTO = new CashTransactionDto
                {
                    Amount = dto.Amount
                },
            };
            var portfolioTransaction = await _portfolioTransactionService.Insert(portfolioTransactionDto);
            await _unitofWork.SaveAsync();
            //bill generate and save
            #region fetch   transactions for current billingDto whose bill are not generated

            var transactions = await _unitofWork.PortfolioTransactionRepository.SelectWhereIncludeWithTracking
                (new[] { nameof(PortfolioTransaction.PortfolioAccount) },
                 x => !x.BillId.HasValue && x.Id == portfolioTransaction.Id);
            #endregion


            var portfolioAccount = transactions.FirstOrDefault().PortfolioAccount;
            #region add bill details to Bill table
            var bill = new Bill()
            {
                BillDate = dto.TransactionDate,
                PortfolioAccountId = portfolioAccount.Id,
                PortfolioAccount = portfolioAccount,
                StockDirection = StockDirection.Sell,
                DpAmount = 0,
                CGTAmount = 0,
                BrokerCommissionAmount = 0,
                SeboCommissionAmount = 0,
                TotalAmount = dto.Amount,
                TotalQuantity = 0,
                NetAmount = dto.Amount,
                PortfolioTransactions = transactions.ToList(),
                BillStatus = BillStatus.Generated,
                CreatedDate = DateTime.Now.ToNepalTime(),
                BrokerId = dto.BrokerId
            };
            await _unitofWork.BillRepository.Insert(bill);
            await _unitofWork.SaveAsync();

            #endregion

            //insert data to billpayment
            var MaxReceiptNo = ((await _unitofWork.BillPaymentRepository.SelectWhere(x => x.ReceiptNo != null)).Count() + 1).ToString();
            var ReceiptNo = "R/" + MaxReceiptNo.PadLeft(8, '0') + "/" + (DateTime.Now.Year).ToString();
            List<BillPaymentDto> billsPayments = new List<BillPaymentDto>()
                {
                 new BillPaymentDto
                 {
                    Date= dto.TransactionDate,
                    Amount=dto.Amount,
                    PaymentMethod=dto.PaymentMethod,
                    ChequeNo=dto.ChequeNo,
                    ChequeDate=dto.ChequeDate,
                    BankAccountNo=dto.BankAccountNo,
                    BankId=dto.BankId,
                    BillId=bill.Id,
                    CashReceiptNo=dto.CashReceiptNo,
                    ReceiptNo=ReceiptNo,
                    PaidBy=dto.PaidBy
                 },
                };

            await _billPaymentService.SaveBillPayment(billsPayments, dto.CreateJournal);

            await _unitofWork.SaveAsync();
            return dto;
        }
        public async Task<PagedObject<ReceiptDto>> GetReceipt(ReceiptFilterModel model)
        {
            var includes = new[]
            {
                nameof(BillPayment.Bill),
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioTransactions)}",
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}",
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
            };
            var result = await _unitofWork.BillPaymentRepository.SelectWhereIncludeQuery(
                includes, x => (!model.From.HasValue || x.Date >= model.From.Value.Date)
                                && (!model.ReceiptType.HasValue || x.Bill.PortfolioTransactions.First().TransactionType.Id == model.ReceiptType)
                                && (string.IsNullOrWhiteSpace(model.ReceiptNo) || EF.Functions.Like(x.ReceiptNo, $"%{model.ReceiptNo}%"))
                                && (!model.To.HasValue || x.Date <= model.To.Value.Date)
                                && (!model.PaymentMode.HasValue || x.PaymentMethod == model.PaymentMode)
                                && (!model.Amount.HasValue || x.Amount == model.Amount)
                                && (string.IsNullOrWhiteSpace(model.ChequeNo) || EF.Functions.Like(x.ChequeNo, $"%{model.ChequeNo}%"))
                                && (!model.ClientFilter.HasValue || x.Bill.PortfolioAccountId == model.ClientFilter)
                                && x.IsActive == true
                                && x.Bill.PortfolioTransactions.SingleOrDefault().TransactionType.TransactionMethod == TransactionMethod.Cash
                                && x.Bill.PortfolioTransactions.SingleOrDefault().TransactionType.TransactionNature == TransactionNature.Receipt
                                )
                .OrderByDescending(x => x.Date)
                .PageAsync(model.PageSize, model.PageNumber);
            return new PagedObject<ReceiptDto>(result.Contents.ConvertAll(x =>
            {
                return new ReceiptDto
                {
                    Id = x.Id,
                    PortfolioAccountId = x.Bill.PortfolioAccount.Id,
                    ClientNameCode = string.Concat(x.Bill.PortfolioAccount.Client.FullName(), " (", x.Bill.PortfolioAccount.PortfolioAccountNumber, ")"),
                    TransactionDate = x.Date,
                    ReceiptNo = x.ReceiptNo,
                    CashReceiptNo=x.CashReceiptNo,
                    Amount = x.Amount,
                    PaymentMethod = x.PaymentMethod,
                    PaidBy = x.PaidBy,
                    BankId = x.BankId,
                    BankAccountNo = x.BankAccountNo,
                    ChequeNo = x.ChequeNo,
                    ChequeDate = x.ChequeDate,
                    BillId=x.BillId,
                    TransactionTypeId = x.Bill.PortfolioTransactions.Where(t => t.BillId == x.BillId).Select(x => x.TransactionTypeId).SingleOrDefault(),
                    Remarks = x.Bill.PortfolioTransactions.Where(t => t.BillId == x.BillId).Select(x => x.Remarks).SingleOrDefault(),
                    CreateJournal = x.CreateJournal ?? false,
                };

            }), result.TotalPages, result.CurrentPage);


        }

        public async Task<bool> DeleteReceipt(int id, string deleteRemarks)
        {
            try
            {
                await _unitofWork.BeginTransactionAsync();
                var includes = new[]
                {
                nameof(BillPayment.Bill),
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioTransactions)}",
                };

                var Receipts = (await _unitofWork.BillPaymentRepository.SelectWhereIncludeWithTracking(includes, x => x.Id == id)).SingleOrDefault();
                Receipts.IsActive = false;
                Receipts.Bill.IsActive = false;
                var portfolioTransactions = Receipts.Bill.PortfolioTransactions;
                Receipts.Bill.PortfolioTransactions.FirstOrDefault().IsActive = false;
                _unitofWork.BillPaymentRepository.Update(Receipts);
                portfolioTransactions.ToList().ForEach(x => x.IsActive = false);
                _unitofWork.PortfolioTransactionRepository.UpdateRange(portfolioTransactions);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.Receipt, id, deleteRemarks);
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

        public async Task<ReceiptDto> UpdateReceipt(int id, ReceiptDto dto)
        {
            try
            {
                await _unitofWork.BeginTransactionAsync();
                var includes = new[]
                 {
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioTransactions)}",
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}",
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                $"{nameof(BillPayment.Bill)}.{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.AccountHead)}"
                };
                var receipt = (await _unitofWork.BillPaymentRepository.SelectWhereIncludeWithTracking(includes, x =>
                                     x.Bill.PortfolioTransactions.SingleOrDefault().TransactionType.TransactionMethod == TransactionMethod.Cash
                                     &&
                                     x.Bill.PortfolioTransactions.SingleOrDefault().TransactionType.TransactionNature == TransactionNature.Receipt
                                     && x.Id == id
                                    )).SingleOrDefault();
                var OldData = receipt;


                receipt.Date = dto.TransactionDate;
                receipt.ChangedDate = DateTime.Now;
                receipt.Amount = dto.Amount;
                receipt.CashReceiptNo = dto.CashReceiptNo;
                receipt.PaymentMethod = dto.PaymentMethod;
                receipt.BankId = dto.BankId;
                receipt.ChequeNo = dto.ChequeNo;
                receipt.ChequeDate = dto.ChequeDate;
                receipt.Bill.PortfolioAccountId = dto.PortfolioAccountId;
                receipt.Bill.BillDate = dto.TransactionDate;
                receipt.Bill.NetAmount = dto.Amount;
                receipt.Bill.TotalAmount = dto.Amount;
                receipt.Bill.ChangedDate = DateTime.Now;
                receipt.Bill.PortfolioTransactions.SingleOrDefault().TransactionTypeId = dto.TransactionTypeId;
                receipt.Bill.PortfolioTransactions.SingleOrDefault().Remarks = dto.Remarks;
                receipt.Bill.PortfolioTransactions.SingleOrDefault().PortfolioAccountId = dto.PortfolioAccountId;
                receipt.Bill.PortfolioTransactions.SingleOrDefault().TransactionDate = dto.TransactionDate;
                receipt.Bill.PortfolioTransactions.SingleOrDefault().ChangedDate = DateTime.Now;


                if (dto.CreateJournal)
                {
                    receipt.CreateJournal = true;
                    //create journal here

                    VoucherDto voucherDto = new VoucherDto();
                    voucherDto.Amount = dto.Amount;
                    voucherDto.JournalVoucherType = TransactionNature.Receipt;
                    voucherDto.ReferenceNo = receipt.ReceiptNo;
                    voucherDto.TransactionDate = receipt.Date;
                    voucherDto.IsActive = true;
                    voucherDto.VoucherDetails = new List<VoucherDetailsDto>();
                    var NabilInvestment = int.Parse(_configuration["AccountHead:NabilInvestment"]);

                    //   string BrokerName = billDetail.Broker?.BrokerName;

                    // string BrokerNo = billDetail.Broker?.BrokerNo;
                    string customerName = receipt.Bill.PortfolioAccount.Client.FullName();
                    var FromAccountHeadId = NabilInvestment;
                    var ToAccountHead = receipt.Bill.PortfolioAccount.AccountHead;

                    string narration = $@"Receipt of amount {receipt.Amount} of bill No {voucherDto.ReferenceNo} to { customerName} ({ receipt.Bill.PortfolioAccount.PortfolioAccountNumber})";
                    if (!string.IsNullOrEmpty(receipt.ChequeNo))
                    {
                        var Bank = (await _unitofWork.BankRepository.GetById(receipt.BankId));
                        //   transaction.BankAccountNo = Bank.fir;

                        narration += $" from Bank {Bank.BankName} through cheque {receipt.ChequeNo}";
                    }
                    else if (!string.IsNullOrEmpty(receipt.CashReceiptNo))
                        narration += $" through Receipt No {receipt.CashReceiptNo}";
                    else if (!string.IsNullOrEmpty(receipt.PaidBy))
                    {
                        narration += $" by {receipt.PaidBy}";
                    }


                    var AccountHeadFromInfo = await _accountHeadService.GetAccountHeadById(FromAccountHeadId);

                    var voucherDetailDto = new VoucherDetailsDto();
                    voucherDetailDto.Narration = narration;
                    voucherDetailDto.FloorSheetImportId = null;
                    voucherDetailDto.BillNo = receipt.Bill.BillNumber;
                    voucherDetailDto.IsActive = true;


                    // Receipt Cr              

                    voucherDetailDto.AccountHeadId = FromAccountHeadId;
                    voucherDetailDto.DrAmount = voucherDto.Amount;
                    voucherDetailDto.CrAmount = 0;
                    voucherDetailDto.AccountCode = AccountHeadFromInfo.AccountCode;
                    voucherDetailDto.AccountName = AccountHeadFromInfo.Name;
                    voucherDetailDto.ClientId = AccountHeadFromInfo.ClientId;

                    voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());


                    // Receipt Dr

                    voucherDetailDto.AccountHeadId = ToAccountHead.Id;
                    voucherDetailDto.DrAmount = 0;
                    voucherDetailDto.CrAmount = voucherDto.Amount;
                    voucherDetailDto.AccountCode = ToAccountHead.AccountCode;
                    voucherDetailDto.AccountName = ToAccountHead.Name;
                    voucherDetailDto.ClientId = ToAccountHead.ClientId;
                    voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());
                    await _voucherDetailService.CreateVoucher(voucherDto);
                };

                var NewData = receipt;
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.Receipt, id, OldData, NewData, null);
                _unitofWork.BillPaymentRepository.Update(receipt);
                await _unitofWork.SaveAsync();
                await _unitofWork.CommitAsync();
                return dto;
            }
            catch (Exception)
            {
                await _unitofWork.RollbackAsync();
                throw;
            }



        }
    }
}