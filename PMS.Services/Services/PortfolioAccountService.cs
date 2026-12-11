using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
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
using System.Security.AccessControl;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;

namespace PMS.Services.Services
{
    public interface IPortfolioAccountService
    {
        Task<IEnumerable<PortfolioAccountDTO>> GetAll();
        Task<PagedObject<PortfolioAccountDTO>> Filter(PortfolioAccountFilterModel model);
        Task<PortfolioAccountDTO> GetById(int Id);
        Task<PortfolioAccountDTO> GetInitialData(int Id);
        Task<PortfolioAccountDTO> Insert(PortfolioAccountDTO portfolioAccountDto);
        Task<IEnumerable<PortfolioClient>> SearchList();
        Task Update(int id, PortfolioAccountDTO entityToEdit);
        Task<IEnumerable<PortfolioAccountDTO>> UpdateUnApproved(List<int> portfolioAccountDto);
        Task<bool> DeletePortfolio(int id, string deleteRemarks);
        public Task<ModelStateDictionary> ValidatePortfolioDelete(int id);
        Task<IEnumerable<PortfolioAccount>> GetPortfolioAccount(int ClientId);
        Task<IEnumerable<PortfolioClient>> GetPortfolioAccountBySearch(string search, int? limit);
    }

    public class PortfolioAccountService : IPortfolioAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IApplicationUserService _applicationServices;
        private readonly IUpdateHistoryService<PortfolioAccount> _updateHistoryService;
        private readonly IAccountHeadService _accountHeadService;
        private readonly IPortfolioProductService _portfolioProductService;
        private readonly IClientService _clientService;
        private readonly IInstitutionService _institutionService;
        private readonly IPortfolioTransactionService _portfolioTransactionService;
        private readonly IConfiguration _configuration;
        private readonly IVoucherService _voucherService;
        private readonly IVoucherDetailService _voucherDetailService;
        private readonly IChargeCalculationService _chargeCalcualtionService;
        private readonly IFiscalYearService _fiscalYearService;

        public PortfolioAccountService(IUnitOfWork unitOfWork,
            IApplicationUserService applicationUserService,
            IUpdateHistoryService<PortfolioAccount> updateHistoryService,
            IConfiguration configuration,
            IPortfolioTransactionService portfolioTransactionService,
            IAccountHeadService accountHeadService,
            IPortfolioProductService portfolioProductService,
            IClientService clientService,
            IInstitutionService institutionService,
            IDeleteHistoryService deleteHistoryService,
            IApplicationUserService applicationServices,
            IUpdateHistoryService<PortfolioAccount> updateHistory,
            IVoucherService voucherService,
            IVoucherDetailService voucherDetailService,
            IChargeCalculationService chargeCalcualtionService,
            IFiscalYearService fiscalYearService)
        {
            _unitOfWork = unitOfWork;
            _accountHeadService = accountHeadService;
            _portfolioProductService = portfolioProductService;
            _clientService = clientService;
            _institutionService = institutionService;
            _portfolioTransactionService = portfolioTransactionService;
            _configuration = configuration;
            _deleteHistoryService = deleteHistoryService;
            _applicationServices = applicationServices;
            _updateHistoryService = updateHistoryService;
            _voucherService = voucherService;
            _voucherDetailService = voucherDetailService;
            _chargeCalcualtionService = chargeCalcualtionService;
            _fiscalYearService = fiscalYearService;
        }

