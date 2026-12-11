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
    public class BillPaymentController : Controller
    {
        private readonly IBillPaymentService _billPaymentService;
        private readonly IBillService _billService;

        public BillPaymentController(IBillPaymentService billPaymentService, IBillService billService)
        {
            _billPaymentService = billPaymentService;
            _billService = billService;
        }

        //[HttpGet]
        //[Route("GetBillForPayment")]
        //public async Task<PagedObject<BillDto>> GetBill([FromQuery] BillFilterModel model)
        //{
        //    model.IsPaid = false;
        //    return await _billService.Filter(model);
        //}

        [HttpPost]
        public async Task<IActionResult> SaveBillPayment([FromBody] IEnumerable<BillPaymentDto> billPaymentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var modelState = await _billPaymentService.CheckRemaingAmountValidation(billPaymentDto);
            ModelState.Merge(modelState);
            if (ModelState.IsValid)
            {
                var data = await _billPaymentService.SaveBillPayment(billPaymentDto, null);
                if (data == null)
                    return BadRequest();
                return Ok(data);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetBillPayment(int id)
        {
            var data = await _billPaymentService.GetBillPaymentById(id);
            if (data == null)
                return NotFound();
            return Ok(data);

        }

        [HttpGet]
        public async Task<PagedObject<BillPaymentDto>> Get(BillPaymentFilterModel model)
            => await _billPaymentService.GetBillPayment(model);

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBillPayment(int id, [FromBody] BillPaymentDto billPaymentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var data = await _billPaymentService.UpdateBillPayment(id, billPaymentDto);

            if (data == null)
                return BadRequest();

            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, string deleteRemarks)
        {
            var client = await _billPaymentService.DeleteBillPayment(id, deleteRemarks);
            return Ok(client);

        }



    }
}
