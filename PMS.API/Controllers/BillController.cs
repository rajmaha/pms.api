using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Services.Infrastructure;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
        private readonly IBillService _billService;


        public BillController(IBillService billService)
        {
            _billService = billService;
        }

        [HttpGet("[action]")]
        public async Task<PagedObject<BillingDto>> BillingList([FromQuery] BillingListFilterModel model)
            => await _billService.GetBillingList(model);

        [HttpGet("[action]")]
        public async Task<ActionResult<List<LegacyBillDto>>> List([FromQuery] List<int> Id)
        {
            var result = await _billService.GetBillById(Id);
            return !result.Any()
                    ? NotFound()
                    : (ActionResult<List<LegacyBillDto>>)result;
        }

        [HttpGet]
        public async Task<PagedObject<LegacyBillDto>> Get([FromQuery] BillFilterModel model)
            => await _billService.Filter(model);

        //[HttpGet]
        //public async Task<PagedObject<BillDto>> Get([FromQuery] BillFilterModel filterModel)
        //    => await _billService.Filter(filterModel);

        [HttpPost]
        public async Task<List<LegacyBillDto>> Post(List<BillingDto> billingDtos)
            => await _billService.GenerateBill(billingDtos);


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, string deleteRemarks)
        {
            var billModelState = await _billService.ValidateBillDelete(id);
            ModelState.Merge(billModelState);
            if (ModelState.IsValid)
            {
                var bill = await _billService.DeleteBill(id, deleteRemarks);
                return Ok(bill);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
