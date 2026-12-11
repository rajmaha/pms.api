using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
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
    public interface IBankService
    {
        public Task<BankDto> SaveBankData(BankDto dto);
        public Task<BankDto> EditBankData(int id, BankDto dto);
        public Task<bool> DeleteBankData(int id, string deleteRemarks);
        public Task<PagedObject<BankDto>> GetBankData(int? bankId, string bankName, string bankClass, int pageSize, int pageNumber);
        Task<ModelStateDictionary> CheckDuplicateBank(int? id, string BankName);
        Task<ModelStateDictionary> CheckDuplicateBranchName(BankDto dto);
    }
    public class BankService : IBankService
    {
        public BankService(IUnitOfWork unitOfWork, IUpdateHistoryService<Bank> updateHistoryService, IDeleteHistoryService deleteHistoryService)
        {
            _unitOfWork = unitOfWork;
            _updateHistoryService = updateHistoryService;
            _deleteHistoryService = deleteHistoryService;
        }

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUpdateHistoryService<Bank> _updateHistoryService;
        private readonly IDeleteHistoryService _deleteHistoryService;

        public async Task<bool> DeleteBankData(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var bank = (await _unitOfWork.BankRepository.SelectWhereIncludeWithTracking(new[] { nameof(Bank.Branches) }, x => x.Id == id)).SingleOrDefault();
                if (bank is null)
                    return false;
                bank.IsActive = false;
                bank.Branches.ToList().ForEach(x => x.IsActive = false);
                _unitOfWork.BankRepository.Update(bank);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.Bank, id, deleteRemarks);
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

        public async Task<BankDto> EditBankData(int id, BankDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var bank = await _unitOfWork.BankRepository.GetById(id);
                var OldData = bank;
                if (bank == null)
                    return null;
                bank.BankName = dto.BankName;
                bank.BankCode = dto.BankCode;
                bank.BankClass = dto.BankClass;
                _unitOfWork.BankRepository.Update(bank);
                if (dto.Branches != null)
                {
                    foreach (var branch in dto.Branches)
                    {
                        var data = await _unitOfWork.BankBranchRepository.GetById(branch.Id);
                        if (data is null)
                        {
                            var bankBranch = branch.ToEntity();
                            bankBranch.IsActive = true;
                            bankBranch.CreatedDate = DateTime.Now;
                            await _unitOfWork.BankBranchRepository.Insert(bankBranch);
                        }
                        else
                        {
                            data.BranchName = branch.BranchName;
                            data.BranchCode = branch.BranchCode;
                            _unitOfWork.BankBranchRepository.Update(data);
                        }
                    }
                }
                //inserting data to update history
                var NewData = bank;
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.Bank, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return bank.ToDto();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<PagedObject<BankDto>> GetBankData(int? bankId, string bankName, string bankClass, int pageSize, int pageNumber)
        {
            var includes = new[]
            {
               nameof(Bank.Branches)
            };
            var bank = await _unitOfWork.BankRepository.SelectWhereIncludeQuery(includes,
                                                                            x => (!bankId.HasValue || x.Id == bankId)
                                                                            && (string.IsNullOrWhiteSpace(bankName) || EF.Functions.Like(x.BankName, $"%{bankName}%"))
                                                                            && (string.IsNullOrWhiteSpace(bankClass) || x.BankClass == bankClass)
                                                                            && x.IsActive == true
                                                                            ).PageAsync(pageSize, pageNumber);

            return new PagedObject<BankDto>(bank.Contents.ConvertAll(x => x.ToDto()),
                                                  bank.TotalPages,
                                                  bank.CurrentPage);
        }
        public async Task<BankDto> SaveBankData(BankDto dto)
        {
            var bank = dto.ToEntity();
            bank.CreatedDate = DateTime.Now;
            bank.IsActive = true;
            bank.Branches.ToList().ForEach(x => x.IsActive = true);
            await _unitOfWork.BankRepository.Insert(bank);
            await _unitOfWork.SaveAsync();
            return bank.ToDto();
        }
        public async Task<ModelStateDictionary> CheckDuplicateBank(int? id, string BankName)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var bank = (await _unitOfWork.BankRepository.SelectWhere(b => b.Id != id && (b.BankName.ToLower().Trim() == BankName.ToLower().Trim()) && b.IsActive)).ToList();
            if (bank.Any())
                modelState.AddModelError(nameof(Bank), "Bank Name already exists. ");
            return modelState;
        }
        public async Task<ModelStateDictionary> CheckDuplicateBranchName(BankDto dto)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var BankId = (await _unitOfWork.BankRepository.SelectWhere(x => x.BankName.ToLower().Trim() == dto.BankName.ToLower().Trim() && x.IsActive)).Select(x => x.Id).SingleOrDefault();

            foreach (var item in dto.Branches)
            {
                var bankBranch = (await _unitOfWork.BankBranchRepository.SelectWhere(b => b.Id != item.Id && (b.BankId == BankId && b.BranchName.ToLower().Trim() == item.BranchName.ToLower().Trim()) && b.IsActive)).ToList();
                if (bankBranch.Any())
                    modelState.AddModelError(nameof(Bank), "Branch Name already exists. ");
            }
            return modelState;
        }
    }
}
