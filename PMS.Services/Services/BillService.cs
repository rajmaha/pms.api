using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IBillService
    {
        Task<List<LegacyBillDto>> GenerateBill(List<BillingDto> listOfmodel);
        Task<LegacyBillDto> GetBillById(int billId);
        Task<List<LegacyBillDto>> GetBillById(List<int> billId);
        //Task<BillDto> FilterBills();
        Task<PagedObject<BillingDto>> GetBillingList(BillingListFilterModel model);
        //Task<PagedObject<BillDto>> Filter(BillFilterModel model);
        Task<PagedObject<LegacyBillDto>> Filter(BillFilterModel model);

        Task<bool> DeleteBill(int billId, string deleteRemarks);
        Task<ModelStateDictionary> ValidateBillDelete(int id);
    }
    public class BillService : IBillService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly BillMapping _billMapping;
        private readonly IAccountHeadService _accountHeadService;

        public IConfiguration Configuration { get; private set; }
        private readonly IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IVoucherDetailService _voucherDetailService;

        public BillService(IUnitOfWork unitOfWork, IConfiguration configuration, IApplicationUserService applicationUserService, IDeleteHistoryService deleteHistoryService, IAccountHeadService accountHeadService, IVoucherDetailService voucherDetailService)
        {
            _unitOfWork = unitOfWork;
            Configuration = configuration;
            _applicationUserService = applicationUserService;
            _deleteHistoryService = deleteHistoryService;
            _billMapping = new BillMapping(configuration);
            _accountHeadService = accountHeadService;
            _voucherDetailService = voucherDetailService;
        }

        public async Task Insert(Bill entity)
        {
            await _unitOfWork.BillRepository.Insert(entity);
            await _unitOfWork.SaveAsync();
        }

        //public async Task<PagedObject<BillDto>> Filter(BillFilterModel model)
        //{

        //    try
        //    {
        //        var includes = new[] {
        //            nameof(Bill.Broker),
        //            nameof(Bill.BillPayments),
        //            $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Customer)}",
        //            $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Institution)}"
        //        };

        //        Expression<Func<Bill, bool>> expression = x => (!model.IsPaid.HasValue
        //                                                        || (model.IsPaid.Value && x.BillPayments.Count > 0)
        //                                                        || (!model.IsPaid.Value && x.BillPayments.Count == 0))
        //                                                       && (!model.BrokerId.HasValue || x.BrokerId == model.BrokerId)
        //                                                       && (!model.StockDirection.HasValue || x.StockDirection == model.StockDirection)
        //                                                       && (!model.From.HasValue || x.BillDate.Date >= model.From.Value.Date)
        //                                                       && (!model.To.HasValue || x.BillDate.Date <= model.To.Value.Date)
        //                                                       && (!model.PortfolioAccountId.HasValue || x.PortfolioAccount.Id == model.PortfolioAccountId)
        //                                                       && (!model.BrokerId.HasValue || x.BrokerId == model.BrokerId)
        //                                                       && (string.IsNullOrWhiteSpace(model.BillNumber) || EF.Functions.Like(x.BillNumber, $"%{model.BillNumber}%"));
        //        var bills = await _unitOfWork.BillRepository.SelectWhereIncludeQuery(includes, expression).PageAsync(model.PageSize, model.PageNumber);
        //        return new PagedObject<BillDto>(bills.Contents.ConvertAll(x => x.ToDTO()),
        //                                         bills.TotalPages,
        //                                         bills.CurrentPage);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public async Task<int> Insert(Bill entity)
        //{
        //    await _unitOfWork.BillRepository.Insert(entity);
        //    await _unitOfWork.SaveAsync();
        //}

        public async Task<List<LegacyBillDto>> GenerateBill(List<BillingDto> listOfDto)
        {
            var listOfGeneratedBills = new List<Bill>();
            var outerTransaction = _unitOfWork.CurrentTransaction;
            if (outerTransaction is null)
                await _unitOfWork.BeginTransactionAsync();
            try
            {
                foreach (var model in listOfDto)
                {
                    var GeneratedBills = new Bill();
                    #region fetch all stock transactions for current billingDto whose bills are not generated
                    var transactions = await _unitOfWork.PortfolioTransactionRepository.SelectWhereIncludeWithTracking(new[]
                    {
                    nameof(PortfolioTransaction.TransactionType),
                    $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
                    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}",
                    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                    $"{nameof(PortfolioTransaction.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                    $"{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Broker)}.{nameof(Broker.BrokerClientCodes)}",
                    $"{nameof(PortfolioTransaction.PortfolioTransactionCharges)}.{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}"
                }, x => x.StockTransaction != null
                    && x.IsActive
                    && !x.BillId.HasValue
                    && x.TransactionType.TransactionMethod == TransactionMethod.Stock
                    && x.PortfolioAccountId == model.PortfolioAccountId
                    && x.TransactionType.TransactionNature == (TransactionNature)model.StockDirection
                    && x.TransactionDate.Date == model.TransactionDate.Date);
                    #endregion

                    //skip current billingDto if no transactions
                    if (transactions?.Any() != true)
                        continue;

                    DateTime dateAD = model.TransactionDate;

                    #region calculate different bill amounts
                    var shareAmount = transactions.Sum(x => x.StockTransaction.Amount);
                    var shareQuantity = transactions.Sum(x => x.StockTransaction.Quantity);
                    var brokerCommissionAmount = transactions.Sum(x => x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:MinimumBrokerCommission"])
                                                                                                                || x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:BrokerCommission"]))
                                                                                                    .Sum(x => x.ChargeAmount));
                    var seboCommissionAmount = transactions.Sum(x => x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:SeboCommission"]))
                                                                                                  .Sum(y => y.ChargeAmount));
                    var dpCommissionAmount = transactions.Sum(x => x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:DpCommission"]))
                                                                                                .Sum(y => y.ChargeAmount));
                    var cgtAmount = transactions.Sum(x => x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:CGT"]))
                                                                                       .Sum(y => y.ChargeAmount));
                    var netAmount = model.StockDirection == StockDirection.Sell
                                        ? shareAmount - brokerCommissionAmount - seboCommissionAmount - dpCommissionAmount - cgtAmount
                                        : shareAmount + brokerCommissionAmount + seboCommissionAmount + dpCommissionAmount;
                    #endregion


                    var portfolioAccount = transactions.FirstOrDefault().PortfolioAccount;
                    var broker = transactions.FirstOrDefault().StockTransaction.Broker;

                    #region add bill details to Bill table

                    GeneratedBills.BillDate = dateAD;
                    GeneratedBills.PortfolioAccountId = portfolioAccount.Id;
                    GeneratedBills.PortfolioAccount = portfolioAccount;
                    GeneratedBills.StockDirection = model.StockDirection;
                    GeneratedBills.DpAmount = dpCommissionAmount;
                    GeneratedBills.CGTAmount = cgtAmount;
                    GeneratedBills.BrokerCommissionAmount = brokerCommissionAmount;
                    GeneratedBills.SeboCommissionAmount = seboCommissionAmount;
                    GeneratedBills.TotalAmount = shareAmount;
                    GeneratedBills.TotalQuantity = (int)shareQuantity;
                    GeneratedBills.NetAmount = netAmount;
                    GeneratedBills.PortfolioTransactions = transactions.ToList();
                    GeneratedBills.BillStatus = BillStatus.Generated;
                    GeneratedBills.BrokerId = broker.BrokerId;
                    GeneratedBills.Broker = broker;
                    GeneratedBills.CreatedDate = DateTime.Now.ToNepalTime();
                    var bill = await _unitOfWork.BillRepository.Insert(GeneratedBills);
                    await _unitOfWork.SaveAsync();
                    #endregion
                    listOfGeneratedBills.Add(GeneratedBills);

                    #region Voucher Transaction

                    VoucherDto voucherDto = new VoucherDto();
                    voucherDto.Amount = GeneratedBills.TotalAmount;
                    voucherDto.JournalVoucherType = TransactionNature.Receivable;
                    if (GeneratedBills.StockDirection == StockDirection.Buy)
                        voucherDto.JournalVoucherType = TransactionNature.Payable;
                    voucherDto.ReferenceNo = voucherDto.ReferenceNo??bill.Entity.BillNumber;
                    voucherDto.TransactionDate = DateTime.Now.ToNepalTime();
                    voucherDto.IsActive = true;
                    voucherDto.VoucherDetails = new List<VoucherDetailsDto>();
                    var PortfolioAccountHead = await _accountHeadService.GetAccountHeadByPortfoloiId(GeneratedBills.PortfolioAccountId);
                    string BrokerName = GeneratedBills.Broker.BrokerName;
                    string BrokerNo = GeneratedBills.Broker.BrokerNo;
                    string customerName = portfolioAccount.Client.FullName();
                    var FromAccountHeadId = GeneratedBills.Broker.AccountHeadId;
                    var Investment = int.Parse(Configuration["AccountHead:NabilInvestment"]);
                    var ToAccountHead = await _accountHeadService.GetAccountHeadById(Investment);

                    string narration = "";

                    if (GeneratedBills.StockDirection == StockDirection.Sell)
                    {
                        narration = $@"Receivable of amount {voucherDto.Amount} of bill No {bill.Entity.BillNumber} to { customerName} ({ portfolioAccount.PortfolioAccountNumber})";
                        if (!string.IsNullOrEmpty(BrokerName))
                            narration += $@" from { BrokerName} ({ BrokerNo}) for sell.";
                    }
                    else
                    {
                        voucherDto.Amount = netAmount;
                        narration = $@"Payable of amount {voucherDto.Amount} of bill No {bill.Entity.BillNumber} from {customerName}";
                        if (!string.IsNullOrEmpty(BrokerName))
                            narration += $"({portfolioAccount.PortfolioAccountNumber}) to {BrokerName} ({BrokerNo}) for purchase.";
                    }

                    //if (!string.IsNullOrEmpty(transaction.ChequeNo))
                    //{
                    //    var Bank = (await _unitofWork.BankAccountRepository.GetById(transaction.BankId));
                    //    transaction.BankAccountNo = Bank.AccountNo;

                    //    narration += $" from Bank A/C No {transaction.BankAccountNo} through cheque {transaction.ChequeNo}";
                    //}
                    //else if (!string.IsNullOrEmpty(transaction.ReceiptNo))
                    //    narration += $" through Receipt No {transaction.ReceiptNo}";
                    //else if (!string.IsNullOrEmpty(transaction.PaidBy))
                    //{
                    //    narration += $" by {transaction.PaidBy}";
                    //}


                    var AccountHeadFromInfo = await _accountHeadService.GetAccountHeadById(FromAccountHeadId ?? 0);

                    var voucherDetailDto = new VoucherDetailsDto();
                    voucherDetailDto.Narration = narration;
                    voucherDetailDto.FloorSheetImportId = null;
                    voucherDetailDto.BillNo = bill.Entity.BillNumber;
                    voucherDetailDto.IsActive = true;

                    //Payment Dr
                    if (GeneratedBills.StockDirection == StockDirection.Buy)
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
                    if (GeneratedBills.StockDirection == StockDirection.Buy)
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
                    #endregion
                }
                if (outerTransaction is null)
                    await _unitOfWork.CommitAsync();
                return listOfGeneratedBills.ConvertAll(x => _billMapping.BillDto(x, true));
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<PagedObject<BillingDto>> GetBillingList(BillingListFilterModel model)
        {
            var result = await _unitOfWork.BillRepository.GetBillingListQuery(model)
                                                         .PageAsync(model.PageSize, model.PageNumber);

            return new PagedObject<BillingDto>(result.Contents.ConvertAll(x => x.ToDto()),
                                               result.TotalPages,
                                               result.CurrentPage);
        }

        public async Task<LegacyBillDto> GetBillById(int billId)
        {
            var includes = new[]
            {
                $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}",
                $"{nameof(Bill.PortfolioTransactions)}.{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
                $"{nameof(Bill.PortfolioTransactions)}.{nameof(PortfolioTransaction.PortfolioTransactionCharges)}" +
                    $".{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}",
                $"{nameof(Bill.Broker)}.{nameof(Broker.BrokerClientCodes)}"
            };

            Expression<Func<Bill, bool>> expression = x => x.Id == billId && x.IsActive == true;
            var entity = (await _unitOfWork.BillRepository.SelectWhereInclude(includes, expression)).FirstOrDefault();
            return _billMapping.BillDto(entity, true);
        }

        public async Task<PagedObject<LegacyBillDto>> Filter(BillFilterModel model)
        {
            var includeList = new List<string>
            {
                nameof(Bill.BillPayments),
                $"{nameof(Bill.Broker)}.{nameof(Broker.BrokerClientCodes)}",
                $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}",
                $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}"
            };

            if (model.IncludeTransactionDetails)
            {
                var transactionRelatedIncludeList = new List<string>
                {
                    $"{nameof(Bill.PortfolioTransactions)}.{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
                    $"{nameof(Bill.PortfolioTransactions)}.{nameof(PortfolioTransaction.PortfolioTransactionCharges)}" +
                    $".{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}"
                };
                includeList.AddRange(transactionRelatedIncludeList);
            }
            /*
            Expression<Func<Bill, bool>> filterExpression =
                                           x => (!model.IsPaid.HasValue
                                                 || (model.IsPaid.Value && x.BillPayments.Where(x => x.IsActive).Sum(x => x.Amount) >= x.NetAmount)
                                                 || (!model.IsPaid.Value && (x.BillPayments.Where(x => x.IsActive).Sum(x => x.Amount) < x.NetAmount)))
                                               && (!model.BrokerId.HasValue || x.BrokerId == model.BrokerId)
                                               && (!model.StockDirection.HasValue || x.StockDirection == model.StockDirection)
                                               && (!model.From.HasValue || x.BillDate.Date >= model.From.Value.Date)
                                               && (!model.To.HasValue || x.BillDate.Date <= model.To.Value.Date)
                                               && (!model.PortfolioAccountId.HasValue || x.PortfolioAccount.Id == model.PortfolioAccountId)
                                               && (!model.BrokerId.HasValue || x.BrokerId == model.BrokerId)
                                               && (string.IsNullOrWhiteSpace(model.BillNumber) || EF.Functions.Like(x.BillNumber, $"%{model.BillNumber}%"))   
                                               && x.IsActive == true;
            */

            Expression<Func<Bill, bool>> filterExpression =
                                           x => (!model.BillPaymentFilterType.HasValue

                                                || (model.BillPaymentFilterType == BillPaymentFilterType.UnPaid && !x.BillPayments.Any(x=>x.IsActive))
                                                || (model.BillPaymentFilterType == BillPaymentFilterType.PartiallyPaid && x.BillPayments.Count!=0 && x.BillPayments.Where(x => x.IsActive).Sum(x => x.Amount) < x.NetAmount)
                                                || (model.BillPaymentFilterType == BillPaymentFilterType.FullyPaid && x.BillPayments.Count!=0 && x.BillPayments.Where(x => x.IsActive).Sum(x => x.Amount) == x.NetAmount)
                                                )
                                               && (!model.BrokerId.HasValue || x.BrokerId == model.BrokerId)
                                               && (!model.StockDirection.HasValue || x.StockDirection == model.StockDirection)
                                               && (!model.From.HasValue || x.BillDate.Date >= model.From.Value.Date)
                                               && (!model.To.HasValue || x.BillDate.Date <= model.To.Value.Date)
                                               && (!model.PortfolioAccountId.HasValue || x.PortfolioAccount.Id == model.PortfolioAccountId)
                                               && (!model.BrokerId.HasValue || x.BrokerId == model.BrokerId)
                                               && (string.IsNullOrWhiteSpace(model.BillNumber) || EF.Functions.Like(x.BillNumber, $"%{model.BillNumber}%"))
                                               
                                              
                                              
                                               && x.IsActive == true;

            var bills = await _unitOfWork.BillRepository.SelectWhereIncludeQuery(includeList.ToArray(), filterExpression)
                                                        .PageAsync(model.PageSize, model.PageNumber);

            return new PagedObject<LegacyBillDto>(bills.Contents.ConvertAll(bill =>
            {
                return _billMapping.BillDto(bill, model.IncludeTransactionDetails);
            }),
                                                  bills.TotalPages,
                                                  bills.CurrentPage);
        }

        public async Task<List<LegacyBillDto>> GetBillById(List<int> billId)
        {
            var includes = new[]
{
                $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}",
                $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(Bill.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                $"{nameof(Bill.PortfolioTransactions)}.{nameof(PortfolioTransaction.StockTransaction)}",
                $"{nameof(Bill.PortfolioTransactions)}.{nameof(PortfolioTransaction.StockTransaction)}.{nameof(StockTransaction.Company)}",
                $"{nameof(Bill.PortfolioTransactions)}.{nameof(PortfolioTransaction.PortfolioTransactionCharges)}" +
                    $".{nameof(PortfolioTransactionCharge.ChargeRate)}.{nameof(ChargeRate.Charge)}",
                $"{nameof(Bill.Broker)}.{nameof(Broker.BrokerClientCodes)}"
            };

            var entityList = _unitOfWork.BillRepository.Get(include: b => b.Include(b => b.PortfolioAccount).ThenInclude(pa => pa.Client).ThenInclude(c => c.Customer)
                                                                        .Include(b => b.PortfolioAccount).ThenInclude(pa => pa.Client).ThenInclude(c => c.Institution)
                                                                        .Include(b => b.PortfolioTransactions.Where(pt => pt.IsActive)).ThenInclude(pt => pt.StockTransaction).ThenInclude(st => st.Company)
                                                                        .Include(b => b.PortfolioTransactions.Where(pt => pt.IsActive)).ThenInclude(pt => pt.PortfolioTransactionCharges).ThenInclude(pc => pc.ChargeRate).ThenInclude(cr => cr.Charge)
                                                                        .Include(b => b.Broker).ThenInclude(bk => bk.BrokerClientCodes),
                                                            predicate: b => billId.Contains(b.Id) && b.IsActive
                                                            );

            return (await entityList.ToListAsync()).ConvertAll(b => _billMapping.BillDto(b, true));
        }

        public async Task<bool> DeleteBill(int billId, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var bill = await _unitOfWork.BillRepository.GetById(billId);
                if (bill is null)
                    return false;

                bill.IsActive = false;
                _unitOfWork.BillRepository.Update(bill);


                // while deleting bill it's respective id must set to null in portfolioTransaction for regenerating
                var portfoliotransaction = await _unitOfWork.PortfolioTransactionRepository.SelectWhere(x => x.BillId == billId);
                portfoliotransaction.ToList().ForEach(x => x.BillId = null);
                _unitOfWork.PortfolioTransactionRepository.UpdateRange(portfoliotransaction);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.Bill, billId, deleteRemarks);

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }

        public async Task<ModelStateDictionary> ValidateBillDelete(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[] { nameof(Bill.BillPayments) };
            var billList = (await _unitOfWork.BillRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();
            if (billList.BillPayments.Count(x=>x.IsActive) > 0)
                modelState.AddModelError(nameof(Bill), "Cannot Delete Bill ! Exists in Bill Payment");
            return modelState;
        }
    }
}
