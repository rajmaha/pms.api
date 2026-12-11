using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class FloorsheetMappingService : IFloorsheetMappingService
    {
        private readonly IFloorSheetImportService _floorSheetImportService;
        private readonly IBrokerClientCodeService _brokerClientCodeService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUpdateHistoryService<FloorsheetImportDetail> _updateHistoryService;
        private readonly IDateConverterService _dateConverterService;

        public FloorsheetMappingService(IFloorSheetImportService floorSheetImportService, IBrokerClientCodeService brokerClientCodeService,
                                        IDeleteHistoryService deleteHistoryService,
                                        IUnitOfWork unitOfWork,
                                        IUpdateHistoryService<FloorsheetImportDetail> updateHistoryService,
                                        IDateConverterService dateConverterService)
        {
            _floorSheetImportService = floorSheetImportService;
            _brokerClientCodeService = brokerClientCodeService;
            _deleteHistoryService = deleteHistoryService;
            _unitOfWork = unitOfWork;
            _updateHistoryService = updateHistoryService;
            _dateConverterService = dateConverterService;
        }

        public async Task<bool> DeleteFloorSheetMapping(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var floorSheetDetails = await _unitOfWork.FloorSheetImportDetailRepository.GetById(id);
                if (floorSheetDetails is null)
                    return false;
                floorSheetDetails.IsActive=false;
                _unitOfWork.FloorSheetImportDetailRepository.Update(floorSheetDetails);

                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.FloorSheet, id, deleteRemarks);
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

        /*
        public async Task<ModelStateDictionary> DeleteFloorSheetMappingValidate(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[]
           {
                nameof(FloorsheetImportDetail.OrderMapping)
            };
            var transaction = (await _unitOfWork.FloorSheetImportDetailRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();
            if (transaction.OrderMapping != null)
            {
                modelState.AddModelError(nameof(FloorsheetImportDetail), "Cannot Delete FloorSheet! Exists in OrderMapping");
            }
            return modelState;
        }
        */

        public async Task<FloorsheetImportDetailDto> EditFloorSheetMapping(int id, FloorsheetImportDetailDto editDto)
        {

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var floorsheet = (await _unitOfWork.FloorSheetImportDetailRepository.GetById(id));

                //Data for Update History
                var OldData = floorsheet;
                floorsheet.ClientName = editDto.ClientName;
                floorsheet.ClientCode = editDto.ClientCode;
                floorsheet.StockSymbol = editDto.StockSymbol;
                floorsheet.TransactionNumber = editDto.TransactionNumber;

                var date= _dateConverterService.EngToNep(editDto.DateBS); //comes english date so
                var nepDate = new DateTime(date.Year,date.Month,date.Day);
                
                floorsheet.ShareType = editDto.ShareType;
                floorsheet.Quantity = editDto.Quantity;
                floorsheet.Rate = editDto.Rate;
                floorsheet.Amount = editDto.Amount;
                floorsheet.CommissionAmount = editDto.CommissionAmount;
                floorsheet.CoQty = editDto.CoQty;
                floorsheet.Status = editDto.Status;
                floorsheet.BrokerNumber = editDto.BrokerNumber;

                var NewData = floorsheet;

                _unitOfWork.FloorSheetImportDetailRepository.Update(floorsheet);

                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.FloorSheet, id, OldData, NewData, null);

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return floorsheet.ToDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<OrderPreMappingDto> GetFloorsheetMapping(SearchTransactionDto searchDto)
        {
            var floorsheetImports = (await _floorSheetImportService.GetFloorsheetImportWithMapping(searchDto));

            var clientCodeList = floorsheetImports.Contents.Select(f => f.FloorsheetImportDetail.ClientCode).Distinct().ToList();
            var portfolioClientCodeMappingList = await _brokerClientCodeService.GetClientDetailFromClientCode(clientCodeList);
            return new OrderPreMappingDto
            {
                OrderMappingDto = floorsheetImports,
                PortfolioMappingDto = portfolioClientCodeMappingList
            };
        }

    }
}
