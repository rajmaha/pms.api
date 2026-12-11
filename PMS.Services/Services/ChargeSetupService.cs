using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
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
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.Intrinsics.Arm;

namespace PMS.Services.Services
{
    public interface IChargeSetupService
    {
        Task<ChargeDto> GetCharge(int id);
        Task<IEnumerable<ChargeDto>> GetCharges();
        Task<ChargeDto> SaveCharge(ChargeDto chargeDto);
        Task<ChargeGroupDto> SaveChargeRateDto(ChargeGroupDto chargeGroupDto);

        public Task<bool> DeleteCharge(int id, string deleteRemarks);
        public Task<bool> DeleteChargeRate(int id, string deleteRemarks);
        public PagedObject<ChargeGroupDto> Filter(ChargeFilterModel chargeFilterModel);
        
        public Task<ModelStateDictionary> ValidateChargeDelete(int id);
        public Task<ChargeGroupDto> UpdateChargeRate(int id, ChargeGroupDto chargeRateDto);
        public Task<ChargeDto> UpdateCharge(int id, ChargeDto chargeDto);
    }

    public class ChargeSetupService : IChargeSetupService
    {
        private IUnitOfWork _unitOfWork;

        private IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IConfiguration _configuration;
        private readonly IUpdateHistoryService<Charge> _updateHistoryServiceCharge;
        private readonly IUpdateHistoryService<ChargeRate> _updateHistoryServiceChargeRate;


        public ChargeSetupService(IUnitOfWork unitOfWork,
                                  IApplicationUserService applicationUserService, IDeleteHistoryService deleteHistoryService,
                                  IConfiguration configuration, IUpdateHistoryService<Charge> updateHistoryServiceCharge,
                                  IUpdateHistoryService<ChargeRate> updateHistoryServiceChargeRate)
        {
            _unitOfWork = unitOfWork;
            _applicationUserService = applicationUserService;
            _deleteHistoryService = deleteHistoryService;
            _configuration = configuration;
            _updateHistoryServiceCharge = updateHistoryServiceCharge;
            _updateHistoryServiceChargeRate = updateHistoryServiceChargeRate;
        }

        public async Task<ChargeDto> GetCharge(int id)
        {
            var test = await _unitOfWork.ChargeRepository.SelectWhere(c => c.ChargeId == id);
            var charge = await _unitOfWork.ChargeRepository.SelectWhereInclude(new string[] { "ChargeRates" }, c => c.ChargeId == id && c.IsActive == true);

            if (charge == null || charge.Count() == 0)
                return null;

            return charge.FirstOrDefault().GetChargeDto();
        }

        public async Task<IEnumerable<ChargeDto>> GetCharges()
        {
            var charges = await _unitOfWork.ChargeRepository.SelectWhere(x => x.IsActive == true);

            return charges.Select(c => c.GetChargeDto());
        }


