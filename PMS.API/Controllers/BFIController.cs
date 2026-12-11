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

    public class BFIController : Controller
    {
        private IBFIService _bFIService;

        public BFIController(IBFIService bFIService)
        {
            _bFIService = bFIService;
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetBfiById(int id)
        {
            var bfi = await _bFIService.GetBFIById(id);
            if(bfi == null)
            {
                return NotFound();
            }
            return Ok(bfi);
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetAllBfi()
        {
            var bfi = await _bFIService.GetAllBFI();
            if(bfi == null)
            {
                return NotFound();
            }
            return Ok(bfi);
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostBfi([FromBody] BFIDto bfiDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);         

            var bfi = await _bFIService.SaveBfiDto(bfiDto);
            return Ok(bfi);
        }

        [HttpPut]
        [Route("")]
        public async Task<IActionResult> UpdateBfi(int id ,[FromBody] BFIDto bfiDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bfi = await _bFIService.UpdateBfi(id, bfiDto);
            return Ok(bfi);
        }

        [HttpGet]
        [Route("InvestmentDetail/{id?}")]
        public async Task<IActionResult> GetInvestmentDetail(int? id)
        {
            return Ok(await _bFIService.GetInvestmentDetails(id));
        }
    }
}
