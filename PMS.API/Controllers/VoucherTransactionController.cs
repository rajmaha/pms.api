using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using PMS.Entity.DTO;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class VoucherTransactionController : Controller
    {
        private readonly IVoucherService _voucherService;
        private readonly IVoucherDetailService _voucherDetailService;

        public VoucherTransactionController(IVoucherService voucherService, IVoucherDetailService voucherDetailService)
        {
            _voucherService = voucherService;
            _voucherDetailService = voucherDetailService;
        }
        [HttpPost]
        [Route("CreateVoucher")]
        public async Task<IActionResult> CreateVoucher([FromBody] VoucherDto voucherDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            try
            {
                var createVoucher = await _voucherDetailService.CreateVoucher(voucherDto);
                return Ok(createVoucher);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        //[HttpGet]
        //[Route("")]
        //public IActionResult GetVoucher()
        //{
        //    return Ok();
        //}
        //[HttpDelete]
        //public IActionResult DeleteVocher()
        //{
        //    return Ok();
        //}

    }
}