        public async Task<ChargeDto> SaveCharge(ChargeDto chargeDto)
        {
            try
            {
                var charge = chargeDto.GetCharge();
                await _unitOfWork.ChargeRepository.Insert(charge);
                await _unitOfWork.SaveAsync();
                return charge.GetChargeDto();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ChargeGroupDto> SaveChargeRateDto(ChargeGroupDto chargeGroupDto)
        {

            var chargeRate = chargeGroupDto.ToEntity();
            foreach (var chargeRatedata in chargeGroupDto.ChargeRateDtos)
            {
                await ValidateChargeInsert(chargeRatedata);
            }
            await _unitOfWork.ChargeGroupRepository.Insert(chargeRate);
            await _unitOfWork.SaveAsync();
            return chargeRate.ToDto();
        }

        public async Task<ChargeDto> UpdateCharge(int id, ChargeDto chargeDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var charge = await _unitOfWork.ChargeRepository.GetById(id);
                var OldData = charge;
                if (charge.IsSystem && chargeDto.ChargeName != charge.ChargeName)
                {
                    throw new Exception("Value only available for edit.");
                }
                charge.ChargeName = chargeDto.ChargeName;
                charge.ChargeType = chargeDto.ChargeType;
                charge.CalculationMethod = chargeDto.CalculationMethod;
                charge.Voucher = chargeDto.Voucher;
                var NewData = charge;
                await _updateHistoryServiceCharge.InsertUpdateHistory(EditDeleteHistoryModules.ChargeSetup, id, OldData, NewData, null);
                _unitOfWork.ChargeRepository.Update(charge);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return charge.GetChargeDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<ChargeGroupDto> UpdateChargeRate(int id, ChargeGroupDto chargeRateDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var chargeGroup = (await _unitOfWork.ChargeGroupRepository.SelectWhereInclude(new[]
                                 {
                                     nameof(ChargeGroup.ChargeTransactionTypes),
                                     nameof(ChargeGroup.ChargeClientTypes),
                                     nameof(ChargeGroup.ChargeRates),
                                     nameof(ChargeGroup.ChargePortfolioProducts)}, c => c.Id == chargeRateDto.Id && c.IsActive)).FirstOrDefault();

                var OldData = chargeGroup; //old data for updateHistory

                #region Client Type Update


                foreach (var ClientTypes in chargeRateDto.ChargeClientTypeDtos)
                {
                    var difference = OldData.ChargeClientTypes.Where(c => c.ClientType == ClientTypes.ClientType && c.IsActive).ToList();
                    if (difference.Count() == 0)
                    {
                        await _unitOfWork.ChargeClientTypeRepository.Insert(ClientTypes.ToEntity());
                        await _unitOfWork.SaveAsync();
                    }
                }

                foreach (var OldClientTypes in OldData.ChargeClientTypes.Where(c => c.IsActive ))
                {
                    var difference = chargeRateDto.ChargeClientTypeDtos.ToList().Where(c => c.ClientType == OldClientTypes.ClientType).ToList();

                    if (difference.Count == 0)
                    {
                        var chargeRate = OldClientTypes;
                        chargeRate.IsActive = false;
                        _unitOfWork.ChargeClientTypeRepository.Update(chargeRate);
                        await _unitOfWork.SaveAsync();
                    }
                }

                #endregion

                #region Charge PortfolioProduct

                foreach (var portfolioProduct in chargeRateDto.ChargePortfolioProductDtos)
                {
                    var difference = OldData.ChargePortfolioProducts.Where(c => c.PortfolioProductId == portfolioProduct.PortfolioProductId && c.IsActive == true).ToList();
                    if (difference.Count() == 0)
                    {
                        await _unitOfWork.ChargePortfolioProductRepository.Insert(portfolioProduct.ToEntity());
                        await _unitOfWork.SaveAsync();
                    }
                }

                foreach (var OldChargePortfoioProducts in OldData.ChargePortfolioProducts.Where(c => c.IsActive))
                {
                    var difference = chargeRateDto.ChargePortfolioProductDtos.ToList().Where(c => c.PortfolioProductId == OldChargePortfoioProducts.PortfolioProductId).ToList();

                    if (difference.Count == 0)
                    {
                        var chargeRate = OldChargePortfoioProducts;
                        chargeRate.IsActive = false;
                        _unitOfWork.ChargePortfolioProductRepository.Update(chargeRate);
                        await _unitOfWork.SaveAsync();
                    }
                }
                #endregion

                #region Charge Rate

                foreach (var chargeRates in chargeRateDto.ChargeRateDtos)
                {
                    var difference = OldData.ChargeRates.Where(c => c.FromAmount == chargeRates.FromAmount && c.ToAmount == chargeRates.ToAmount && c.ChargeId == chargeRates.ChargeId && c.IsActive == true && c.Rate == chargeRates.Rate).ToList();
                    if (difference.Count() == 0)
                    {
                        chargeRates.FromAmount = chargeRates.FromAmount;
                        chargeRates.ToAmount = chargeRates.ToAmount;
                        await ValidateChargeInsert(chargeRates);
                        await _unitOfWork.ChargeRateRepository.Insert(chargeRates.ToEntity());
                        await _unitOfWork.SaveAsync();
                    }
                }

                foreach (var OldChargeRate in OldData.ChargeRates.Where(c => c.IsActive == true))
                {
                    var difference = chargeRateDto.ChargeRateDtos.ToList().Where(c => c.FromAmount == OldChargeRate.FromAmount && c.ToAmount == OldChargeRate.ToAmount && c.ChargeId == OldChargeRate.ChargeId && c.Rate == OldChargeRate.Rate).ToList();

                    if (difference.Count == 0)
                    {
                        var chargeRate = OldChargeRate;
                        chargeRate.FromAmount = chargeRate.FromAmount;
                        chargeRate.ToAmount = chargeRate.ToAmount;
                        chargeRate.IsActive = false;
                        _unitOfWork.ChargeRateRepository.Update(chargeRate);
                        await _unitOfWork.SaveAsync();
                    }
                }
                #endregion

                #region Charge Transaction Type

                foreach (var chargeTxnType in chargeRateDto.ChargeTransactionTypeDtos)
                {
                    var difference = OldData.ChargeTransactionTypes.Where(c => c.TransactionTypeId == chargeTxnType.TransactionTypeId && c.IsActive == true).ToList();
                    if (difference.Count() == 0)
                    {
                        await _unitOfWork.ChargeTransactionTypeRepository.Insert(chargeTxnType.ToEntity());
                        await _unitOfWork.SaveAsync();
                    }
                }

                foreach (var OldTxnType in OldData.ChargeTransactionTypes.Where(c => c.IsActive == true))
                {
                    var difference = chargeRateDto.ChargeTransactionTypeDtos.ToList().Where(c => c.TransactionTypeId == OldTxnType.TransactionTypeId).ToList();

                    if (difference.Count == 0)
                    {
                        var chargeRate = OldTxnType;
                        chargeRate.IsActive = false;
                        _unitOfWork.ChargeTransactionTypeRepository.Update(chargeRate);
                        await _unitOfWork.SaveAsync();
                    }
                }
                #endregion
                var NewData = chargeRateDto.ToGroupEntity();
                NewData.IsActive = true;
                _unitOfWork.ChargeGroupRepository.Update(NewData);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return chargeRateDto;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public PagedObject<ChargeGroupDto> Filter(ChargeFilterModel chargeFilterModel)
        {
            var pagedEntity = _unitOfWork.PortfolioTransactionChargesRepository.Filter(chargeFilterModel).Page(chargeFilterModel.PageSize,chargeFilterModel.PageNumber);

            return new PagedObject<ChargeGroupDto>(pagedEntity.Contents.ConvertAll(x => x.ToDto()),
                                                    pagedEntity.TotalPages,
                                                    pagedEntity.CurrentPage);
        }




        public async Task<bool> DeleteCharge(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var charge = await _unitOfWork.ChargeRepository.GetById(id);
                if (charge is null)
                {
                    return false;
                }
                if (charge.IsSystem)
                {
                    var errorMessage = new ModelStateDictionary();
                    errorMessage.AddModelError(nameof(charge), "Can't Delete System Data");
                    return false;
                }
                charge.IsActive = false;
                _unitOfWork.ChargeRepository.Update(charge);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.ChargeSetup, id, deleteRemarks);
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

        public async Task<bool> DeleteChargeRate(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var chargeGroup = await _unitOfWork.ChargeGroupRepository.GetById(id);
                var chargeClientType = await _unitOfWork.ChargeClientTypeRepository.SelectWhere(cc=>cc.ChargeGroupId==id);
                var chargeTransactionType = await _unitOfWork.ChargeTransactionTypeRepository.SelectWhere(ct => ct.ChargeGroupId == id);
                var chargePortfolioProduct = await _unitOfWork.ChargePortfolioProductRepository.SelectWhere(cp => cp.ChargeGroupId == id);
                var chargeRate = await _unitOfWork.ChargeRateRepository.SelectWhere(cr=>cr.ChargeGroupId==id);
                if (chargeGroup is null || chargeTransactionType is null|| chargePortfolioProduct is null|| chargeRate is null|| chargeClientType is null)
                    return false;


                foreach (var item in chargeClientType)
                {
                    item.IsActive = false;
                    _unitOfWork.ChargeClientTypeRepository.Update(item);
                    await _unitOfWork.SaveAsync();
                }

                foreach (var item in chargeTransactionType)
                {
                    item.IsActive = false;
                    _unitOfWork.ChargeTransactionTypeRepository.Update(item);
                    await _unitOfWork.SaveAsync();
                }

                foreach (var item in chargePortfolioProduct)
                {
                    item.IsActive = false;
                    _unitOfWork.ChargePortfolioProductRepository.Update(item);
                    await _unitOfWork.SaveAsync();
                }
                foreach (var item in chargeRate)
                {
                    item.IsActive = false;
                    _unitOfWork.ChargeRateRepository.Update(item);
                    await _unitOfWork.SaveAsync();
                }
                chargeGroup.IsActive = false;
                _unitOfWork.ChargeGroupRepository.Update(chargeGroup);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.ChargeRateSetup, id, deleteRemarks);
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

        public async Task<ModelStateDictionary> ValidateChargeDelete(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[] {
                nameof(Charge.ChargeRates)
            };
            var chargeList = (await _unitOfWork.ChargeRepository.SelectWhereInclude(includes, x => x.ChargeId == id)).SingleOrDefault();
            if (chargeList.ChargeRates.Count > 0)
                modelState.AddModelError(nameof(Charge), "Cannot Delete Charge! Exists in ChargeRate");
            return modelState;
        }
        public async Task<ModelStateDictionary> ValidateChargeInsert(ChargeRateDto chargeRate)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var chargeListFrom = (await _unitOfWork.ChargeRateRepository.SelectWhere(c => c.FromAmount >= chargeRate.FromAmount && c.ToAmount <= chargeRate.ToAmount && c.ChargeId == chargeRate.ChargeId && c.IsActive == true)).ToList();
            var chargeListTo = (await _unitOfWork.ChargeRateRepository.SelectWhere(c => c.FromAmount >= chargeRate.ToAmount && c.ToAmount <= chargeRate.ToAmount && c.ChargeId == chargeRate.ChargeId && c.IsActive == true)).ToList();
            if (chargeListFrom.Count > 0 || chargeListTo.Count > 0)
                modelState.AddModelError(nameof(Charge), $"Amount between {chargeRate.FromAmount} and {chargeRate.ToAmount} is already inserted");
            return modelState;
        }
    }
}