        public async Task<PortfolioAccountDTO> Insert(PortfolioAccountDTO portfolioAccountDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var transactions = await _portfolioTransactionService.CreateInitialTransaction(portfolioAccountDto);
                var portfolioAccountCompanies = portfolioAccountDto.Transactions.Where(t => t.CompanyId > 0).GroupBy(t => t.CompanyId)
                    .Select(g => new PortfolioAccountCompany
                    {
                        CompanyId = g.Key,
                        Quantity = Convert.ToUInt32(g.Sum(t => t.Quantity)),
                        WACC = g.Sum(t => t.Amount) / g.Sum(t => t.Quantity)
                    });

                var entity = new PortfolioAccount
                {
                    ClientId = portfolioAccountDto.ClientId,
                    ResourceManagerId = portfolioAccountDto.ResourceManagerId,
                    PortfolioProductId = portfolioAccountDto.PortfolioProductId,
                    HurdleRate = portfolioAccountDto.HurdleRate,
                    DefaultHurdleRate = portfolioAccountDto.DefaultHurdleRate,
                    CommencementDate = portfolioAccountDto.CommencementDate,
                    InvestmentMonth = portfolioAccountDto.InvestmentMonth,
                    AvailableAmount = portfolioAccountDto.InvestmentAmount,
                    InvestmentAmount = portfolioAccountDto.InvestmentAmount,
                    StockDepositAmount = portfolioAccountDto.StockDepositAmount,
                    Referrer = portfolioAccountDto.Referrer,
                    CreatedDate = DateTime.Now.ToNepalTime(),
                    Amc = portfolioAccountDto.Amc,
                    PortfolioTransactions = transactions.ToList(),
                    PortfolioAccountCompanies = portfolioAccountCompanies.ToList(),
                    Payable = portfolioAccountDto.InvestmentAmount,
                    ChargeDeductionType = portfolioAccountDto.ChargeDeductionType
                };
                await _unitOfWork.PortfolioAccountRepository.Insert(entity);
                await _unitOfWork.SaveAsync();

                var accountHeadDto = new AccountHeadDto();

                var PortfolioProduct = await _portfolioProductService.GetPortfolioProduct(entity.PortfolioProductId);
                accountHeadDto.AccountTypeId = PortfolioProduct.AccountTypeId;
                accountHeadDto.IsSystem = true;
                var clientDetail = await _clientService.GetClientInfo(portfolioAccountDto.ClientId);
                if (clientDetail.ClientType == ClientType.Individual.ToString())
                {
                    accountHeadDto.Name = clientDetail.Customer.PersonalInfo.FullName() + " (" + entity.PortfolioAccountNumber + ")";
                    portfolioAccountDto.ClientName = clientDetail.Customer.PersonalInfo.FullName();
                }
                else
                {
                    accountHeadDto.Name = clientDetail.Institution.InstitutionName + " (" + entity.PortfolioAccountNumber + ")";
                    portfolioAccountDto.ClientName = clientDetail.Institution.InstitutionName;
                }
                portfolioAccountDto.PortfolioAccountNumber = entity.PortfolioAccountNumber;
                accountHeadDto.PortfolioAccountId = entity.Id;
                var accountHead = await _accountHeadService.SaveAccountHead(accountHeadDto);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                portfolioAccountDto.Id = entity.Id;
                portfolioAccountDto.PortfolioAccountNumber = entity.PortfolioAccountNumber;
                return portfolioAccountDto;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<PortfolioAccountDTO>> GetAll()
            => await _unitOfWork.PortfolioAccountRepository.SelectWhereIncludeQuery(new[]
            {
                nameof(PortfolioAccount.Client),
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                nameof(PortfolioAccount.PortfolioProduct),
                nameof(PortfolioAccount.ResourceManager)
            }).Select(x => x.ToDTO()).ToListAsync();

        public async Task<IEnumerable<PortfolioClient>> SearchList()
        {
            var portfolioAccounts = await _unitOfWork.PortfolioAccountRepository.SelectWhereInclude(new string[] {
                nameof(PortfolioAccount.Client),
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}", }, p => p.IsActive && p.IsApproved);

            return portfolioAccounts.Select(a => new PortfolioClient
            {
                PortfolioAccountId = a.Id,
                PortfolioAccountNumber = a.PortfolioAccountNumber,
                Name = (a.Client.ClientType == ClientType.Individual) ? a.Client.Customer.FullName() : a.Client.Institution.Name
            });
        }

        public async Task<PortfolioAccountDTO> GetById(int Id)
        {
            return (await _unitOfWork.PortfolioAccountRepository.SelectWhereIncludeQuery(new[]
            {
                nameof(PortfolioAccount.Client),
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                nameof(PortfolioAccount.PortfolioProduct),
                nameof(PortfolioAccount.ResourceManager),
                $"{nameof(PortfolioAccount.PortfolioTransactions)}.{nameof(PortfolioTransaction.CashTransaction)}",
                $"{nameof(PortfolioAccount.PortfolioTransactions)}.{nameof(PortfolioTransaction.StockTransaction)}",
                $"{nameof(PortfolioAccount.PortfolioTransactions)}.{nameof(PortfolioTransaction.PortfolioTransactionCharges)}"

            }).FirstOrDefaultAsync(x => x.Id == Id && x.IsActive == true)).ToDTO();
        }

        public async Task<PortfolioAccountDTO> GetInitialData(int Id)
        {
            var initailTransactionType = new[] { int.Parse(_configuration["TransactionTypeIds:StockDeposit"]), int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]) };
            var portfolioAccount = await _unitOfWork.PortfolioTransactionRepository.GetInitialData(Id, initailTransactionType).FirstOrDefaultAsync();
            return portfolioAccount.ToDTO();
        }
        public async Task Update(int id, PortfolioAccountDTO dto)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var include = new[] { $"{nameof(PortfolioAccount.PortfolioTransactions)}.{nameof(PortfolioTransaction.StockTransaction)}",
                $"{nameof(PortfolioAccount.PortfolioTransactions)}.{nameof(PortfolioTransaction.CashTransaction)}"};
                var portfolioAccount = (await _unitOfWork.PortfolioAccountRepository.SelectWhereInclude(include, x => x.Id == id && x.IsActive)).FirstOrDefault();

