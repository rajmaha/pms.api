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
    public interface IOrderMappingService
    {
        Task MapFloorsheetAndUpdateTransaction(IEnumerable<OrderPostMappingDto> dto);
        Task<List<OrderMappingDto>> SaveFloorSheetMapping(IEnumerable<OrderPostMappingDto> dto);

        Task<bool> DeleteOrderSheetMapping(int id, string deleteRemarks);
       
    }

    public class OrderMappingService : IOrderMappingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICustomerTransactionService _customerTransactionService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        public OrderMappingService(IUnitOfWork unitOfWork, ICustomerTransactionService customerTransactionService, 
            IApplicationUserService applicationUserService, IDeleteHistoryService deleteHistoryService)
        {
            _unitOfWork = unitOfWork;
            _customerTransactionService = customerTransactionService;
            _applicationUserService = applicationUserService;
            _deleteHistoryService = deleteHistoryService;
        }


        public async Task MapFloorsheetAndUpdateTransaction(IEnumerable<OrderPostMappingDto> dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var orderMappingList = await SaveFloorSheetMapping(dto);

                await _customerTransactionService.TransactionBulkInsert(orderMappingList);

                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<List<OrderMappingDto>> SaveFloorSheetMapping(IEnumerable<OrderPostMappingDto> dto)
        {
            var floorsheetIdList = dto.Select(d => d.FloorSheetImportDetailId).ToList();

            var orderMappings = dto.Select(d => new OrderMapping
            {
                FloorsheetImportDetailId = d.FloorSheetImportDetailId,
                PortfolioAccountId = d.PortfolioAccountId
            });


            await _unitOfWork.OrderMappingRepository.AddRange(orderMappings);
            await _unitOfWork.SaveAsync();

            var result = await _unitOfWork.OrderMappingRepository.SelectWhereInclude(
                new[] { nameof(OrderMapping.FloorsheetImportDetail), $"{nameof(OrderMapping.FloorsheetImportDetail)}.{nameof(FloorsheetImportDetail.FloorsheetImport)}", nameof(OrderMapping.DealerOrder), nameof(OrderMapping.PortfolioAccount), $"{nameof(OrderMapping.PortfolioAccount)}.{nameof(PortfolioAccount.Client)}" },
                o => floorsheetIdList.Contains(o.FloorsheetImportDetailId));

            var test = result.Select(r => r.ToDto()).ToList();

            return test;
        }

        public async Task<bool> DeleteOrderSheetMapping(int id, string deleteRemarks)
        {
            try
            {
                var includes= new []{ nameof(OrderMapping.FloorsheetImportDetail),
                                    nameof(OrderMapping.PortfolioAccount),
                                    $"{nameof(OrderMapping.FloorsheetImportDetail)}.{nameof(FloorsheetImportDetail.FloorsheetImport)}",
                                    };
                await _unitOfWork.BeginTransactionAsync();
                var orderSheet = await _unitOfWork.OrderMappingRepository.SelectWhereInclude(includes, x => x.FloorsheetImportDetailId == id);
                if (orderSheet is null)
                    return false;
                //    orderSheet.ToList().ForEach(x => x.IsActive = false);
                //_unitOfWork.OrderMappingRepository.UpdateRange(orderSheet);
                foreach (var order in orderSheet)
                {
                    _unitOfWork.OrderMappingRepository.Delete(order.Id);
                }
                
                //updating respective tables
                var portfolioTransaction = (await _unitOfWork.PortfolioTransactionRepository.SelectWhere(x => x.PortfolioAccountId == orderSheet.SingleOrDefault().PortfolioAccountId));
                portfolioTransaction.ToList().ForEach(x => x.IsActive = false);
                _unitOfWork.PortfolioTransactionRepository.UpdateRange(portfolioTransaction);
                //reverting portfolio account
                await _customerTransactionService.RevertTransaction(orderSheet.ToList().ConvertAll(x=>x.ToDto()));
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.OrderSheet, id, deleteRemarks);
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


    }
}
