using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IFloorSheetImportService
    {
        Task<FloorsheetImport> ImportFromExcel(int brokerId, IFormFile formFile, CancellationToken cancellationToken);
        Task Insert(FloorsheetImport floorsheetImport);
        Task<PagedObject<FloorsheetImportDetailDto>> Filter(DateTime? from,
                                                                  DateTime? to,
                                                                  int? brokerId,
                                                                  string clientName,
                                                                  string transcationNumber,
                                                                  string companyName,
                                                                  string clientCode,
                                                                  int pageSize,
                                                                  int pageNumber,
                                                                  StockDirection? stockDirection);
        Task<PagedObject<OrderMappingDto>> GetFloorsheetImportWithMapping(SearchTransactionDto searchDto);
        Task<IEnumerable<FloorsheetImportDetail>> DeleteExistingFloorsheet(IEnumerable<FloorsheetImportDetail> floorsheetImportDetailList);
        Task<IEnumerable<FloorsheetImportDetail>> GetExistingFloorsheet(FloorsheetImport floorsheetImport);
        ModelStateDictionary CheckFloorsheetMapping(IEnumerable<FloorsheetImportDetail> floorsheetImportDetailList);
    }

    public class FloorSheetImportService : IFloorSheetImportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateConverterService _dateConverterService;

        public FloorSheetImportService(IUnitOfWork unitOfWork,
                                       IDateConverterService dateConverterService)
        {
            _unitOfWork = unitOfWork;
            _dateConverterService = dateConverterService;
        }
        public async Task Insert(FloorsheetImport floorsheetImport)
        {
            await _unitOfWork.FloorSheetImportRepository.Insert(floorsheetImport);
            await _unitOfWork.SaveAsync();
        }
        public async Task<FloorsheetImport> ImportFromExcel(int brokerId, IFormFile formFile, CancellationToken cancellationToken)
        {
            var floorsheetImport = new FloorsheetImport
            {
                BrokerId = brokerId,
                CreatedDate = DateTime.Now.ToNepalTime()
            };

            using (var stream = new MemoryStream())
            {
                await formFile.CopyToAsync(stream, cancellationToken);
                ExcelPackage.LicenseContext = LicenseContext.Commercial;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var package = new ExcelPackage(stream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    var rowCount = worksheet.Dimension.Rows;
                    var tranType = worksheet.Cells[7, 1].Value.ToString().Trim();
                    floorsheetImport.StockDirection = tranType.Contains("Sell")
                                                            ? StockDirection.Sell
                                                            : StockDirection.Buy;

                    for (int row = 21; row <= rowCount; row++)
                    {
                        var ClientName = $"{worksheet.Cells[row, 1].Value}";
                        var clientCode = ClientName.Split('(')?.Last()?.Trim(')', ' ');
                        if (string.IsNullOrEmpty(ClientName))
                            continue;

                        var DateBS = (worksheet.Cells[row, 4].Value?.ToString()?.Trim() ?? "0000-01-01").Split("-");

                        floorsheetImport.FloorsheetImportDetails.Add(new FloorsheetImportDetail
                        {
                            ClientName = ClientName.Split('(')?.First()?.TrimEnd(')', ' '),
                            ClientCode = clientCode,
                            StockSymbol = $"{worksheet.Cells[row, 2].Value}".Trim(),
                            TransactionNumber = $"{worksheet.Cells[row, 3].Value}".Trim(),
                            DateBS = Convert.ToDateTime(worksheet.Cells[row, 4].Value?.ToString()?.Trim() ?? "0001-01-01 00:00:00.0000000"),
                            DateAD = _dateConverterService.NepToEng(new NepDate
                            {
                                Year = int.Parse(DateBS[0]),
                                Month = int.Parse(DateBS[1]),
                                Day = int.Parse(DateBS[2])
                            }),

                            ShareType = $"{worksheet.Cells[row, 5].Value}".Trim(),
                            BrokerNumber = Convert.ToInt32(worksheet.Cells[row, 6].Value?.ToString()?.Trim() ?? "0"),
                            Quantity = Convert.ToUInt32(worksheet.Cells[row, 7].Value?.ToString()?.Replace(",", string.Empty)?.Trim() ?? "0"),
                            Rate = Convert.ToDecimal(worksheet.Cells[row, 8].Value?.ToString()?.Trim() ?? "0"),
                            Amount = Convert.ToDecimal(worksheet.Cells[row, 9].Value?.ToString()?.Trim() ?? "0"),
                            CommissionAmount = Convert.ToDecimal(worksheet.Cells[row, 10].Value?.ToString()?.Trim() ?? "0"),
                            Status = $"{worksheet.Cells[row, 11].Value}".Trim(),
                            CoQty = Convert.ToUInt32(worksheet.Cells[row, 12].Value?.ToString()?.Replace(",", string.Empty)?.Trim() ?? "0")
                        });

                    }

                }
            }

            return floorsheetImport;
        }

        public async Task<IEnumerable<FloorsheetImportDetail>> GetExistingFloorsheet(FloorsheetImport floorsheetImport)
        {
            var transactionNumberList = floorsheetImport.FloorsheetImportDetails.Select(fid => fid.TransactionNumber).Distinct();

            var existingFloorsheetImport = await _unitOfWork.FloorSheetImportDetailRepository.SelectWhereIncludeQuery(new[]
                {
                    //nameof(FloorsheetImportDetail.FloorsheetImport),
                    nameof(FloorsheetImportDetail.OrderMapping),
                    $"{nameof(FloorsheetImportDetail.OrderMapping)}.{nameof(OrderMapping.PortfolioAccount)}"
                },
                fdi =>fdi.IsActive && transactionNumberList.Contains(fdi.TransactionNumber)
            ).ToListAsync();

            return existingFloorsheetImport;
        }

        public async Task<IEnumerable<FloorsheetImportDetail>> DeleteExistingFloorsheet(IEnumerable<FloorsheetImportDetail> floorsheetImportDetailList)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                foreach (var floorsheetImportDetail in floorsheetImportDetailList)
                {
                    _unitOfWork.FloorSheetImportDetailRepository.Delete(floorsheetImportDetail);
                }
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return floorsheetImportDetailList;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public ModelStateDictionary CheckFloorsheetMapping(IEnumerable<FloorsheetImportDetail> floorsheetImportDetailList)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();

            var mappedFloorsheets = floorsheetImportDetailList.Where(fdi => fdi.OrderMapping != null).Select(fdi => new
            {
                TransactionNumber = fdi.TransactionNumber,
                PortfolioAccount = fdi.OrderMapping.PortfolioAccount.PortfolioAccountNumber
            });

            if (mappedFloorsheets.Count() > 0)
            {
                modelState.AddModelError("Error", "Some transactions are already mapped to customer portfolio account and cannot be deleted.");
                modelState.AddModelError("TransactionNumbers", $"{string.Join(", ", mappedFloorsheets.Select(f => f.TransactionNumber).ToList())}");
            }

            return modelState;
        }

        public async Task<PagedObject<FloorsheetImportDetailDto>> Filter(DateTime? from,
                                                                 DateTime? to,
                                                                 int? brokerId,
                                                                 string clientName,
                                                                 string transcationNumber,
                                                                 string companyName,
                                                                 string clientCode,
                                                                 int pageSize,
                                                                 int pageNumber,
                                                                 StockDirection? stockDirection)
        {
            if (from.HasValue)
            {
                var nepaliDate = _dateConverterService.EngToNep(from.Value);
                from = new DateTime(nepaliDate.Year, nepaliDate.Month, nepaliDate.Day);
            }

            if (to.HasValue)
            {
                var nepaliDate = _dateConverterService.EngToNep(to.Value);
                to = new DateTime(nepaliDate.Year, nepaliDate.Month, nepaliDate.Day);
            }

            var result = await _unitOfWork.FloorSheetImportDetailRepository.SelectWhereIncludeQuery(new[]
            {
                $"{nameof(FloorsheetImportDetail.FloorsheetImport)}.{nameof(FloorsheetImport.Broker)}"
            }, x => (!from.HasValue || x.DateBS.Date >= from.Value.Date)
                    && (!to.HasValue || x.DateBS.Date <= to.Value.Date)
                    && (string.IsNullOrWhiteSpace(clientName) || EF.Functions.Like(x.ClientName, $"%{clientName}%"))
                    && (string.IsNullOrWhiteSpace(transcationNumber) || EF.Functions.Like(x.TransactionNumber, $"%{transcationNumber}%"))
                    && (string.IsNullOrWhiteSpace(companyName) || EF.Functions.Like(x.StockSymbol, $"%{companyName}%"))
                    && (string.IsNullOrWhiteSpace(clientCode) || EF.Functions.Like(x.ClientCode, $"%{clientCode}%"))
                    && (!stockDirection.HasValue || stockDirection == x.FloorsheetImport.StockDirection)
                    && (!brokerId.HasValue || x.FloorsheetImport.BrokerId == brokerId) && x.IsActive == true)
                .OrderByDescending(x => x.FloorsheetImport.CreatedDate)
                .PageAsync(pageSize, pageNumber);
            return new PagedObject<FloorsheetImportDetailDto>(result.Contents.ConvertAll(x => x.ToDto()),
                                                              result.TotalPages,
                                                              result.CurrentPage);
        }

        public async Task<PagedObject<OrderMappingDto>> GetFloorsheetImportWithMapping(SearchTransactionDto searchDto)
        {
            var includes = new[] { nameof(FloorsheetImportDetail.FloorsheetImport),
                nameof(FloorsheetImportDetail.OrderMapping),
                $"{nameof(FloorsheetImportDetail.OrderMapping)}.{nameof(FloorsheetImportDetail.OrderMapping.PortfolioAccount)}",
                $"{nameof(FloorsheetImportDetail.OrderMapping)}.{nameof(FloorsheetImportDetail.OrderMapping.DealerOrder)}",
            };

            var pagedEntity = await _unitOfWork.FloorSheetImportDetailRepository.SelectWhereIncludeQuery(includes,
                x =>
                 (!searchDto.from.HasValue || x.DateAD.Date >= searchDto.from.Value.Date)
                && ((searchDto.IsMapped && x.OrderMapping != null && x.OrderMapping.IsActive == true) || (!searchDto.IsMapped && (x.OrderMapping == null || x.OrderMapping.IsActive != true)))
                && (!searchDto.brokerId.HasValue || x.FloorsheetImport.BrokerId == searchDto.brokerId)
                && (!searchDto.to.HasValue || x.DateAD.Date <= searchDto.to.Value.Date)
               && (string.IsNullOrWhiteSpace(searchDto.clientName) || EF.Functions.Like(x.ClientName, $"%{searchDto.clientName}%"))
               && (string.IsNullOrWhiteSpace(searchDto.transcationNumber) || EF.Functions.Like(x.TransactionNumber, $"%{searchDto.transcationNumber}%"))
               && (string.IsNullOrWhiteSpace(searchDto.companyName) || EF.Functions.Like(x.StockSymbol, $"%{searchDto.companyName}%"))
               && (string.IsNullOrWhiteSpace(searchDto.clientCode) || EF.Functions.Like(x.ClientCode, $"%{searchDto.clientCode}%"))
               && (!searchDto.transactionDirection.HasValue || searchDto.transactionDirection == x.FloorsheetImport.StockDirection)

               && x.IsActive == true

               ).OrderByDescending(x => x.FloorsheetImport.CreatedDate)
                .PageAsync(searchDto.pageSize, searchDto.pageNumber);

            return new PagedObject<OrderMappingDto>(pagedEntity.Contents.ConvertAll(x => x.ToOrderMappingDto()),
                                                    pagedEntity.TotalPages,
                                                    pagedEntity.CurrentPage);
        }

    }

}