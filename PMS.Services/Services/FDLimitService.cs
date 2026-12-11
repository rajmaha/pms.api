using Microsoft.AspNetCore.Mvc.ModelBinding;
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

    public interface IFDLimitService
    {
        Task<PagedObject<FDLimitDto>> GetAllFDLimit(int? bfiId, decimal? Amount, int pageSize, int pageNo);
        Task<FDLimitDto> GetFDLimitById(int id);
        Task<FDLimitDto> SaveFDLimit(FDLimitDto fDLimitDto);
        Task<FDLimitDto> UpdateFDLimit(int id, FDLimitDto fDLimitDto);
        Task<bool> DeleteFDLimit(int id, string deleteRemarks);
        Task<ModelStateDictionary> CheckDuplicateBfi(int? id, int bfiId);

    }
    public class FDLimitService : IFDLimitService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IUpdateHistoryService<FDLimit> _updateHistoryService;

        public FDLimitService(IUnitOfWork unitOfWork,IDeleteHistoryService deleteHistoryService,IUpdateHistoryService<FDLimit> updateHistoryService)
        {
            _unitOfWork = unitOfWork;
            _deleteHistoryService = deleteHistoryService;
            _updateHistoryService = updateHistoryService;
        }

        public async Task<bool> DeleteFDLimit(int id, string deleteRemarks)
        { 
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var FDLimit = await _unitOfWork.FDLimitRepository.GetById(id);
                if (FDLimit is null)
                    return false;
                FDLimit.IsActive = false;
                _unitOfWork.FDLimitRepository.Update(FDLimit);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.BFIFDLimit, id, deleteRemarks);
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

        public async Task<PagedObject<FDLimitDto>> GetAllFDLimit(int? bfiId,decimal? Amount,int pageSize, int pageNo)
        {
            var includes = new string[]
            {
                nameof(FDLimit.Bfi)

            };
            var fdLimitList = await _unitOfWork.FDLimitRepository.SelectWhereIncludeQuery(includes,x=>
            (!bfiId.HasValue || x.BfiId==bfiId)
            &&(!Amount.HasValue || x.Amount==Amount)
            && (x.IsActive==true)
            ).PageAsync(pageSize, pageNo);
            return new PagedObject<FDLimitDto>(fdLimitList.Contents.ConvertAll(fda => fda.ToDto()), fdLimitList.TotalPages, fdLimitList.CurrentPage);
        }

        public async Task<FDLimitDto> GetFDLimitById(int id)
        {
            var includes = new string[]
            {
                nameof(FDLimit.Bfi)

            };
            var fdLimit = (await _unitOfWork.FDLimitRepository.SelectWhereInclude(includes, fdl => fdl.Id == id)).FirstOrDefault();
            return fdLimit.ToDto();

        }

        public async Task<FDLimitDto> SaveFDLimit(FDLimitDto fDLimitDto)
        {
            var fdLimit = fDLimitDto.ToEntity();
            fdLimit.IsActive =true;
            await _unitOfWork.FDLimitRepository.Insert(fdLimit);
            await _unitOfWork.SaveAsync();
            return fdLimit.ToDto();
        }

        public async Task<FDLimitDto> UpdateFDLimit(int id, FDLimitDto fDLimitDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var fdLimit = await _unitOfWork.FDLimitRepository.GetById(id);

                if (fdLimit == null)
                    return null;

                var OldData = fdLimit;
                fdLimit.Amount = fDLimitDto.Amount;
                fdLimit.CreatedDate = fDLimitDto.CreatedDate;
                fdLimit.BfiId = fDLimitDto.BfiId;
                fdLimit.IsActive = true;
                var NewData = fdLimit;
                _unitOfWork.FDLimitRepository.Update(fdLimit);
                await  _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.BFIFDLimit, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return fdLimit.ToDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<ModelStateDictionary> CheckDuplicateBfi(int? id, int bfiId)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var data = (await _unitOfWork.FDLimitRepository.SelectWhere(x =>x.Id != id && (x.BfiId ==bfiId) && x.IsActive)).ToList();
            if (data.Any())
                modelState.AddModelError(nameof(Bank), "Bfi Bank Limit already exists. ");
            return modelState;
        }

    }
}
