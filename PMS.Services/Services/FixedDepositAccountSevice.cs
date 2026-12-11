using PMS.Entity.DTO.FixedReturnDto;
using PMS.Entity.Entity.FixedReturn;
using PMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PMS.Services.Mapping;
using System.Threading.Tasks;
using PMS.Services.Infrastructure;
using PMS.Entity.Model;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using PMS.Entity.DTO;
using System.Configuration;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PMS.Services.Services
{
    public interface IFixedDepositAccountSevice
    {
        Task<PagedObject<FixedDepositAccountDto>> GetAllFixedDepositAccount(int? clientId, DateTime? fdCreatedDate, DateTime? fdMaturityDate, int? bfiBankId, int? bfiForInterestID, int? bfiBranchId, int pageSize, int pageNo);
        Task<FixedDepositAccountDto> GetFixedDepositAccountById(int id);
        Task<FixedDepositAccountDto> SaveFixedDepositAccount(FixedDepositAccountDto fixedDepositAccountDto);
        Task<FixedDepositAccountDto> UpdateFixedDepositAccount(int id, FixedDepositAccountDto fixedDepositAccountDto);
        Task<PagedObject<FixedDepositAccountDto>> SearchFixedDepositAccount(int? relationManagerId, DateTime? fdCreatedDate, int? bfiForInterestID, int? bfiBankId, int pageSize, int pageNo);
        Task<bool> DeleteFixedDepositAccount(int id, string deleteRemarks);
        public Task<BfiFdReportDto> GetBFIReport(int pageSize, int pageNo,int? BfiId, int? BfiBranchId,string BfiName,string BfiBranchName);
        public Task<FDExpirationReportDto> GetExpirationReport(int pageSize, int pageNo, int? clientId, DateTime? From, DateTime? To);
        Task<IpsFundTransferDto> GetIpsFundTransfer(int bfiId, int bfiBranchId);
        Task<FRReceiptDto> GetFRReceipt(int id);
        Task<string> GetMemoData(int BfiId, int ClientId, string AccountNumber);
        /*
        Task<PagedObject<FDInterestCalculationDto>> GetFDInterestDetails(int pageSize, int pageNo);
        Task<FDInterestCalculationReferenceBranchDto> GetFDInterestDetailsReferenceBranchOnly(int pageSize, int pageNo);
        */
        Task<FDInterestCalculationSolo> GetInterestClientWiseSolo(int fdId, DateTime? StartDate, DateTime? EndDate);
        Task<IEnumerable<FRAccountListDto>> GetAllFixedDepositAccount();

        Task<ModelStateDictionary> CheckBfiLimit(int bfiId, decimal InvestmentAmount, int? id);
    }
    public class FixedDepositAccountSevice : IFixedDepositAccountSevice
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUpdateHistoryService<FixedDepositAccount> _updateHistoryService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IFiscalPeriodService _fiscalPeriodService;
        private readonly IBankAssesmentParameterService _bankAssesmentParameterService;
        private readonly IFiscalYearService _fiscalYearService;
        private readonly IConfiguration _configuration;

        public FixedDepositAccountSevice(IUnitOfWork unitOfWork,
                                         IUpdateHistoryService<FixedDepositAccount> updateHistoryService,
                                         IDeleteHistoryService deleteHistoryService,
                                         IFiscalPeriodService fiscalPeriodService,
                                         IBankAssesmentParameterService bankAssesmentParameterService,
                                         IFiscalYearService fiscalYearService,
                                         IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _updateHistoryService = updateHistoryService;
            _deleteHistoryService = deleteHistoryService;
            _fiscalPeriodService = fiscalPeriodService;
            _bankAssesmentParameterService = bankAssesmentParameterService;
            _fiscalYearService = fiscalYearService;
            _configuration = configuration;
        }


        //get by id....
        public async Task<FixedDepositAccountDto> GetFixedDepositAccountById(int id)
        {
            var includes = new string[]
            {
                nameof(FixedDepositAccount.RelationManager),
                nameof(FixedDepositAccount.ReferringBranch),
                nameof(FixedDepositAccount.BfiForInterest),
                nameof(FixedDepositAccount.BfiBranch),
                $"{nameof(FixedDepositAccount.BFI)}.{nameof(BFI.Bank)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
                nameof(FixedDepositAccount.FDRiskProfilings)
            };

            var fixedDepositAccount = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(includes, fda => fda.Id == id && fda.IsActive == true)).FirstOrDefault();
            return fixedDepositAccount.ToDto();
        }

        //get All....
        public async Task<PagedObject<FixedDepositAccountDto>> GetAllFixedDepositAccount(int? clientId, DateTime? fdCreatedDate, DateTime? fdMaturityDate, int? bfiBankId, int? bfiForInterestID, int? bfiBranchId, int pageSize, int pageNo)
        {
            var includes = new string[]
           {
                nameof(FixedDepositAccount.RelationManager),
                nameof(FixedDepositAccount.ReferringBranch),
                nameof(FixedDepositAccount.BfiForInterest),
                nameof(FixedDepositAccount.BfiBranch),
                $"{nameof(FixedDepositAccount.BFI)}.{nameof(BFI.Bank)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
                nameof(FixedDepositAccount.FDRiskProfilings)
           };
            var fixedDepositAccountList = await _unitOfWork.FixedDepositAccountRepository.SelectWhereIncludeQuery(includes,
                 fda => (!clientId.HasValue || fda.ClientId == clientId)
                      && (!fdCreatedDate.HasValue || fda.AccountOpeningDate.Date == fdCreatedDate.Value.Date)
                      && (!fdMaturityDate.HasValue || fda.AccountMaturityDate.Date == fdMaturityDate.Value.Date)
                      && (!bfiBankId.HasValue || fda.BfiId == bfiBankId)
                      && (!bfiForInterestID.HasValue || fda.BfiForInterestId == bfiForInterestID)
                      && (!bfiBranchId.HasValue || fda.BfiBranchId == bfiBranchId)
                      && fda.IsActive == true
                        ).PageAsync(pageSize, pageNo);
            var fixedDepositAccountDtoList = new PagedObject<FixedDepositAccountDto>(fixedDepositAccountList.Contents.ConvertAll(fda => fda.ToDto()), fixedDepositAccountList.TotalPages, fixedDepositAccountList.CurrentPage);
            return fixedDepositAccountDtoList;
        }

        //post....
        public async Task<FixedDepositAccountDto> SaveFixedDepositAccount(FixedDepositAccountDto fixedDepositAccountDto)
        {
            var fixedDepositAccount = fixedDepositAccountDto.ToEntity();
            await _unitOfWork.FixedDepositAccountRepository.Insert(fixedDepositAccount);
            await _unitOfWork.SaveAsync();
            return fixedDepositAccount.ToDto();
        }

        // update..
        public async Task<FixedDepositAccountDto> UpdateFixedDepositAccount(int id, FixedDepositAccountDto fixedDepositAccountDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var includes = new string[]
              {
                nameof(FixedDepositAccount.FDRiskProfilings),
              };
                var fixedDepositAccount = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereIncludeWithTracking
                    (includes,x=>x.Id==id && x.IsActive)).SingleOrDefault();
                if (fixedDepositAccount == null)
                {
                    return null;
                }
                var OldData = fixedDepositAccount;
                fixedDepositAccount.AccountOpeningDate = fixedDepositAccountDto.AccountOpeningDate;
                fixedDepositAccount.AccountMaturityDate = fixedDepositAccountDto.AccountMaturityDate;
                fixedDepositAccount.AccountNumber = fixedDepositAccountDto.AccountNumber;
                fixedDepositAccount.InterestAccountNumber = fixedDepositAccountDto.InterestAccountNumber;
                fixedDepositAccount.AccountTitles = fixedDepositAccountDto.AccountTitles;
                fixedDepositAccount.InvestmentAmount = fixedDepositAccountDto.InvestmentAmount;
                fixedDepositAccount.InterestRate = fixedDepositAccountDto.InterestRate;
                fixedDepositAccount.ClientInterestRate = fixedDepositAccountDto.ClientInterestRate;
                fixedDepositAccount.OwnSharePercent = fixedDepositAccountDto.OwnSharePercent;
                fixedDepositAccount.BranchSharePercent = fixedDepositAccountDto.BranchSharePercent;
                fixedDepositAccount.SebonCommissionPercent = fixedDepositAccountDto.SebonCommissionPercent;
                fixedDepositAccount.TdsPercent = fixedDepositAccountDto.TdsPercent;
                fixedDepositAccount.RelationManagerId = fixedDepositAccountDto.RelationManagerId;
                fixedDepositAccount.ReferringBranchId = fixedDepositAccountDto.ReferringBranchId;
                fixedDepositAccount.BfiForInterestId = fixedDepositAccountDto.BfiForInterestId;
                fixedDepositAccount.BfiBranchId = fixedDepositAccountDto.BfiBranchId;
                fixedDepositAccount.BfiId = fixedDepositAccountDto.BfiId;
                fixedDepositAccount.ClientId = fixedDepositAccountDto.ClientId;
                fixedDepositAccount.ReceiptNumber = fixedDepositAccountDto.ReceiptNumber;
                fixedDepositAccount.ReferredBy = fixedDepositAccount.ReferredBy;
                _unitOfWork.FixedDepositAccountRepository.Update(fixedDepositAccount);
                if (fixedDepositAccountDto.FDRiskProfilingDto.Count()>0)
                {
                    foreach (var item in fixedDepositAccountDto.FDRiskProfilingDto)
                    {
                        item.FDAccountId = id;
                        if (item.Id == 0)
                            await _unitOfWork.FDRiskProfilingRepository.Insert(item.ToEntity());
                        else
                            _unitOfWork.FDRiskProfilingRepository.Update(item.ToEntity());
                    }
                }
                //update history module
                var NewData = fixedDepositAccount;
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.FixedDepositAccount, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return fixedDepositAccount.ToDto();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        //search....
        public async Task<PagedObject<FixedDepositAccountDto>> SearchFixedDepositAccount(int? relationManagerId, DateTime? fdCreatedDate, int? bfiForInterestID, int? bfiBankId, int pageSize, int pageNo)
        {
            var includes = new string[]
            {
                nameof(FixedDepositAccount.RelationManager),
                nameof(FixedDepositAccount.BfiForInterest),
                nameof(FixedDepositAccount.BFI),
            };

            var fixedDepositAccountList = await _unitOfWork.FixedDepositAccountRepository.SelectWhereIncludeQuery(includes,
                fda => (relationManagerId == null && fdCreatedDate == null && bfiForInterestID == null && bfiBankId == null)
                || (fda.RelationManager.Id == relationManagerId || fda.CreatedDate == fdCreatedDate || fda.BfiForInterest.Id == bfiForInterestID || fda.BFI.Id == bfiBankId)
                ).PageAsync(pageSize, pageNo);

            var fixedDepositAccountDtoList = new PagedObject<FixedDepositAccountDto>(fixedDepositAccountList.Contents.ConvertAll(fda => fda.ToDto()), fixedDepositAccountList.TotalPages, fixedDepositAccountList.CurrentPage);
            return fixedDepositAccountDtoList;
        }

        public async Task<bool> DeleteFixedDepositAccount(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var fixedDepositAccount = await _unitOfWork.FixedDepositAccountRepository.GetById(id);
                if (fixedDepositAccount is null)
                    return false;
                fixedDepositAccount.IsActive = false;
                _unitOfWork.FixedDepositAccountRepository.Update(fixedDepositAccount);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.FixedDepositAccount, id, deleteRemarks);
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

        public async Task<BfiFdReportDto> GetBFIReport(int pageSize, int pageNo,int? BfiId,int ?BfiBranchId,string BfiName,string BfiBranchName)
        {
            var includes = new string[]
            {
                $"{nameof(FixedDepositAccount.BFI)}.{nameof(BFI.Bank)}",
            };
            var BfiFdLimits = await _unitOfWork.FDLimitRepository.SelectWhere(x => x.IsActive);
            var sumdata = (await _unitOfWork.FixedDepositAccountRepository.SelectWhere(x => x.IsActive == true)).AsQueryable();
            var detailsData = await _unitOfWork.FixedDepositAccountRepository.SelectWhereIncludeQuery(includes, 
                x => x.IsActive == true
                &&  (!BfiId.HasValue || x.BfiId==BfiId)
                && (!BfiBranchId.HasValue || x.BfiBranchId==BfiBranchId)
                && (string.IsNullOrWhiteSpace(BfiName) || EF.Functions.Like(x.BFI.Bank.BankName, $"%{BfiName}%"))
                && (string.IsNullOrWhiteSpace(BfiBranchName) || EF.Functions.Like(x.BfiBranch.BranchName, $"%{BfiBranchName}%"))
                ).
                         GroupBy(x => new { x.BfiId, x.BFI.Bank.BankName, x.BfiBranch.BranchName })
                        .Select(x => new
                        {
                            BfiId = x.Key.BfiId,
                            BfiBank = x.Key.BankName,
                            Clients = x.Count(),
                            Branch = x.Key.BranchName,
                            FixedDeposit = x.Sum(x => x.InvestmentAmount)
                        })
               .PageAsync(pageSize, pageNo);
            var detailsDatafilter = new PagedObject<BfiFDReport>(detailsData.Contents.ConvertAll
                (r => new BfiFDReport
                {
                    BfiBank = r.BfiBank,
                    Limit = BfiFdLimits.Where(a => a.BfiId == r.BfiId).Select(a => a.Amount).FirstOrDefault(),
                    Clients = r.Clients,
                    Branch = r.Branch,
                    FixedDeposit = r.FixedDeposit
                }

                )

                , detailsData.CurrentPage, detailsData.TotalPages);
            return new BfiFdReportDto
            {
                TotalClient = sumdata.Count(),
                TotalDeposit = sumdata.Sum(x => x.InvestmentAmount),
                BfiDetail = detailsDatafilter
            };


        }

        public async Task<FDExpirationReportDto> GetExpirationReport(int pageSize, int pageNo,int?clientId,DateTime? From,DateTime? To)
        {
            var includes = new string[]
           {
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
           };

            var TotalClientsMaturityWithinOneWeek = _unitOfWork.FixedDepositAccountRepository.SelectWhereIncludeQuery(includes,
                x => EF.Functions.DateDiffDay(DateTime.Now.Date, x.AccountMaturityDate.Date) <= 7
                    && EF.Functions.DateDiffDay(DateTime.Now.Date, x.AccountMaturityDate.Date) >= 0
                    && x.IsActive == true)
                .GroupBy(x => new { x.ClientId })
                .Select(x => new
                {
                    MaturityClientWithinOneWeek = x.Key.ClientId
                }
                );
            var ExpirationData = await _unitOfWork.FixedDepositAccountRepository.SelectWhereIncludeQuery(includes,
                                  x => x.IsActive == true
                                 && EF.Functions.DateDiffDay(DateTime.Now.Date, x.AccountMaturityDate.Date) >= 0

                                 && (!clientId.HasValue || x.ClientId==clientId)
                                 && (!From.HasValue || x.AccountMaturityDate.Date>=From.Value.Date)
                                 && (!To.HasValue || x.AccountMaturityDate.Date<=To.Value.Date)
                                 )
                        .GroupBy(x => new
                        {
                            x.ClientId,
                            v = x.Client.Customer != null ? x.Client.Customer.FirstName + " " + (string.IsNullOrEmpty(x.Client.Customer.MiddleName) ? string.Empty : x.Client.Customer.MiddleName + " ") + x.Client.Customer.LastName
                             : x.Client.Institution.Name,
                            x.AccountMaturityDate
                        })
                         .Select(a => new FDExpirationDetails
                         {
                             ClientId = a.Key.ClientId,
                             ClientName = a.Key.v,
                             MaturityDate = a.Key.AccountMaturityDate.Date,
                             RemainingMaturityDays = (a.Key.AccountMaturityDate.Date.Subtract(DateTime.Now.Date).Days) + " days"
                         }).PageAsync(pageSize, pageNo);
            var detailsDatafilter = new PagedObject<FDExpirationDetails>(ExpirationData.Contents, ExpirationData.CurrentPage, ExpirationData.TotalPages);
            return new FDExpirationReportDto
            {
                MaturityClientWithinOneWeek = TotalClientsMaturityWithinOneWeek.Count(),
                ExpirationDetails = ExpirationData
            };
        }

        public async Task<IpsFundTransferDto> GetIpsFundTransfer(int bfiId, int bfiBranchId)
        {

            //BfiBankAccount Related//
            var Includes = new[]
           {
                $"{nameof(BFIBankAccount.Bfi)}.{nameof(BFI.Bank)}",
                nameof(BFIBankAccount.BfiBranch)
            };

            var BfiSumData = (await _unitOfWork.FixedDepositAccountRepository.SelectWhere(x => x.BfiId == bfiId
            && x.IsActive == true)).Sum(x => x.InvestmentAmount);

            var data = (await _unitOfWork.BFIBankRepository.SelectWhereInclude(Includes,
                x => x.BfiId == bfiId && x.BfiBranchId == bfiBranchId && x.IsActive == true
               ))
               .Select(x => new IpsFundTransferDto
               {
                   SourceAccount = new SourceAccountDto
                   {
                       AccountTitle = "Nabil Investment Banking Ltd.",
                       BankName = x.Bfi.Bank.BankName,
                       AccountNo = x.BankAccountNo,
                       Branch = x.BfiBranch.BranchName,
                       AmountInNpr = BfiSumData,
                       AmountInWords = AmountInWordsGenerator.GenerateAmountInWords(BfiSumData)
                   },
                   Destinationaccount = new DestinationaccountDto
                   {
                       BankName = "Nabil Bank Ltd.",
                       AccountTitle = "Anish Tandukar", //To be Changed Later
                       AccountNo = "14246504601750", //To be Changed Later
                       Branch = "Head Office",
                       AmountInNpr = BfiSumData,
                       AmountInWords = AmountInWordsGenerator.GenerateAmountInWords(BfiSumData)
                   }
               }
                ).FirstOrDefault();




            /*

            var data = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(Includes,
               x => x.BfiId == bfiId && x.IsActive == true
              )).AsQueryable().Select(x => new IpsFundTransferDto
              {
                  SourceAccount = new SourceAccountDto
                  {
                      AccountTitle = "Nabil Investment Banking Ltd.",
                      BankName = x.BFI.Bank.BankName,
                      AccountNo = x.AccountNumber,
                      Branch = x.ReferringBranch.CompanyBranchName,
                      AmountInNpr = "NPR. " + x.InvestmentAmount,
                      AmountInWords = AmountInWordsGenerator.GenerateAmountInWords(x.InvestmentAmount)
                  },
                  Destinationaccount = new DestinationaccountDto
                  {
                      BankName = x.BfiForInterest.BankName,
                      AccountTitle = x.Client.Customer.FullName() ?? x.Client.Institution.Name,
                      AccountNo = x.InterestAccountNumber,
                      Branch = x.BfiBranch.BranchName,
                      AmountInNpr = "NPR. " + x.InvestmentAmount,
                      AmountInWords = AmountInWordsGenerator.GenerateAmountInWords(x.InvestmentAmount)
                  }
              }
               ).SingleOrDefault();
*/



            return data;
        }


        public async Task<FRReceiptDto> GetFRReceipt(int id)
        {
            var Includes = new[]
           {
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}.{nameof(Customer.Addresses)}.{nameof(Address.District)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}.{nameof(Institution.Address)}.{nameof(Address.District)}",
            };
            var resultdata = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(Includes,
                x => x.Id == id)).Select
                (x => new
                {
                    DepositorsName = x.Client.Customer != null ? x.Client.Customer.FullName() : x.Client.Institution.Name,
                    DepositorsAddress = new
                    {
                        Customer = x.Client.Customer?.Addresses.ToDto(),
                        Institution = x.Client.Institution?.Address.ToInstitutionAddressDto(),
                    },
                    FixedDepositNo = x.AccountNumber,
                    DepositDate = x.AccountOpeningDate,
                    DepositAmountInFig = x.InvestmentAmount,
                    DepositAmountInWords = "NPR " + AmountInWordsGenerator.GenerateAmountInWords(x.InvestmentAmount),
                    InterestPaymentMethod = "QUARTERLY",
                    DepositPeriod = TimePeriodGenerator.GetTimePeriod(x.AccountOpeningDate, x.AccountMaturityDate),
                    MaturityDate = x.AccountMaturityDate,
                    InterestRate = x.ClientInterestRate,
                    AccountNo = x.InterestAccountNumber,
                }
                );

            var result = resultdata.Select(r => new FRReceiptDto
            {
                DepositorsName = r.DepositorsName,
                CurrentAddress = r.DepositorsAddress.Customer != null ?
                   r.DepositorsAddress.Customer.CurrentMunicipality + " " +
                   r.DepositorsAddress.Customer.CurrentWardNo + " ," +
                   r.DepositorsAddress.Customer.CurrentDistrictName :
                   r.DepositorsAddress.Institution.Municipality + " " +
                   r.DepositorsAddress.Institution.WardNo + " ," +
                   r.DepositorsAddress.Institution.DistrictName,

                PermanentAddress = r.DepositorsAddress.Customer != null ?
                   r.DepositorsAddress.Customer.PermanentMunicipality + " " +
                   r.DepositorsAddress.Customer.PermanentWardNo + " ," +
                   r.DepositorsAddress.Customer.PermanentDistrictName :
                   r.DepositorsAddress.Institution.Municipality + " " +
                   r.DepositorsAddress.Institution.WardNo + " ," +
                   r.DepositorsAddress.Institution.DistrictName,

                FixedDepositNo = r.FixedDepositNo,
                DepositDate = r.DepositDate,
                DepositAmountInFig = r.DepositAmountInFig,
                DepositAmountInWords = r.DepositAmountInWords,
                InterestPaymentMethod = r.InterestPaymentMethod,
                DepositPeriod = r.DepositPeriod,
                MaturityDate = r.MaturityDate,
                InterestRate = r.InterestRate,
                AccountNo = r.AccountNo
            }).SingleOrDefault();
            return result;
        }

        public async Task<string> GetMemoData(int BfiId, int ClientId, string AccountNumber)
        {
            var CurrentfiscalYear = (await _fiscalYearService.GetFiscalYear(DateTime.Now.Date)).SingleOrDefault();
            var PreviousFiscalYear = (await _unitOfWork.FiscalYearRepository.GetAll()).OrderByDescending(x => x.StartDate).Where(x => x.StartDate < CurrentfiscalYear.StartDate).FirstOrDefault();
            //Audited Report of Previous FiscalYear Annual
            var PreviousFiscalData = await _bankAssesmentParameterService.GetBFIIndicator(BfiId, PreviousFiscalYear.Id, FiscalPaymentPeriod.Annual, BankAssessmentParameterType.Audited);
            if (PreviousFiscalData is null)
                return null;

            //Unaudited Report  of Current FiscalYear  LatestQuater
            var QuaterLatest = (await _unitOfWork.BankAssessmentParameterRepository.SelectWhere(x => x.FiscalYearId == CurrentfiscalYear.Id && x.FiscalPaymentPeriod != FiscalPaymentPeriod.Annual && x.BankAssessmentParameterType == BankAssessmentParameterType.Unaudited)).Max(x => x.FiscalPaymentPeriod);
            var CurrentFiscalData = await _bankAssesmentParameterService.GetBFIIndicator(BfiId, CurrentfiscalYear.Id, QuaterLatest, BankAssessmentParameterType.Unaudited);
            if (CurrentFiscalData is null)
                return null;

            //MemoProductReport
            var ProductData = await GetMemoProductReport(BfiId, ClientId, AccountNumber);
            if (ProductData is null)
                return null;

            //MemoClientPortfolioReport
            var PortfolioData = await GetMemoClientPortfolioReport(BfiId, ClientId, AccountNumber);
            if (PortfolioData is null)
                return null;

            string QuaterName = "";
            switch (QuaterLatest)
            {
                case FiscalPaymentPeriod.FirstQuater:
                    QuaterName = "Q1";
                    break;
                case FiscalPaymentPeriod.SecondQuater:
                    QuaterName = "Q2";
                    break;
                case FiscalPaymentPeriod.ThirdQuater:
                    QuaterName = "Q3";
                    break;
                case FiscalPaymentPeriod.FourthQuater:
                    QuaterName = "Q4";
                    break;
                default:
                    QuaterName = "Q1";
                    break;
            }

            var Template = (await _unitOfWork.MemoTemplateRepository.GetAll()).Where(x => x.TemplateName == "Memo").SingleOrDefault();

            var Data = Template.TemplateContent.Replace("{{ClientName}}", PortfolioData.Name).Replace("{{BfiBank}}", PortfolioData.Bank)
                              .Replace("{{TimePeriod}}", ProductData.LockInPeriod).Replace("{{InterestPercent}}", PortfolioData.GuaranteedRateofReturn)
                              .Replace("{{ReferredBy}}", PortfolioData.ReferredBy ?? "None").Replace("{{AccountNumber}}", AccountNumber)
                              .Replace("{{BankBranch}}", PortfolioData.BranchName).Replace("{{ResourceManager}}", PortfolioData.ResourceManager)
                              .Replace("{{BankClass}}", PortfolioData?.BankClass).Replace("{{Date}}", PortfolioData.FdStartDate.ToString("MMM dd, yyyy"))

                              .Replace("{{PreviousFiscalYear}}", PreviousFiscalYear.Name)
                              .Replace("{{PPaidUpCapital}}", PreviousFiscalData.PaidUpCapitalInThousands.ToString())
                              .Replace("{{PCAR}}", PreviousFiscalData.CAR.ToString()).Replace("{{PNPL}}", PreviousFiscalData.NPA.ToString())
                              .Replace("{{PCDRatio}}", PreviousFiscalData.CDRatio.ToString()).Replace("{{PNPAT}}", PreviousFiscalData.NPA.ToString())
                              .Replace("{{PROE}}", PreviousFiscalData.ROE.ToString()).Replace("{{PNWS}}", PreviousFiscalData.NetWorthPerShare.ToString())

                              .Replace("{{CurrentFiscalYear}}", CurrentfiscalYear.Name)
                              .Replace("{{Quater}}", QuaterName)
                              .Replace("{{CPaidUpCapital}}", CurrentFiscalData.PaidUpCapitalInThousands.ToString())
                              .Replace("{{CCAR}}", CurrentFiscalData.CAR.ToString()).Replace("{{CNPL}}", CurrentFiscalData.NPA.ToString())
                              .Replace("{{CCDRatio}}", CurrentFiscalData.CDRatio.ToString()).Replace("{{CNPAT}}", CurrentFiscalData.NPA.ToString())
                              .Replace("{{CROE}}", CurrentFiscalData.ROE.ToString()).Replace("{{CNWS}}", CurrentFiscalData.NetWorthPerShare.ToString())

                              .Replace("{{ProfitWithdraw}}", ProductData.ProfitWithdrawlOption.ToString())
                              .Replace("{{InvestmentAmount}}", ProductData.InvestmentAmount.ToString())
                              .Replace("{{AMC}}", ProductData.AMC.ToString())
                              .Replace("{{RPB}}", ProductData.ReturnPayableBasis.ToString())
                              .Replace("{{ExitLoad}}", ProductData.ExitLoad.ToString())
                              .Replace("{{GuaranteedRate}}", ProductData.GuaranteedRate.ToString() + " %")
                              ;

            return Data;
        }

        public async Task<MemoProduct> GetMemoProductReport(int BfiId, int clientId, string AccountNumber)
        {
            var includes = new string[]
            {
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
            };

            //Exit Load  
            var ExitLoad = (await _unitOfWork.ChargeRateRepository.SelectWhere(x => x.ChargeId == int.Parse(_configuration["ChargeIds:ExitLoadFee"]))).Select(x => x.Rate).FirstOrDefault();

            var MemoProductReport = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(includes, fda => fda.IsActive == true
             && fda.ClientId == clientId && fda.BfiId == BfiId && fda.AccountNumber == AccountNumber)).Select
            (
                fda =>
             new MemoProduct
             {
                 SN = 1,
                 Name = fda.Client.Customer != null ? fda.Client.Customer.FullName() : fda.Client.Institution.Name,
                 InvestmentAmount = fda.InvestmentAmount,
                 AMC = 0, //To be changed later
                 GuaranteedRate = fda.ClientInterestRate,
                 ReturnPayableBasis = "Quarterly",//TO be changed later if required
                 LockInPeriod = TimePeriodGenerator.GetTimePeriod(fda.AccountOpeningDate, fda.AccountMaturityDate),
                 ExitLoad = Math.Round(ExitLoad, 2),
                 ProfitWithdrawlOption = "YES",//TO be changed later if required
             }
            ).FirstOrDefault(); //must return single record to be checked later
            return MemoProductReport;
        }

        public async Task<MemoClientPortFolio> GetMemoClientPortfolioReport(int BfiId, int clientId, string AccountNumber)
        {
            var includes = new string[]
            {
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
                $"{nameof(FixedDepositAccount.BFI)}.{nameof(BFI.Bank)}",
                nameof(FixedDepositAccount.RelationManager),
                nameof(FixedDepositAccount.ReferringBranch),
            };
            var MemoClientPortfolio = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(includes, fda => fda.IsActive == true
             && fda.ClientId == clientId && fda.BfiId == BfiId && fda.AccountNumber == AccountNumber)).Select
            (
                fda =>
             new MemoClientPortFolio
             {
                 SN = 1,
                 Name = fda.Client.Customer != null ? fda.Client.Customer.FullName() : fda.Client.Institution.Name,
                 InvestmentAmount = fda.InvestmentAmount,
                 Bank = fda.BFI.Bank.BankName,
                 NatureofInvestment = "Fixed Return", //Static to be checked later
                 GuaranteedRateofReturn = fda.ClientInterestRate + "%",
                 BankClass = fda.BFI.Bank.BankClass,
                 ResourceManager = fda.RelationManager.FullName,
                 BranchName = fda.ReferringBranch.CompanyBranchName,
                 AccountNumber = fda.AccountNumber,
                 FdStartDate = fda.AccountOpeningDate,
                 ReferredBy = fda.ReferredBy,
             }
            ).FirstOrDefault(); //must return single record to be checked later
            return MemoClientPortfolio;
        }

        /*
        public async Task<PagedObject<FDInterestCalculationDto>> GetFDInterestDetails(int pageSize, int pageNo)
        {
            var data = await FDInterestDetailsCalculation(null, null);

            var result = data.Select(r =>
                 new FDInterestCalculationDto
                 {
                     NameofClient = r.NameofClient,
                     InvestmentAmount = r.InvestmentAmount,
                     NameofBank = r.NameofBank,
                     FDOpeningDate = r.FDOpeningDate,
                     InterestRate = r.InterestRate,
                     MaturityDate = r.MaturityDate,
                     AccountwithNabil = r.AccountwithNabil,
                     InterestStartDate = r.InterestStartDate,
                     InterestEndDate = r.InterestEndDate,
                     DaysInUptoFDMaturity = r.DaysInUptoFDMaturity,
                     BankInterestGross = r.BankInterestGross,
                     BankTDS = r.BankTDS,
                     BankInterestNet = r.BankInterestNet,
                     GuranteedReturn = r.GuranteedReturn,
                     ReferringBranch = r.ReferringBranch,
                     GrossInterestPayable = r.GrossInterestPayable,
                     TDS = r.TDS,
                     NetInterestPayable = r.NetInterestPayable,
                     TotalIncome = r.TotalIncome,
                     SebonCommission = r.SebonCommission,
                     NetCommission = r.NetCommission,
                     ShareofNI = r.ShareofNI,
                     ShareofBranch = r.ShareofBranch,
                     Nature = r.Nature
                 }
                ).Page(pageSize, pageNo);
            return new PagedObject<FDInterestCalculationDto>(result.Contents, result.CurrentPage, result.TotalPages);
        }

        public async Task<FDInterestCalculationReferenceBranchDto> GetFDInterestDetailsReferenceBranchOnly(int pageSize, int pageNo)
        {
            var data = await FDInterestDetailsCalculation(true, null);
            var total = data.Select(x => new FdInterestCalculationTotal
            {
                TotalInvestmentAmount = data.Sum(x => x.InvestmentAmount),
                TotalBankInterestGross = data.Sum(x => x.BankInterestGross),
                TotalBankTDS = data.Sum(x => x.BankTDS),
                TotalBankInterestNet = data.Sum(x => x.BankInterestNet),
                TotalGrossInterestPayable = data.Sum(x => x.GrossInterestPayable),
                TotalTDS = data.Sum(x => x.TDS),
                TotalNetInterestPayable = data.Sum(x => x.NetInterestPayable),
                TotalTotalIncome = data.Sum(x => x.TotalIncome),
                TotalSebonCommission = data.Sum(x => x.SebonCommission),
                TotalNetCommission = data.Sum(x => x.NetCommission),
                TotalShareofNI = data.Sum(x => x.ShareofNI),
                TotalShareofBranch = data.Sum(x => x.ShareofBranch)
            }).FirstOrDefault();

            var filterResult = new PagedObject<FDInterestCalculationDetailsDto>(data.Page(pageSize, pageNo).Contents, data.Page(pageSize, pageNo).CurrentPage, data.Page(pageSize, pageNo).TotalPages);
            return new FDInterestCalculationReferenceBranchDto
            {
                FdInterestCalculationTotal = total,
                FDInterestCalculation = filterResult
            };


        }
        */

        public async Task<FDInterestCalculationSolo> GetInterestClientWiseSolo(int fdId, DateTime? StartDate, DateTime? EndDate)
        {
            var QuaterlyRangeData = new List<QuaterlyPeriodDto>();

            // fd data  for filtering fiscal Year
            var FdData = (await _unitOfWork.FixedDepositAccountRepository.SelectWhere(x => x.Id == fdId && x.IsActive)).FirstOrDefault();
            if (EndDate > FdData.AccountMaturityDate.Date)
                EndDate = FdData.AccountMaturityDate.Date;
            if (StartDate < FdData.AccountOpeningDate)
                StartDate = FdData.AccountOpeningDate.Date;
            if (!StartDate.HasValue && !EndDate.HasValue)
            {
                StartDate = FdData.AccountOpeningDate.Date;
                EndDate = FdData.AccountMaturityDate.Date;
            }

            var FiscalYear = (await _fiscalYearService.GetFiscalYearByDateRange(StartDate, EndDate)).Select(x => x.Id);
            foreach (var id in FiscalYear)
            {
                var Quater = await _fiscalPeriodService.GetFiscalPeriodQuaterWiseDate(id);
                QuaterlyRangeData.AddRange(Quater);
            }
            var FinalDataQuaters = QuaterlyRangeData.Where(x => (!StartDate.HasValue || x.StartDate <= EndDate) && (!EndDate.HasValue || x.EndDate >= StartDate));
            var FinalInterestData = (await FDInterestCalculation(fdId, FinalDataQuaters));

            if (FinalInterestData.Count() == 0)
                return null;

            var interestCalculationSoloDetails = FinalInterestData.Select((r, i) =>
            new InterestCalculationSoloDetails
            {
                SN = i + 1,
                NameofClient = r.NameofClient,
                InvestmentAmount = r.InvestmentAmount,
                PlacementBank = r.NameofBank,
                FDOpeningDate = r.FDOpeningDate,
                InterestRate = r.InterestRate,
                PayableDate = r.MaturityDate,
                Tenure = r.Tenure,
                AccountwithNabil = r.AccountwithNabil,
                FdAccountNumber = r.FdAccountNumber,
                InterestStartDate = r.InterestStartDate,
                InterestEndDate = r.InterestEndDate,
                DaysInUptoFDMaturity = r.DaysInUptoFDMaturity,
                BankInterestGross = r.BankInterestGross,
                BankTDS = r.BankTDS,
                BankInterestNet = r.BankInterestNet,
                GuranteedReturn = r.GuranteedReturn,
                ReferringBranch = r.ReferringBranch,
                GrossInterestPayable = r.GrossInterestPayable,
                TDS = r.TDS,
                NetInterestPayable = r.NetInterestPayable,
                TotalIncome = r.TotalIncome,
                SebonCommission = r.SebonCommission,
                NetCommission = r.NetCommission,
                ShareofNI = r.ShareofNI,
                ShareofBranch = r.ShareofBranch
            }
            );
            var InterestCalculationSoloSummary = new InterestCalculationSoloSummary
            {
                PrincipalAmount = interestCalculationSoloDetails.FirstOrDefault().InvestmentAmount,
                Interest = interestCalculationSoloDetails.Sum(x => x.NetInterestPayable),
                Total = interestCalculationSoloDetails.FirstOrDefault().InvestmentAmount + interestCalculationSoloDetails.Sum(x => x.NetInterestPayable),
                ExitLoad = 0,
                NetPayableNPR = interestCalculationSoloDetails.FirstOrDefault().InvestmentAmount + interestCalculationSoloDetails.Sum(x => x.NetInterestPayable) - 0,
            };
            return new FDInterestCalculationSolo
            {
                InterestCalculationSoloDetails = interestCalculationSoloDetails,
                InterestCalculationSoloSummary = InterestCalculationSoloSummary,
            };

        }


        public async Task<IEnumerable<FDInterestCalculationDetailsDto>> FDInterestDetailsCalculation(bool? referringBranch, int? clientId)
        {
            var includes = new string[]
           {
                $"{nameof(FixedDepositAccount.BFI)}.{nameof(BFI.Bank)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
                nameof(FixedDepositAccount.ReferringBranch)
           };
            var data = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(includes, x => x.IsActive == true
                       && (!referringBranch.HasValue || referringBranch.HasValue == (x.ReferringBranch != null))
                       && (!clientId.HasValue || x.ClientId == clientId)
            )).AsQueryable()
                .Select(x => new
                {
                    NameofClient = x.Client.Customer != null ? x.Client.Customer.FullName() : x.Client.Institution.Name,
                    InvestmentAmount = x.InvestmentAmount,
                    NameofBank = x.BFI.Bank.BankName,
                    FDOpeningDate = x.AccountOpeningDate,
                    InterestRate = Math.Round(x.InterestRate, 2).ToString() + "%",
                    MaturityDate = x.AccountMaturityDate,
                    AccountwithNabil = x.InterestAccountNumber,
                    FdAccountNumber = x.AccountNumber,
                    InterestStartDate = x.AccountOpeningDate,//TODo Changed Later
                    InterestEndDate = x.AccountMaturityDate,//ToDo changed Later
                    DaysInUptoFDMaturity = x.AccountMaturityDate.Date.Subtract(x.AccountOpeningDate.Date).Days,//ToDo ChangedLater
                    BankInterestGross = Math.Round(x.InvestmentAmount * (decimal.Parse(x.InterestRate.ToString()) / 100) / 365 * x.AccountMaturityDate.Date.Subtract(x.AccountOpeningDate.Date).Days, 2),
                    BankTDS = decimal.Parse(x.TdsPercent.ToString()) / 100,
                    BankInterestNet = 0,
                    GuranteedReturn = Math.Round(x.ClientInterestRate, 2).ToString() + "%",
                    ReferringBranch = x.ReferringBranch.CompanyBranchName,
                    GrossInterestPayable = Math.Round(x.InvestmentAmount * (decimal.Parse(x.ClientInterestRate.ToString()) / 100) / 365 * x.AccountMaturityDate.Date.Subtract(x.AccountOpeningDate.Date).Days, 2),
                    TDS = Math.Round(decimal.Parse(x.TdsPercent.ToString()) / 100, 2),
                    SebonCommission = Math.Round(decimal.Parse(x.SebonCommissionPercent.ToString()) / 100, 2),
                    ActualInterestPosted = 0,
                    ActualTDSDeducted = 0,
                }

                );

            var result = data.AsEnumerable().Select((r, i) =>
            new FDInterestCalculationDetailsDto
            {
                NameofClient = r.NameofClient,
                InvestmentAmount = r.InvestmentAmount,
                NameofBank = r.NameofBank,
                FDOpeningDate = r.FDOpeningDate,
                InterestRate = r.InterestRate,
                MaturityDate = r.MaturityDate,
                AccountwithNabil = r.AccountwithNabil,
                FdAccountNumber = r.FdAccountNumber,
                InterestStartDate = r.InterestStartDate,
                InterestEndDate = r.InterestEndDate,
                DaysInUptoFDMaturity = r.DaysInUptoFDMaturity,
                BankInterestGross = r.BankInterestGross,
                BankTDS = Math.Round(r.BankInterestGross * r.BankTDS, 2),
                BankInterestNet = Math.Round(r.BankInterestGross - (r.BankInterestGross * r.BankTDS), 2),//bankInterestNet-BankTDs
                GuranteedReturn = r.GuranteedReturn,
                ReferringBranch = r.ReferringBranch,
                GrossInterestPayable = r.GrossInterestPayable,
                TDS = Math.Round(r.GrossInterestPayable * r.TDS, 2),
                NetInterestPayable = Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2),//grossInterestPayable-Tds
                TotalIncome = Math.Round((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) //BankInterestNet
                                -
                            (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)), 2), //NetInterestPayable
                SebonCommission = Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS))
                                            -
                                (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission, 2),
                NetCommission = Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)))
                                            -
                               (((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission), 2),
                ShareofNI = r.ReferringBranch != null ? Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS))
                            -
                            (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) / 2, 2)
                            :
                            Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)))
                                    -
                            (((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission), 2),
                ShareofBranch = r.ReferringBranch != null ?
                             Math.Round((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))
                               -
                             ((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) / 2, 2)
                            : 0,
                Nature = "FDMature",
                ActualInterestPosted = null,
                ActualTDSDeducted = null,
                AmtPaidToClient = Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2),
                Balance = "(" + Math.Abs(r.ActualInterestPosted - r.ActualTDSDeducted - Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2)) + ")"
            });
            return result;
        }


        //QuaterWiseInterestCalculation
        public async Task<IEnumerable<FDInterestCalculationDetailsDto>> FDInterestCalculationQuaterWise(int? ClientId, string AccountNumber, int FiscalYearId, int Quater)
        {
            var includes = new string[]
           {
                $"{nameof(FixedDepositAccount.BFI)}.{nameof(BFI.Bank)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
                nameof(FixedDepositAccount.ReferringBranch)
           };

            var QuaterData = await _fiscalPeriodService.GetFiscalPeriodQuaterWiseDate(FiscalYearId);
            var SpecificQuater = QuaterData.Where(x => x.Quater == Quater).SingleOrDefault();
            var data = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(includes, x => x.IsActive == true
            && SpecificQuater.EndDate.Date >= x.AccountOpeningDate
            && (!ClientId.HasValue || x.ClientId == ClientId)
            && (string.IsNullOrWhiteSpace(AccountNumber) || x.AccountNumber == AccountNumber)
            )).AsQueryable()
                .Select(x => new
                {
                    NameofClient = x.Client.Customer != null ? x.Client.Customer.FullName() : x.Client.Institution.Name,
                    InvestmentAmount = x.InvestmentAmount,
                    NameofBank = x.BFI.Bank.BankName,
                    FDOpeningDate = x.AccountOpeningDate,
                    InterestRate = Math.Round(x.InterestRate, 2).ToString() + "%",
                    MaturityDate = x.AccountMaturityDate,
                    AccountwithNabil = x.InterestAccountNumber,
                    FdAccountNumber = x.AccountNumber,
                    InterestStartDate = x.AccountOpeningDate > SpecificQuater.StartDate ? x.AccountOpeningDate : SpecificQuater.StartDate,
                    InterestEndDate = x.AccountMaturityDate > SpecificQuater.EndDate ? SpecificQuater.EndDate : x.AccountMaturityDate,
                    BankInterestGross = Math.Round(x.InvestmentAmount * (decimal.Parse(x.InterestRate.ToString()) / 100) / 365 * x.AccountMaturityDate.Date.Subtract(x.AccountOpeningDate.Date).Days, 2),
                    BankTDS = decimal.Parse(x.TdsPercent.ToString()) / 100,
                    BankInterestNet = 0,
                    GuranteedReturn = Math.Round(x.ClientInterestRate, 2).ToString() + "%",
                    ReferringBranch = x.ReferringBranch.CompanyBranchName,
                    GrossInterestPayable = Math.Round(x.InvestmentAmount * (decimal.Parse(x.ClientInterestRate.ToString()) / 100) / 365 * x.AccountMaturityDate.Date.Subtract(x.AccountOpeningDate.Date).Days, 2),
                    TDS = Math.Round(decimal.Parse(x.TdsPercent.ToString()) / 100, 2),
                    SebonCommission = Math.Round(decimal.Parse(x.SebonCommissionPercent.ToString()) / 100, 2),
                    ActualInterestPosted = 0,
                    ActualTDSDeducted = 0,
                }

                );

            var result = data.AsEnumerable()
                .Where(x => x.InterestEndDate.Date > x.InterestStartDate
                        && DateTime.Now.Date >= x.InterestEndDate.Date)
                .Select((r, i) =>
            new FDInterestCalculationDetailsDto
            {
                NameofClient = r.NameofClient,
                InvestmentAmount = r.InvestmentAmount,
                NameofBank = r.NameofBank,
                FDOpeningDate = r.FDOpeningDate,
                InterestRate = r.InterestRate,
                MaturityDate = r.MaturityDate,
                AccountwithNabil = r.AccountwithNabil,
                FdAccountNumber = r.FdAccountNumber,
                InterestStartDate = r.InterestStartDate,
                InterestEndDate = r.InterestEndDate,
                DaysInUptoFDMaturity = r.InterestEndDate.Subtract(r.InterestStartDate).Days,
                Tenure = TimePeriodGenerator.GetTimePeriod(r.MaturityDate, r.FDOpeningDate),
                BankInterestGross = r.BankInterestGross,
                BankTDS = Math.Round(r.BankInterestGross * r.BankTDS, 2),
                BankInterestNet = Math.Round(r.BankInterestGross - (r.BankInterestGross * r.BankTDS), 2),//bankInterestNet-BankTDs
                GuranteedReturn = r.GuranteedReturn,
                ReferringBranch = r.ReferringBranch,
                GrossInterestPayable = r.GrossInterestPayable,
                TDS = Math.Round(r.GrossInterestPayable * r.TDS, 2),
                NetInterestPayable = Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2),//grossInterestPayable-Tds
                TotalIncome = Math.Round((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) //BankInterestNet
                                -
                            (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)), 2), //NetInterestPayable
                SebonCommission = Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS))
                                            -
                                (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission, 2),
                NetCommission = Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)))
                                            -
                               (((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission), 2),
                ShareofNI = r.ReferringBranch != null ? Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS))
                            -
                            (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) / 2, 2)
                            :
                            Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)))
                                    -
                            (((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission), 2),
                ShareofBranch = r.ReferringBranch != null ?
                             Math.Round((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))
                               -
                             ((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) / 2, 2)
                            : 0,
                Nature = "FDMature",
                ActualInterestPosted = null,
                ActualTDSDeducted = null,
                AmtPaidToClient = Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2),
                Balance = "(" + Math.Abs(r.ActualInterestPosted - r.ActualTDSDeducted - Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2)) + ")"
            });
            return result;
        }



        public async Task<IEnumerable<FDInterestCalculationDetailsDto>> FDInterestCalculation(int? fdId, IEnumerable<QuaterlyPeriodDto> QuaterlyPeriodDatas)
        {
            var includes = new string[]
           {
                $"{nameof(FixedDepositAccount.BFI)}.{nameof(BFI.Bank)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
                nameof(FixedDepositAccount.ReferringBranch)
           };

            var FinalData = new List<FDInterestCalculationDetailsDto>();
            foreach (var quaterData in QuaterlyPeriodDatas)
            {
                var data = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(includes, x => x.IsActive == true
                && quaterData.EndDate.Date >= x.AccountOpeningDate
                && (!fdId.HasValue || x.Id == fdId)
                )).AsQueryable()
                .Select(x => new
                {
                    NameofClient = x.Client.Customer != null ? x.Client.Customer.FullName() : x.Client.Institution.Name,
                    InvestmentAmount = x.InvestmentAmount,
                    NameofBank = x.BFI.Bank.BankName,
                    FDOpeningDate = x.AccountOpeningDate,
                    InterestRatePercent = Math.Round(x.InterestRate, 2).ToString() + "%",
                    InterestRate = Math.Round(decimal.Parse(x.InterestRate.ToString()) / 100, 2), //dividing by 100 for calculation
                    ClientInterestRatePercent = Math.Round(x.ClientInterestRate, 2).ToString() + "%",//guaranted return
                    ClientInterestRate = Math.Round(decimal.Parse(x.ClientInterestRate.ToString()) / 100, 2),
                    MaturityDate = x.AccountMaturityDate,
                    AccountwithNabil = x.InterestAccountNumber,
                    FdAccountNumber = x.AccountNumber,
                    InterestStartDate = x.AccountOpeningDate > quaterData.StartDate ? x.AccountOpeningDate : quaterData.StartDate,
                    InterestEndDate = x.AccountMaturityDate > quaterData.EndDate ? quaterData.EndDate : x.AccountMaturityDate,
                    BankTDS = decimal.Parse(x.TdsPercent.ToString()) / 100,
                    ReferringBranch = x.ReferringBranch.CompanyBranchName,
                    TDS = Math.Round(decimal.Parse(x.TdsPercent.ToString()) / 100, 2),
                    SebonCommission = Math.Round(decimal.Parse(x.SebonCommissionPercent.ToString()) / 100, 2),
                }

                ).Select(x => new
                {

                    NameofClient = x.NameofClient,
                    InvestmentAmount = x.InvestmentAmount,
                    NameofBank = x.NameofBank,
                    FDOpeningDate = x.FDOpeningDate,
                    InterestRatePercent = x.InterestRatePercent,
                    MaturityDate = x.MaturityDate,
                    AccountwithNabil = x.AccountwithNabil,
                    FdAccountNumber = x.FdAccountNumber,
                    InterestStartDate = x.InterestStartDate,
                    InterestEndDate = x.InterestEndDate,
                    BankInterestGross = Math.Round(x.InvestmentAmount * (decimal.Parse(x.InterestRate.ToString()) / 365) * x.InterestEndDate.Subtract(x.InterestStartDate).Days, 2),
                    BankTDS = x.BankTDS,
                    GuranteedReturn = x.ClientInterestRatePercent,
                    ReferringBranch = x.ReferringBranch,
                    GrossInterestPayable = Math.Round(x.InvestmentAmount * (decimal.Parse(x.ClientInterestRate.ToString()) / 365) * x.InterestEndDate.Date.Subtract(x.InterestStartDate.Date).Days, 2),
                    TDS = x.TDS,
                    SebonCommission = x.SebonCommission,
                    ActualInterestPosted = 0,
                    ActualTDSDeducted = 0,
                });
                var result = data.AsEnumerable()
                    .Where(x => x.InterestEndDate.Date > x.InterestStartDate
                            && DateTime.Now.Date >= x.InterestEndDate.Date)
                    .Select((r, i) =>
                new FDInterestCalculationDetailsDto
                {
                    NameofClient = r.NameofClient,
                    InvestmentAmount = r.InvestmentAmount,
                    NameofBank = r.NameofBank,
                    FDOpeningDate = r.FDOpeningDate,
                    InterestRate = r.InterestRatePercent,
                    MaturityDate = r.MaturityDate,
                    AccountwithNabil = r.AccountwithNabil,
                    FdAccountNumber = r.FdAccountNumber,
                    InterestStartDate = r.InterestStartDate,
                    InterestEndDate = r.InterestEndDate,
                    DaysInUptoFDMaturity = r.InterestEndDate.Subtract(r.InterestStartDate).Days,
                    Tenure = TimePeriodGenerator.GetTimePeriod(r.MaturityDate, r.FDOpeningDate),
                    BankInterestGross = r.BankInterestGross,
                    BankTDS = Math.Round(r.BankInterestGross * r.BankTDS, 2),
                    BankInterestNet = Math.Round(r.BankInterestGross - (r.BankInterestGross * r.BankTDS), 2),//bankInterestNet-BankTDs
                    GuranteedReturn = r.GuranteedReturn,
                    ReferringBranch = r.ReferringBranch,
                    GrossInterestPayable = r.GrossInterestPayable,
                    TDS = Math.Round(r.GrossInterestPayable * r.TDS, 2),
                    NetInterestPayable = Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2),//grossInterestPayable-Tds

                    TotalIncome = Math.Round((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) //BankInterestNet
                                    -
                                (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)), 2), //NetInterestPayable
                    SebonCommission = Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS))
                                                -
                                    (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission, 2),
                    NetCommission = Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)))
                                                -
                                   (((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission), 2),
                    ShareofNI = r.ReferringBranch != null ? Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS))
                                -
                                (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) / 2, 2)
                                :
                                Math.Round(((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS)))
                                        -
                                (((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) * r.SebonCommission), 2),
                    ShareofBranch = r.ReferringBranch != null ?
                                 Math.Round((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))
                                   -
                                 ((r.BankInterestGross - (r.BankInterestGross * r.BankTDS)) - (r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS))) / 2, 2)
                                : 0,
                    Nature = "FDMature",
                    ActualInterestPosted = null,
                    ActualTDSDeducted = null,
                    AmtPaidToClient = Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2),
                    Balance = "(" + Math.Abs(r.ActualInterestPosted - r.ActualTDSDeducted - Math.Round(r.GrossInterestPayable - (r.GrossInterestPayable * r.TDS), 2)) + ")"
                });
                FinalData.AddRange(result);
            };
            return FinalData;
        }

        public async Task<IEnumerable<FRAccountListDto>> GetAllFixedDepositAccount()
        {
            var Includes = new[]
          {
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Customer)}",
                $"{nameof(FixedDepositAccount.Client)}.{nameof(Client.Institution)}",
            };
            var data = (await _unitOfWork.FixedDepositAccountRepository.SelectWhereInclude(Includes, x => x.IsActive == true))
                .Select(x => new FRAccountListDto
                {
                    FixedDepositAccountId = x.Id,
                    AccountNumber = x.AccountNumber,
                    ClientName = x.Client.Customer != null ? x.Client.Customer.FullName() : x.Client.Institution.Name,
                });
            return data;

        }

        public async Task<ModelStateDictionary> CheckBfiLimit(int bfiId, decimal InvestmentAmount, int? id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();

            decimal BfiLimitAmount = 0;
            var FdLimitData = (await _unitOfWork.FDLimitRepository.SelectWhere(x => x.BfiId == bfiId && x.IsActive)).FirstOrDefault();
            if (FdLimitData is null)
                return modelState;

            BfiLimitAmount = FdLimitData.Amount;
            //for update only
            decimal PreviousInvestmentAmount = 0;
            if (id is not null)
                PreviousInvestmentAmount = (await _unitOfWork.FixedDepositAccountRepository.GetById(id)).InvestmentAmount;

            decimal FdBfiSumAmount = (await _unitOfWork.FixedDepositAccountRepository.SelectWhere(x => x.IsActive == true && x.BfiId == bfiId && x.AccountMaturityDate.Date > DateTime.Now.Date)).Sum(x => x.InvestmentAmount);
            decimal LimitInvestmentAmount = FdBfiSumAmount + InvestmentAmount - PreviousInvestmentAmount;
            if (LimitInvestmentAmount > BfiLimitAmount)
            {
                modelState.AddModelError(nameof(FixedDepositAccount.InvestmentAmount), "Limit Exceeds");
            }
            return modelState;
        }
    }
}
