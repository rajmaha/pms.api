using PMS.Entity.DTO;
using PMS.Entity.Entity.FixedReturn;
using PMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PMS.Services.Mapping;
using PMS.Entity.Model;
using PMS.Entity.Entity;
using PMS.Services.Infrastructure;
using Microsoft.Extensions.Configuration;
using PMS.Entity.Infrastructure;

namespace PMS.Services.Services
{

    public interface IBankAssesmentParameterService
    {
        public Task<BankAssessmentParameterDto> SaveBankAssessment(BankAssessmentParameterDto bankAssessment);
        public Task<PagedObject<BankAssessmentParameterDto>> GetAllBankAssessmentParameter(int? BfiId, int? FiscalYearId, bool? IsEligible, int PageSize, int PageNumber);
        public Task<BankAssessmentParameterDto> UpdateBankAssessmentParameter(int id, BankAssessmentParameterDto bankAssessmentParameterDto);
        public Task<bool> DeleteBankAssessmentParameter(int id, string deleteRemarks);
        public Task<BFIIndicatorsDto> GetBFIIndicator(int BfiId, int FiscalYearId, FiscalPaymentPeriod? PaymentPeriod, BankAssessmentParameterType? ReportType);
      }

    public class BankAssessmentParameterService : IBankAssesmentParameterService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IConfiguration _configuration;
        private readonly IUpdateHistoryService<BankAssessmentParameter> _updateHistoryService;
        private readonly IDeleteHistoryService _deleteHistoryService;

