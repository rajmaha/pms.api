using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PMS.API.PermissionBasedAuthorization;
using PMS.Entity.DTO;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class BrokerClientCodeController : Controller
    {
        private IBrokerClientCodeService _brokerClientCodeService;

        public BrokerClientCodeController(IBrokerClientCodeService brokerClientCodeService)
        {
            _brokerClientCodeService = brokerClientCodeService;
        }

        //get
        [HttpGet]
        [Route("{id?}")]
        [AuthorizeAction(Entity.Infrastructure.MenuName.CLIENT_AND_BROKER_MAPPING, Entity.Infrastructure.TaskName.READ)]
        public async Task<IActionResult> GetBrokerClientCode(int? id)
        {

            var brokerClientCode = await _brokerClientCodeService.GetBrokerClientCodeById(id);
            if (brokerClientCode == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(brokerClientCode);
            }
        }

        [HttpPost]
        [Route("")]
        [AuthorizeAction(Entity.Infrastructure.MenuName.CLIENT_AND_BROKER_MAPPING, Entity.Infrastructure.TaskName.CREATE)]
        public async Task<IActionResult> PostBrokerClientCode([FromBody] UserClientCodeDto dto)
        {
            var modelState = await _brokerClientCodeService.ValidateBrokerClientCode(dto);
            ModelState.Merge(modelState);

            if (!modelState.IsValid)
                return BadRequest(modelState);

            var result = await _brokerClientCodeService.SaveBrokerClientCode(dto);
            return Ok(result);
        }

        [HttpPut]
        [Route("{id}")]
        [AuthorizeAction(Entity.Infrastructure.MenuName.CLIENT_AND_BROKER_MAPPING, Entity.Infrastructure.TaskName.UPDATE)]
        public async Task<IActionResult> UpdateBrokerClientCode(int id, [FromBody] BrokerClientCodeDto brokerClientCodeDto)
        {
            var brokerClientCode = await _brokerClientCodeService.UpdateBrokerClientCode(id, brokerClientCodeDto);
            if (brokerClientCode == null)
            {
                return BadRequest();
            }
            return Ok(brokerClientCode);
        }

        [HttpDelete]
        [Route("{id}")]
        [AuthorizeAction(Entity.Infrastructure.MenuName.CLIENT_AND_BROKER_MAPPING, Entity.Infrastructure.TaskName.DELETE)]
        public async Task<IActionResult> DeleteBrokerClientCode(int id,string deleteRemarks)
        {
            var brokerClientCode = await _brokerClientCodeService.deleteBrokerClientCode(id,deleteRemarks);
            return Ok(brokerClientCode);
        }

        [HttpGet]
        [Route("")]
        [AuthorizeAction(Entity.Infrastructure.MenuName.CLIENT_AND_BROKER_MAPPING, Entity.Infrastructure.TaskName.READ)]
        public async Task<IActionResult> SearchBrokerClientCode(int? brokerId, int? clientId, string clientCode)
        {
            var brokerClientCode = await _brokerClientCodeService.SearchBrokerClientCode(brokerId, clientId, clientCode);
            if (brokerClientCode == null)
            {
                return NotFound();
            }

            return Ok(brokerClientCode);
        }
    }
}
