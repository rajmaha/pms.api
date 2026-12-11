using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Infrastructure;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class RejectedDetailsController : Controller
    {
        private readonly IRejectedDetailsService _rejectedDetailsService;
        public RejectedDetailsController(IRejectedDetailsService rejectedDetailsService)
        {
            _rejectedDetailsService = rejectedDetailsService;
        }
        [HttpPost]
        public async Task<IActionResult> SaveRejectedData([FromBody] IEnumerable<RejectedDetailsDto> rejectedDetailsDtos)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var data = await _rejectedDetailsService.SaveRejectedDetails(rejectedDetailsDtos);

            if (data == null)
                return BadRequest();
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetTest()
        {
            
            var data = await _rejectedDetailsService.GetRejectedDetails(RejectedModules.ClientKyc);
            if (data == null)
                return BadRequest();
            return Ok(data);
        }
    }
}
