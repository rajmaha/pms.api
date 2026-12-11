using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Model;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptController : ControllerBase
    {

        private readonly IReceiptServices _receiptServices;
        public ReceiptController(IReceiptServices receiptServices)
        {
            _receiptServices = receiptServices;
        }


        [HttpGet]
        [Route("GetReceiptType")]
        public async Task<IActionResult> GetReceiptType()
        {
            var receiptType = await _receiptServices.GetReceiptType();
            return Ok(receiptType);
        }

        [HttpPost]
        public async Task<IActionResult> SaveReceiptType([FromBody] ReceiptDto receiptDto)
        {
            var receiptType = await _receiptServices.SaveReceipt(receiptDto);
            return Ok(receiptType);
        }
        [HttpGet]
        public async Task<PagedObject<ReceiptDto>> GetReceipt([FromQuery]ReceiptFilterModel model)
        {
            var result = await _receiptServices.GetReceipt(model);
            return result;
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReceipt(int id, string deleteRemarks)
        {
            var result = await _receiptServices.DeleteReceipt(id, deleteRemarks);
            return Ok(result);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateReceipt(int id,[FromBody] ReceiptDto receiptDto)
        {
            var receipt = await _receiptServices.UpdateReceipt(id,receiptDto);
            return Ok(receipt);
        }




    }
}
