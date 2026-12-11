using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
  
    public class FDLimitController : Controller
    {
        private IFDLimitService _fdLimitService;

        public FDLimitController(IFDLimitService fdLimitService)
        {
            _fdLimitService = fdLimitService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetFDLimitById(int id)
        {
            var fdLimit = await _fdLimitService.GetFDLimitById(id);
            if(fdLimit == null)
            {
                return NotFound();
            }

            return Ok(fdLimit);
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetAllFDLimit(int? bfiId, decimal? Amount, int pageSize, int pageNo)
        {
            var fdLimitList = await _fdLimitService.GetAllFDLimit(bfiId,Amount,pageSize,pageNo);
            if(fdLimitList == null)
            {
                return NotFound();
            }
            return Ok(fdLimitList);
        }


        [HttpPost]
        [Route("")]
        public async Task<IActionResult> SaveFDLimit([FromBody] FDLimitDto fdLimitDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var modelState = await _fdLimitService.CheckDuplicateBfi(fdLimitDto.Id, fdLimitDto.BfiId);
            ModelState.Merge(modelState);
            if (ModelState.IsValid)
            {
                var fdLimit = await _fdLimitService.SaveFDLimit(fdLimitDto);
                return Ok(fdLimit);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateFDLimit(int id, [FromBody] FDLimitDto fdLimitDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var modelState = await _fdLimitService.CheckDuplicateBfi(id, fdLimitDto.BfiId);
            ModelState.Merge(modelState);
            if (ModelState.IsValid)
            {
                var fdLimit = await _fdLimitService.UpdateFDLimit(id, fdLimitDto);
                return Ok(fdLimit);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteFixedDepositAccount(int id, string deleteRemarks)
        {
            var result = await _fdLimitService.DeleteFDLimit(id, deleteRemarks);
            return Ok(result);
        }

    }
}
