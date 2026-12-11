using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Mapping;
using PMS.Services.Services;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class ChargeRateController : Controller
    {
        private readonly IChargeSetupService _chargeSetupService;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;

        public ChargeRateController(IChargeSetupService chargeSetupService, IConfiguration configuration, IUnitOfWork unitOfWork)
        {
            _chargeSetupService = chargeSetupService;
            _configuration = configuration;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetChargeRate(int ChargeId)
        {
            var include = new[] {
                                     $"{nameof(ChargeRate.ChargeGroup)}.{nameof(ChargeGroup.ChargeClientTypes)}",
                                      $"{nameof(ChargeRate.ChargeGroup)}.{nameof(ChargeGroup.ChargePortfolioProducts)}",
                                       $"{nameof(ChargeRate.ChargeGroup)}.{nameof(ChargeGroup.ChargeTransactionTypes)}" };

            var chargeRate = await _unitOfWork.ChargeRateRepository.SelectWhereInclude(include, c => c.ChargeId == ChargeId && c.IsActive);
            if (chargeRate == null)
                return NotFound();

            return Ok(chargeRate);
        }

        [HttpGet]
        [Route("")]
        public async Task<PagedObject<ChargeGroupDto>> GetChargeRate(ChargeFilterModel chargeFilterModel)
       => _chargeSetupService.Filter(chargeFilterModel);


        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostChargeRate([FromBody] ChargeGroupDto chargeGroupDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var chargeRate = await _chargeSetupService.SaveChargeRateDto(chargeGroupDto);

            if (chargeRate == null)
                return StatusCode((int)HttpStatusCode.InternalServerError);

            return Ok(chargeRate);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteChargeRate(int id, string deleteRemarks)
        {
            if (ModelState.IsValid)
            {
                var ChargeRate = await _chargeSetupService.DeleteChargeRate(id, deleteRemarks);
                return Ok(ChargeRate);
            }
            else
            {
                return BadRequest(ModelState);
            }


        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateChargeRate(int id, [FromBody] ChargeGroupDto dto)
        {

            if (id != dto.Id)
                return BadRequest();
            var chargeDetails = await _unitOfWork.ChargeGroupRepository.SelectWhere(cd => cd.Id == id && cd.IsActive);
            if (chargeDetails.ToList().Count==0)
                return BadRequest();
            if (ModelState.IsValid)
            {

                var result = await _chargeSetupService.UpdateChargeRate(id, dto);
                return Ok(result);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet]
        [Route("ChargeDetails/{groupId}")]
        public async Task<IActionResult> GetChargeDetails(int groupId)
        {
            var chargeDetails = await _unitOfWork.ChargeGroupRepository.ChargeDetails(groupId).ToListAsync();
            if (chargeDetails.Count() == 0)
                return NotFound();

            return Ok(chargeDetails.Select(x => x.ToDto()));
        }
    }
}
