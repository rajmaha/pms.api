using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Http;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PMS.Entity.Infrastructure;

namespace PMS.Services.Services
{
    public interface ITransactionTypeService
    {
        Task<TransactionTypeDto> GetTransationType(int id);
        Task<IEnumerable<TransactionTypeDto>> GetTransationTypes();
        Task<TransactionTypeDto> SaveTransationType(TransactionTypeDto transactionTypeDto);
        Task<TransactionTypeDto> UpdateTransationType(int id, TransactionTypeDto transactionTypeDto);
        Task<ModelStateDictionary> ValidateTransaction(TransactionTypeDto transactionTypeDto);
        Task<IEnumerable<TransactionTypeDto>> GetUnApprovedTransactionType();
        Task<IEnumerable<TransactionTypeDto>> UpdateUnApprovedTransactionType(List<TransactionTypeUpDto> ids);
        Task<bool> DeleteTransactionType(int id, string deleteRemarks);
        Task<ModelStateDictionary> ValidateDeleteTransactionType(int id);
    }

    public class TransactionTypeService : ITransactionTypeService
    {
        private ITransactionTypeMapping _transactionTypeMapping;
        private readonly IUpdateHistoryService<TransactionType> _updateHistoryService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private IUnitOfWork _unitOfWork;
        private IApplicationUserService _applicationUserService;
        public TransactionTypeService(IUnitOfWork unitOfWork, ITransactionTypeMapping transactionTypeMapping, IApplicationUserService applicationUserService, IUpdateHistoryService<TransactionType> updateHistoryService,
            IDeleteHistoryService deleteHistoryService)
        {
            _transactionTypeMapping = transactionTypeMapping;
            _updateHistoryService = updateHistoryService;
            _deleteHistoryService = deleteHistoryService;
            _unitOfWork = unitOfWork;
            _applicationUserService = applicationUserService;
        }

        public async Task<bool> DeleteTransactionType(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var transactionType = await _unitOfWork.TransactionTypeRepository.GetById(id);
                if (transactionType is null)
                    return false;
                transactionType.IsActive = false;
                _unitOfWork.TransactionTypeRepository.Update(transactionType);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.TransactionTypeSetup, id, deleteRemarks);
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

        public async Task<TransactionTypeDto> GetTransationType(int id)
        {
            //  var transactionType = await _unitOfWork.TransactionTypeRepository.GetById(id);
            var transactionType = (await _unitOfWork.TransactionTypeRepository.SelectWhere(x => x.Id == id && x.IsActive == true)).SingleOrDefault();

            return _transactionTypeMapping.GetTransactionTypeDto(transactionType);
        }

        public async Task<IEnumerable<TransactionTypeDto>> GetTransationTypes()
        {
            // var transactionTypeList = await _unitOfWork.TransactionTypeRepository.GetAll();
            var transactionTypeList = await _unitOfWork.TransactionTypeRepository.SelectWhere(x => x.IsActive == true);

            return transactionTypeList.Select(tt => _transactionTypeMapping.GetTransactionTypeDto(tt));
        }

        public async Task<IEnumerable<TransactionTypeDto>> GetUnApprovedTransactionType()
        {
            try
            {
                var unApprovedTransactionTypeList = await _unitOfWork.TransactionTypeRepository.SelectWhere(x => x.IsApproved == false && x.IsActive == true);
                return unApprovedTransactionTypeList.Select(x => x.ToDTO());
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<TransactionTypeDto> SaveTransationType(TransactionTypeDto transactionTypeDto)
        {
            var transactionType = _transactionTypeMapping.GetTransactionType(transactionTypeDto);

            transactionType.CreatedDate = DateTime.Now;

            await _unitOfWork.TransactionTypeRepository.Insert(transactionType);
            await _unitOfWork.SaveAsync();

            return _transactionTypeMapping.GetTransactionTypeDto(transactionType);
        }

        public async Task<TransactionTypeDto> UpdateTransationType(int id, TransactionTypeDto transactionTypeDto)
        {
            var transactionType = await _unitOfWork.TransactionTypeRepository.GetById(id);
            try
            {
                if (transactionType == null)
                    return null;

                await _unitOfWork.BeginTransactionAsync();

                //insert data to updateHistory

                var OldData = transactionType;

                transactionType.TransactionName = transactionTypeDto.Name;
                transactionType.TransactionMethod = transactionTypeDto.TransactionMethod;
                transactionType.TransactionNature = transactionTypeDto.TransactionNature;
                transactionType.ChangedDate = DateTime.Now;
                //updateTranactionTypeData
                var NewData = transactionType;
                _unitOfWork.TransactionTypeRepository.Update(transactionType);
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.TransactionTypeSetup, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
            }
            return _transactionTypeMapping.GetTransactionTypeDto(transactionType);
        }

        public async Task<IEnumerable<TransactionTypeDto>> UpdateUnApprovedTransactionType(List<TransactionTypeUpDto> ids)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                List<TransactionTypeDto> result = new List<TransactionTypeDto>();
                var user = await _applicationUserService.GetApplicationUser();
                foreach (var id in ids)
                {
                    var transactionType = await _unitOfWork.TransactionTypeRepository.GetById(id.Id);
                    transactionType.IsApproved = true;
                    transactionType.ApprovedDate = DateTime.Now.ToNepalTime();
                    transactionType.ApprovedBy = user?.Id;
                    transactionType.ChangedDate = DateTime.Now.ToNepalTime();
                    transactionType.ChangedBy = user?.Id;
                    _unitOfWork.TransactionTypeRepository.Update(transactionType);
                    await _unitOfWork.SaveAsync();
                    result.Add(transactionType.ToDTO());
                }
                await _unitOfWork.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }



        public async Task<ModelStateDictionary> ValidateTransaction(TransactionTypeDto transactionTypeDto)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();

            var transaction = (await _unitOfWork.TransactionTypeRepository.SelectWhere(t => t.TransactionName == transactionTypeDto.Name && t.IsActive)).FirstOrDefault();

            if (transaction != null)
            {
                if (transaction.Id == transactionTypeDto.Id)
                {
                    return modelState;
                }
                else
                {
                    modelState.AddModelError(nameof(TransactionType), "Transaction Name already exits.");
                }
            }

            return modelState;
        }

        public async Task<ModelStateDictionary> ValidateDeleteTransactionType(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[]
            {
                nameof(TransactionType.ChargeTransactionTypes),
                nameof(TransactionType.PortfolioTransactions)
            };
            var transaction = (await _unitOfWork.TransactionTypeRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();
            if (transaction.ChargeTransactionTypes.Count > 0)
            {
                modelState.AddModelError(nameof(TransactionType), "Cannot Delete TransactionType! Exists in ChargeRate");
            }

            if (transaction.PortfolioTransactions.Count > 0)
                modelState.AddModelError(nameof(TransactionType), "Cannot delete Transaction Type. Portfolio Transactions exists for this transactoin.");

            return modelState;
        }
    }
}
