using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Entity.FixedReturn;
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
    public interface IBFIBankAccountService
    {
        public Task<BFIBankAccountDto> SaveBankAssessment(BFIBankAccountDto bankAccountDto);
        public Task<PagedObject<BFIBankAccountDto>> GetAllBFIBankAccount(int? BfiId, int? BfiBranchId, string AccountNumber, int PageSize, int PageNumber);
        public Task<BFIBankAccountDto> GetByIdBFiBankAccount(int id);

        public Task<BFIBankAccountDto> UpdateBFIBankAccount(int id, BFIBankAccountDto bFIBankAccountDto);
        public Task<bool> DeleteBFIBankAccount(int id, string deleteRemarks);

    }

    public class BFIBankAccountService : IBFIBankAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBFIService _bFIService;
        private readonly IUpdateHistoryService<BFIBankAccount> _updateHistoryService;
        private readonly IDeleteHistoryService _deleteHistoryService;

        public BFIBankAccountService(IUnitOfWork unitOfWork,IBFIService bFIService,
                                     IUpdateHistoryService<BFIBankAccount> updateHistoryService,
                                     IDeleteHistoryService deleteHistoryService)
        {
            _unitOfWork = unitOfWork;
            _bFIService = bFIService;
            _updateHistoryService = updateHistoryService;
            _deleteHistoryService = deleteHistoryService;
        }

        public async Task<bool> DeleteBFIBankAccount(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var bFIBankAccount = await _unitOfWork.BFIBankRepository.GetById(id);
                if (bFIBankAccount == null)
                    return false;

                bFIBankAccount.IsActive = false;
                //inserting into deletehistory
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.BFIBankAccount, id, deleteRemarks);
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

        public async Task<PagedObject<BFIBankAccountDto>> GetAllBFIBankAccount(int? BfiId, int? BfiBranchId, string AccountNumber, int PageSize, int PageNumber)
        {
            var ListBFIBankAccount =await _unitOfWork.BFIBankRepository.SelectWhereIncludeQuery(new string[] { nameof(BFIBankAccount.BfiBranch), nameof(BFIBankAccount.Bfi), $"{nameof(BFIBankAccount.Bfi)}.{nameof(BFI.Bank)}" },
                                    x => (!BfiId.HasValue || x.BfiId == BfiId)
                                    && (!BfiBranchId.HasValue || x.BfiBranchId == BfiBranchId)
                                    && (string.IsNullOrWhiteSpace(AccountNumber) || EF.Functions.Like(x.BankAccountNo, $"%{AccountNumber}%"))
                                    && x.IsActive == true
                                    ).PageAsync(PageSize,PageNumber) ;

            return new PagedObject<BFIBankAccountDto>(ListBFIBankAccount.Contents.ConvertAll(x=>x.ToDto()),ListBFIBankAccount.TotalPages,ListBFIBankAccount.CurrentPage);
        }

        public async Task<BFIBankAccountDto> GetByIdBFiBankAccount(int id)
        {
            var includes = new string[] { nameof(BFIBankAccount.BfiBranch), nameof(BFIBankAccount.Bfi) };
            var BFIBankAccountobj = (await _unitOfWork.BFIBankRepository.SelectWhereInclude(includes, b => b.Id == id)).FirstOrDefault();

            return BFIBankAccountobj.ToDto();
        }

        public async Task<BFIBankAccountDto> SaveBankAssessment(BFIBankAccountDto bankAccountDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var bfiBankAccount = bankAccountDto.ToEntity();

                //adding to bfi
                var bfiDto = new BFIDto
                {
                    BankId = bfiBankAccount.BfiId
                };
                var check = (await _unitOfWork.BFIRepository.SelectWhere(x => x.BankId == bfiDto.BankId)).SingleOrDefault();
                if (check is null)
                {
                    var bfi = await _bFIService.SaveBfiDto(bfiDto);
                    bfiBankAccount.BfiId = bfi.Id;
                }
                else
                {
                    bfiBankAccount.BfiId = check.Id;
                }

                await _unitOfWork.BFIBankRepository.Insert(bfiBankAccount);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return bfiBankAccount.ToDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
          
        }

        public async Task<BFIBankAccountDto> UpdateBFIBankAccount(int id, BFIBankAccountDto bFIBankAccountDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                if (id == 0)
                {
                    return null;
                }
                else
                {
                    var bFIBankAccount = await _unitOfWork.BFIBankRepository.GetById(id);
                    if (bFIBankAccount == null)
                        return null;


                    //adding to bfi if not exits
                    var bfiDto = new BFIDto
                    {
                        BankId = bFIBankAccountDto.BfiId
                    };
                    var check = (await _unitOfWork.BFIRepository.SelectWhere(x => x.BankId == bfiDto.BankId)).SingleOrDefault();
                    if (check is null)
                    {
                        var bfi = await _bFIService.SaveBfiDto(bfiDto);
                        bFIBankAccount.BfiId = bfi.Id;
                    }
                    else
                    {
                        bFIBankAccount.BfiId = check.Id;
                    }


                    var OldData = bFIBankAccount;
                   // bFIBankAccount.BfiId = bFIBankAccountDto.BfiId;
                    bFIBankAccount.BfiBranchId = bFIBankAccountDto.BfiBranchId;
                    bFIBankAccount.BankAccountNo = bFIBankAccountDto.BankAccountNo;

                    _unitOfWork.BFIBankRepository.Update(bFIBankAccount);
                    //update history module
                    var NewData = bFIBankAccount;
                    await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.BFIBankAccount, id, OldData, NewData, null);
                    await _unitOfWork.SaveAsync();
                    await _unitOfWork.CommitAsync();
                    return bFIBankAccount.ToDto();
                }
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
                
            }
        
    }
}
