using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Services.Common;
using PMS.Services.Mapping;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class BrokerController : Controller
    {
        private IBrokerService _brokerService;
        private IDateConverterService _dateConverterObj;

        public BrokerController(IBrokerService brokerService, IResponseDtoHelper<object> responseDtoHelper, IDateConverterService dateconverterObj)
        {
            _brokerService = brokerService;
            _dateConverterObj = dateconverterObj;
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetBrokerInfo()
        {
            var brokerInfoList = await _brokerService.GetBrokerInfoAll();
            return Ok(brokerInfoList);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetBrokerInfoById(int id)
        {
            var brokerInfo = await _brokerService.GetBrokerInfo(id);

            return Ok(brokerInfo);
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostBrokerInfo([FromBody] BrokerDto brokerInfoDto)
        {
            if (!ModelState.IsValid)
                return NotFound("Invalid Request");

            var brokerModelState = await _brokerService.ValidateBroker(brokerInfoDto.BrokerId ?? 0, brokerInfoDto.BrokerName, brokerInfoDto.BrokerNo);
            ModelState.Merge(brokerModelState);

            if (ModelState.IsValid)
            {
                var broker = await _brokerService.SaveBrokerInfo(brokerInfoDto);
                return Ok(broker);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateBrokerInfo(int id, [FromBody] BrokerDto brokerInfoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

                var brokerModelState = await _brokerService.ValidateBroker(brokerInfoDto.BrokerId, brokerInfoDto.BrokerName, brokerInfoDto.BrokerNo);
                ModelState.Merge(brokerModelState);
            

            if (ModelState.IsValid)
            {
                var broker = await _brokerService.UpdateBrokerInfo(id, brokerInfoDto);
                /* if (brokerInfoDto == null)
                 {
                     return NotFound();
                 }*/
                return Ok(broker);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteBroker(int id, string deleteRemarks)
        {
            var brokerStateModel = await _brokerService.ValidateBrokeDelete(id);
            ModelState.Merge(brokerStateModel);
            if (ModelState.IsValid)
            {
                var broker = await _brokerService.DeleteBroker(id, deleteRemarks);

                return Ok(broker);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet]
        [Route("search")]
        public async Task<IActionResult> GetClientBySearch(string search, int? limit)
        {
            var data = await _brokerService.GetBrokerBySearch(search, limit);
            return Ok(data);
        }

    }
}
