using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class RiskGradingParameterDescriptionController : Controller
    {
        public readonly IRiskGradingParameterDescriptionService _riskGradingParameterDescriptionService;
        public RiskGradingParameterDescriptionController(IRiskGradingParameterDescriptionService riskGradingParameterDescriptionService)
        {
            _riskGradingParameterDescriptionService = riskGradingParameterDescriptionService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int? RiskLevelId, int? RiskGradingId, string Description, int pageSize, int pageNo)
        {
            var result = await _riskGradingParameterDescriptionService.GetRiskGradingParameterDescription(RiskLevelId, RiskGradingId, Description, pageSize, pageNo);
            if (result is null)
                return NoContent();

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] RiskGradingParameterDescriptionDto dto)
        {
            if (ModelState.IsValid)
            {
                var data = await _riskGradingParameterDescriptionService.SaveRiskGradingParameterDescription(dto);
                return Ok(data);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Edit(int id, [FromBody] RiskGradingParameterDescriptionDto dto)
        {
            if (ModelState.IsValid)
            {
                var data = await _riskGradingParameterDescriptionService.EditRiskGradingParameterDescription(id, dto);
                return Ok(data);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