        public BankAssessmentParameterService(IUnitOfWork unitOfWork, IConfiguration configuration,
            IUpdateHistoryService<BankAssessmentParameter> updateHistoryService,
            IDeleteHistoryService deleteHistoryService)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _updateHistoryService = updateHistoryService;
            _deleteHistoryService = deleteHistoryService;
        }

        public async Task<bool> DeleteBankAssessmentParameter(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var bankAssessmentParameter = await _unitOfWork.BankAssessmentParameterRepository.GetById(id);
                if (bankAssessmentParameter is null)
                    return false;
                bankAssessmentParameter.IsActive = false;
                _unitOfWork.BankAssessmentParameterRepository.Update(bankAssessmentParameter);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.BankAssessmentParameter, id, deleteRemarks);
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

        //todo add condition later
        public async Task<PagedObject<BankAssessmentParameterDto>> GetAllBankAssessmentParameter(int? BfiId, int? FiscalYearId, bool? IsEligible, int PageSize, int PageNumber)
        {
            var includes = new[]
            {
                $"{nameof(BankAssessmentParameter.Bfi)}.{nameof(BFI.Bank)}",
                nameof(BankAssessmentParameter.FiscalYear)
            };

            var data = _unitOfWork.BankAssessmentParameterRepository.SelectWhereIncludeQuery(includes, x => x.IsActive == true);

            var result = await (from a in data
                                select new BankAssessmentParameter
                                {
                                    Id = a.Id,
                                    PaidUpCapital=a.PaidUpCapital,
                                    NPAT=a.NPAT,
                                    CAR = a.CAR,
                                    CDRatio = a.CDRatio,
                                    NPA = a.NPA,
                                    NetWorthPerShare = a.NetWorthPerShare,
                                    ROE = a.ROE,
                                    LiquidityRatio = a.LiquidityRatio,
                                    BankAssessmentParameterType = a.BankAssessmentParameterType,
                                    FiscalPaymentPeriod = a.FiscalPaymentPeriod,
                                    BfiId = a.BfiId,
                                    Bfi = a.Bfi,
                                    FiscalYearId = a.FiscalYearId,
                                    FiscalYear = a.FiscalYear,
                                    IsActive = a.IsActive,
                                    Eligibility = a.CAR > int.Parse(_configuration["Assessment:CAR"])
                                                    && a.CDRatio <= int.Parse(_configuration["Assessment:CDRatio"])
                                                    && a.NPA <= int.Parse(_configuration["Assessment:NPA"])
                                                    && a.NetWorthPerShare > decimal.Parse(_configuration["Assessment:ShareParValue"])
                                                    && a.LiquidityRatio >= ((a.Bfi.Bank.BankClass.ToUpper() == "A" || a.Bfi.Bank.BankClass.ToUpper() ==null) ? int.Parse(_configuration["Assessment:LiquidityRatio:Bank:A"]) : int.Parse(_configuration["Assessment:LiquidityRatio:Bank:Other"]))
                                                  //&& (data.Where(x => x.BfiId == a.BfiId).OrderBy(x => x.FiscalYear.Name).Take(3).Select(x => x.ROE > 0).Count() == 3)
                                                  //&& a.ROE >= (data.Where(x => x.BfiId == a.BfiId).Count() > 3
                                                  //? 5 : 0
                                                    && a.ROE>=5

                                }
                              ).Where(x =>
                                    (!BfiId.HasValue || x.BfiId == BfiId)
                                    && (!FiscalYearId.HasValue || x.FiscalYearId == FiscalYearId)
                                    && (!IsEligible.HasValue || x.Eligibility == IsEligible)
                                    && x.IsActive == true
                              ).PageAsync(PageSize, PageNumber);

            return new PagedObject<BankAssessmentParameterDto>(result.Contents.ConvertAll(x => x.ToDto()), result.TotalPages, result.CurrentPage);
        }

        public async Task<BFIIndicatorsDto> GetBFIIndicator(int BfiId, int FiscalYearId, FiscalPaymentPeriod? PaymentPeriod, BankAssessmentParameterType? ReportType)
        {
            var includes = new[]
           {
                $"{nameof(BankAssessmentParameter.Bfi)}.{nameof(BFI.Bank)}"
            };
            var data = (await _unitOfWork.BankAssessmentParameterRepository.SelectWhereInclude(includes,
                                                x => x.BfiId == BfiId
                                                && (x.FiscalYearId == FiscalYearId)
                                                && (PaymentPeriod == null || x.FiscalPaymentPeriod == PaymentPeriod)
                                                && (ReportType == null || x.BankAssessmentParameterType == ReportType)
                                                && x.IsActive == true
                                                )).Select(x => new BFIIndicatorsDto
                                                {
                                                    NameofBFi=x.Bfi.Bank.BankName,
                                                    PaidUpCapitalInThousands=x.PaidUpCapital/1000,
                                                    CAR=x.CAR,
                                                    NPA=x.NPA,
                                                    CDRatio=x.CDRatio,
                                                    NPATInThousands=x.NPAT/1000,
                                                    ROE=x.ROE,
                                                    NetWorthPerShare=x.NetWorthPerShare
                                                }
                                                ).SingleOrDefault();

            return data;
           
        }

        public async Task<BankAssessmentParameterDto> SaveBankAssessment(BankAssessmentParameterDto bankAssessmentdto)
        {
            var bankAssessmentParameter = bankAssessmentdto.ToEntity();
            await _unitOfWork.BankAssessmentParameterRepository.Insert(bankAssessmentParameter);
            await _unitOfWork.SaveAsync();
            return bankAssessmentParameter.ToDto();
        }

        public async Task<BankAssessmentParameterDto> UpdateBankAssessmentParameter(int id, BankAssessmentParameterDto bankAssessmentParameterDto)
        {
            if (id == 0)
            {
                return null;
            }
            else
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    var bankAssessmentParameter = await _unitOfWork.BankAssessmentParameterRepository.GetById(id);
                    if (bankAssessmentParameter == null)
                        return null;
                    var OldData = bankAssessmentParameter;

                    bankAssessmentParameter.CAR = bankAssessmentParameterDto.CAR;
                    bankAssessmentParameter.CDRatio = bankAssessmentParameterDto.CDRatio;
                    bankAssessmentParameter.NPA = bankAssessmentParameterDto.NPA;
                    bankAssessmentParameter.NetWorthPerShare = bankAssessmentParameterDto.NetWorthPerShare;
                    bankAssessmentParameter.ROE = bankAssessmentParameterDto.ROE;
                    bankAssessmentParameter.LiquidityRatio = bankAssessmentParameterDto.LiquidityRatio;
                    bankAssessmentParameter.BfiId = bankAssessmentParameterDto.BfiId;
                    bankAssessmentParameter.BankAssessmentParameterType = bankAssessmentParameterDto.BankAssessmentParameterType;
                    bankAssessmentParameter.FiscalPaymentPeriod = bankAssessmentParameterDto.FiscalPaymentPeriod;
                    bankAssessmentParameter.FiscalYearId = bankAssessmentParameterDto.FiscalYearId;
                    bankAssessmentParameter.PaidUpCapital = bankAssessmentParameterDto.PaidUpCapital;
                    bankAssessmentParameter.NPAT = bankAssessmentParameterDto.NPAT;
                    var NewData = bankAssessmentParameter;
                    _unitOfWork.BankAssessmentParameterRepository.Update(bankAssessmentParameter);
                    await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.BankAssessmentParameter, id, OldData, NewData, null);
                    await _unitOfWork.SaveAsync();
                    await _unitOfWork.CommitAsync();
                    return bankAssessmentParameter.ToDto();
                }
                catch (Exception)
                {
                    await _unitOfWork.RollbackAsync();
                    throw;
                }
            }
        }


    }
}