                var InitialTransactionType = new[] { int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]), int.Parse(_configuration["TransactionTypeIds:StockDeposit"]) };

                var portfolioTransaction = portfolioAccount.PortfolioTransactions.Where(p => InitialTransactionType.Contains(p.TransactionTypeId) && p.IsActive);

                var OldData = portfolioAccount; // updatehistory olddata

                portfolioAccount.ChangedDate = DateTime.Now.ToNepalTime();
                portfolioAccount.HurdleRate = dto.HurdleRate;
                portfolioAccount.DefaultHurdleRate = dto.DefaultHurdleRate;
                portfolioAccount.Referrer = dto.Referrer;
                portfolioAccount.ResourceManagerId = dto.ResourceManagerId;
                portfolioAccount.InvestmentMonth = dto.InvestmentMonth;
                portfolioAccount.Payable = dto.InvestmentAmount;

                if ((portfolioAccount.ChargeDeductionType != dto.ChargeDeductionType) || (portfolioAccount.CommencementDate != dto.CommencementDate) || (portfolioAccount.Amc != dto.Amc) || (portfolioAccount.PortfolioProductId != dto.PortfolioProductId) || (portfolioAccount.ClientId != dto.ClientId) || dto.InvestmentAmount != portfolioAccount.InvestmentAmount || dto.StockDepositAmount != portfolioAccount.StockDepositAmount)
                {
                    portfolioAccount.AvailableAmount = dto.InvestmentAmount + dto.StockDepositAmount;
                    portfolioAccount.InvestmentAmount = dto.InvestmentAmount;
                    portfolioAccount.CommencementDate = dto.CommencementDate;
                    portfolioAccount.ExpiryDate = dto.CommencementDate.AddMonths(dto.InvestmentMonth);
                    portfolioAccount.StockDepositAmount = dto.StockDepositAmount;
                    portfolioAccount.ChargeDeductionType = dto.ChargeDeductionType;

                    foreach (var item in portfolioTransaction.ToList())
                    {
                        item.IsActive = false;
                        item.IsEdited = true;
                        _unitOfWork.PortfolioTransactionRepository.Update(item);
                    }

                    var transactions = await _portfolioTransactionService.CreateInitialTransaction(dto);
                    foreach (var item in transactions.Where(x => x != null))
                    {
                        item.PortfolioAccountId = dto.Id;
                        await _unitOfWork.PortfolioTransactionRepository.Insert(item);
                    }
                }

                portfolioAccount.Amc = dto.Amc;
                portfolioAccount.ClientId = dto.ClientId;
                portfolioAccount.PortfolioProductId = dto.PortfolioProductId;
                portfolioAccount.ChangedDate = DateTime.Now;
                portfolioAccount.ChangedBy = (await _applicationServices.GetApplicationUser()).Id;

                var NewData = portfolioAccount; //update history new data;
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.PortfolioAccount, id, OldData, NewData, null);

                _unitOfWork.PortfolioAccountRepository.Update(portfolioAccount);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<PagedObject<PortfolioAccountDTO>> Filter(PortfolioAccountFilterModel model)
        {
            var result = await _unitOfWork.PortfolioAccountRepository.SelectWhereIncludeQuery(new[]
            {
                nameof(PortfolioAccount.Client),
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",
                nameof(PortfolioAccount.PortfolioProduct),
                nameof(PortfolioAccount.ResourceManager)
            }).Where(x => (!model.ClientId.HasValue || x.ClientId == model.ClientId)
                          && (!model.PortfolioProductId.HasValue || x.PortfolioProductId == model.PortfolioProductId)
                          && (!model.CommencementDate.HasValue || x.CommencementDate.Date == model.CommencementDate.Value.Date)
                          && (model.IsApproved == null || x.IsApproved == model.IsApproved) && x.IsActive == true)
              .OrderByDescending(x => x.CreatedDate)
              .PageAsync(model.PageSize, model.PageNumber);

            return new PagedObject<PortfolioAccountDTO>(result.Contents.ConvertAll(x => x.ToDTO()),
                                                        result.TotalPages,
                                                        result.CurrentPage);
        }

        public async Task<IEnumerable<PortfolioAccountDTO>> UpdateUnApproved(List<int> portfolioAccountDto)
        {
            try
            {
                List<PortfolioAccountDTO> result = new List<PortfolioAccountDTO>();

                await _unitOfWork.BeginTransactionAsync();
                var user = await _applicationServices.GetApplicationUser();

                var portfolioAccounts = await _unitOfWork.PortfolioAccountRepository.SelectWhere(p => portfolioAccountDto.Contains(p.Id));

                foreach (var portfolioAccount in portfolioAccounts)
                {
                    portfolioAccount.IsApproved = true;
                    portfolioAccount.ApprovedBy = user != null ? user.Id : null;
                    portfolioAccount.ChangedBy = user != null ? user.Id : null;
                    portfolioAccount.ApprovedDate = DateTime.Now.ToNepalTime();
                    portfolioAccount.ChangedDate = DateTime.Now.ToNepalTime();
                    _unitOfWork.PortfolioAccountRepository.Update(portfolioAccount);

                    #region Voucher Transaction

                    var transaction = await _unitOfWork.PortfolioTransactionRepository.SelectWhereInclude(new[] { nameof(PortfolioTransaction.CashTransaction), nameof(PortfolioTransaction.StockTransaction) }, pt => pt.PortfolioAccountId == portfolioAccount.Id);

                    foreach (var alltransactions in transaction.Where(t => t.CashTransaction != null || t.StockTransaction != null))
                    {
                        VoucherDto voucherDto = new VoucherDto();
                        voucherDto.Amount = alltransactions.CashTransaction != null ? alltransactions.CashTransaction.Amount : alltransactions.StockTransaction.Amount;
                        voucherDto.JournalVoucherType = TransactionNature.Payable;
                        voucherDto.TransactionDate = alltransactions.TransactionDate;
                        voucherDto.IsActive = true;
                        voucherDto.PortfolioTransactionId = alltransactions.Id;
                        var voucherTransactionDto = new VoucherTransactionDto();
                        voucherTransactionDto.TransactionTypeId = alltransactions.TransactionTypeId;
                        voucherTransactionDto.TransactionMethod = alltransactions.StockTransaction != null ? TransactionMethod.Stock : TransactionMethod.Cash;
                        voucherTransactionDto.PortfolioAccountDTO = portfolioAccount.ToDTO();
                        if (alltransactions.StockTransaction != null)
                        {
                            var company = await _unitOfWork.CompanyRepository.GetById(alltransactions.StockTransaction.CompanyId);
                            voucherTransactionDto.CompanyName = company.Name;
                            voucherTransactionDto.StockSymbol = company.StockSymbol;
                            voucherTransactionDto.Quantity = alltransactions.StockTransaction.Quantity;
                            voucherTransactionDto.Rate = alltransactions.StockTransaction.Rate;
                            voucherTransactionDto.BrokerDto = (await _unitOfWork.BrokerRepository.GetById(alltransactions.StockTransaction.BrokerId)).ToDto();
                        }
                        var voucherData = await _voucherService.SetVoucherData(voucherDto, voucherTransactionDto);
                        await _voucherDetailService.CreateVoucher(voucherDto);
                    }
                    #endregion Voucher
                    result.Add(portfolioAccount.ToDTO());
                }
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeletePortfolio(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var portfolioAccounts = await _unitOfWork.PortfolioAccountRepository.GetById(id);
                if (portfolioAccounts is null)
                    return false;
                portfolioAccounts.IsActive = false;
                _unitOfWork.PortfolioAccountRepository.Update(portfolioAccounts);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.PortfolioAccount, id, deleteRemarks);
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
        public async Task<ModelStateDictionary> ValidatePortfolioDelete(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[] {
                nameof(PortfolioAccount.Bills),
                nameof(PortfolioAccount.DealerOrders),
                nameof(PortfolioAccount.OrderMappings),
                nameof(PortfolioAccount.PortfolioAccountCompanies),
                nameof(PortfolioAccount.PortfolioTransactions)
            };
            var portfolioAccountList = (await _unitOfWork.PortfolioAccountRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();
            if (portfolioAccountList.Bills.Count > 0 || portfolioAccountList.DealerOrders.Count > 0 || portfolioAccountList.OrderMappings.Count > 0 || portfolioAccountList.PortfolioAccountCompanies.Count > 0 || portfolioAccountList.PortfolioTransactions.Count > 0)
            {
                List<string> ErrorMessage = new List<string>();
                if (portfolioAccountList.Bills.Count > 0)
                    ErrorMessage.Add("Bills");
                if (portfolioAccountList.DealerOrders.Count > 0)
                    ErrorMessage.Add("DealerOrders");
                if (portfolioAccountList.OrderMappings.Count > 0)
                    ErrorMessage.Add("OrderMappings");
                if (portfolioAccountList.PortfolioAccountCompanies.Count > 0)
                    ErrorMessage.Add("PortfolioAccountCompanies");
                if (portfolioAccountList.PortfolioTransactions.Count > 0)
                    ErrorMessage.Add("PortfolioTransactions");
                modelState.AddModelError(nameof(PortfolioAccount), string.Concat("Cannot Delete Portfolio Account! Exists in", string.Join(",", ErrorMessage)));
            }
            return modelState;
        }

        public async Task<IEnumerable<PortfolioAccount>> GetPortfolioAccount(int ClientId)
        {
            var customer = (await _unitOfWork.CustomerRepository.SelectWhere(c => c.ClientId == ClientId)).Select(c => c.CustomerId).ToArray();

            var Institution = (await _unitOfWork.InstitutionRepository.SelectWhere(c => c.ClientId == ClientId)).Select(i => i.InstitutionId).ToArray();

            var portFolioAccount = await _unitOfWork.PortfolioAccountRepository.SelectWhere(c => (customer.Contains(c.Id) || Institution.Contains(c.Id)));

            return portFolioAccount;
        }

        public async Task<IEnumerable<PortfolioClient>> GetPortfolioAccountBySearch(string search, int? limit)
        {
            var Includes = new[]
            {
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(PortfolioAccount.Client)}.{nameof(Client.Institution)}",

            };
            var data = (await _unitOfWork.PortfolioAccountRepository.SelectWhereInclude(Includes, x => EF.Functions.Like(x.Client.Customer.FirstName, $"%{search}%")
                          || EF.Functions.Like(x.Client.Customer.MiddleName, $"%{search}%")
                          || EF.Functions.Like(x.Client.Customer.LastName, $"%{search}%")
                          || EF.Functions.Like(x.Client.Institution.Name, $"%{search}%")
                          || EF.Functions.Like(x.PortfolioAccountNumber, $"%{search}%")
                          && x.IsActive
                          ))
               .Take(limit ?? 50);

            return data.Select(a => new PortfolioClient
            {
                PortfolioAccountId = a.Id,
                PortfolioAccountNumber = a.PortfolioAccountNumber,
                Name = (a.Client.ClientType == ClientType.Individual) ? a.Client.Customer.FullName() : a.Client.Institution.Name
            });
        }
    }
}
