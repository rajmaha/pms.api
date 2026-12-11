using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Services.Interface;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MappingController : Controller
    {
        private readonly IFloorsheetMappingService _floorsheetMappingService;
        private readonly IOrderMappingService _orderMappingService;
        private readonly ICustomerTransactionService _customerTransactionService;

        public MappingController(IFloorsheetMappingService floorsheetMappingService, IOrderMappingService orderMappingService, ICustomerTransactionService customerTransactionService)
        {
            _floorsheetMappingService = floorsheetMappingService;
            _orderMappingService = orderMappingService;
            _customerTransactionService = customerTransactionService;
        }

        [HttpGet]
        [Route("PortfolioMapping")]
        public async Task<IActionResult> Get([FromQuery] SearchTransactionDto searchDto)
        {
            return Ok(await _floorsheetMappingService.GetFloorsheetMapping(searchDto));
        }

        [HttpPost]
        [Route("PortfolioMapping")]
        public async Task<IActionResult> PostMapping([FromBody] IEnumerable<OrderPostMappingDto> dto)
        {
            await _orderMappingService.MapFloorsheetAndUpdateTransaction(dto);

            return Ok();
        }



        [HttpDelete]
        [Route("PortfolioMapping/{id}")]
        public async Task<IActionResult> DeleteMapping(int id,string deleteRemarks)
        {
            var result = await _orderMappingService.DeleteOrderSheetMapping(id, deleteRemarks);
            return Ok(result);
        }


    }
}
