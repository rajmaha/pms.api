using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
using OfficeOpenXml;
using PMS.API.PermissionBasedAuthorization;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Services.Common;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcelImportController : Controller
    {

        public ExcelImportController(IFloorSheetImportService floorSheetImportService, IEmailService emailService, IBrokerService brokerService, IBrokerClientCodeService brokerClientCodeService,
                                     IFloorsheetMappingService floorsheetMappingService)
        {
            _floorSheetImportService = floorSheetImportService;
            _emailService = emailService;
            _brokerService = brokerService;
            this._brokerClientCodeService = brokerClientCodeService;
            _floorsheetMappingService = floorsheetMappingService;
        }
        private readonly IFloorSheetImportService _floorSheetImportService;

        private IEmailService _emailService;
        private readonly IBrokerService _brokerService;
        private readonly IBrokerClientCodeService _brokerClientCodeService;
        private readonly IFloorsheetMappingService _floorsheetMappingService;

        [HttpGet]
        [Route("FloorsheetImport")]
        [AuthorizeAction(MenuName.UPLOAD, TaskName.READ)]
        public async Task<PagedObject<FloorsheetImportDetailDto>> Get(DateTime? from,
                                                                  DateTime? to,
                                                                  int? brokerId,
                                                                  string clientName,
                                                                  string transcationNumber,
                                                                  string companyName,
                                                                  string clientCode,
                                                                  int pageSize,
                                                                  int pageNumber,
                                                                  StockDirection? transactionNature)
          => await _floorSheetImportService.Filter(from,
                                                   to,
                                                   brokerId,
                                                   clientName,
                                                   transcationNumber,
                                                   companyName,
                                                   clientCode,
                                                   pageSize,
                                                   pageNumber,
                                                   transactionNature);

        [HttpPost]
        [Route("FloorsheetImport")]
        [AuthorizeAction(MenuName.UPLOAD, TaskName.CREATE)]
        public async Task<ActionResult<FloorsheetImportDto>> Import([FromForm] ImportExcelDto dto, CancellationToken cancellationToken)
        {
            if (dto.BrokerId == 0 || await _brokerService.GetBrokerInfo(dto.BrokerId.Value) is null)
            {
                ModelState.AddModelError(nameof(ImportExcelDto.BrokerId), "Please select a valid Broker.");
                return BadRequest(ModelState);
            }

            if (dto.ExcelFile == null || dto.ExcelFile.Length <= 0 || !Path.GetExtension(dto.ExcelFile.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(nameof(ImportExcelDto.ExcelFile), "Please select a valid xlsx file.");
                return BadRequest(ModelState);
            }
            try
            {

                var floorsheetImport = await _floorSheetImportService.ImportFromExcel(dto.BrokerId.Value, dto.ExcelFile, cancellationToken);

                var checkMappedFloorsheet = await _brokerClientCodeService.CheckClientCodes(floorsheetImport.FloorsheetImportDetails.Select(fd => fd.ClientCode).Distinct().ToList());
                ModelState.Merge(checkMappedFloorsheet);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);


                var existingFloorsheetImportDetail = await _floorSheetImportService.GetExistingFloorsheet(floorsheetImport);

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                else
                {
                    var modelstate = _floorSheetImportService.CheckFloorsheetMapping(existingFloorsheetImportDetail);
                    ModelState.Merge(modelstate);

                    if (!ModelState.IsValid)
                        return BadRequest(modelstate);

                    await _floorSheetImportService.DeleteExistingFloorsheet(existingFloorsheetImportDetail);
                }

                floorsheetImport.CreatedDate = DateTime.Now.ToNepalTime();
                await _floorSheetImportService.Insert(floorsheetImport);

                return Ok(new ImportStatus(floorsheetImport.FloorsheetImportDetails.Count));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", ex.Message);
                return BadRequest(ModelState);
            }
        }


        [HttpPut]
        [Route("FloorsheetImport/{id}")]
        [AuthorizeAction(MenuName.UPLOAD, TaskName.UPDATE)]
        public async Task<IActionResult> FloorsheetImport(int id, [FromBody] FloorsheetImportDetailDto floorSheetDetailDto)
        {
            if (ModelState.IsValid)
            {

                var floorSheet = await _floorsheetMappingService.EditFloorSheetMapping(id, floorSheetDetailDto);
                if (floorSheet == null)
                    return BadRequest();
                else return Ok(floorSheet);
            }

            else
            {
                return BadRequest(ModelState);

            }
        }


        [HttpDelete]
        [Route("FloorsheetImport/{id}")]
        [AuthorizeAction(MenuName.UPLOAD, TaskName.DELETE)]
        public async Task<IActionResult> FloorsheetImport(int id, string deleteRemarks)
        {
            /*
            var floorSheetModelState = await _floorsheetMappingService.DeleteFloorSheetMappingValidate(id);
            ModelState.Merge(floorSheetModelState);
            if (ModelState.IsValid)
            {
                var result = await _floorsheetMappingService.DeleteFloorSheetMapping(id, deleteRemarks);
                return Ok(result);
            }
            else
            {
                return BadRequest(ModelState);
            }
            */
            var result = await _floorsheetMappingService.DeleteFloorSheetMapping(id, deleteRemarks);
            return Ok(result);
        }
    }


}

