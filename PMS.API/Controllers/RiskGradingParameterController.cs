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
    public class RiskGradingParameterController : ControllerBase
    {
        private readonly IRiskGradingParameterService _riskGradingParameterService;

        public RiskGradingParameterController(IRiskGradingParameterService riskGradingParameterService)
        {
            _riskGradingParameterService = riskGradingParameterService;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _riskGradingParameterService.GetRiskGradingData();
            return Ok(data);

        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]RiskGradingDataDto dto)
        {
            if (ModelState.IsValid)
            {
                var data = await _riskGradingParameterService.SaveRiskGradingParameter(dto);
                return Ok(data);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Edit(int id,[FromBody]RiskGradingDataDto dto)
        {
            if (ModelState.IsValid)
            {
                var data = await _riskGradingParameterService.EditRiskGradingParameter(id,dto);
                return Ok(data);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
