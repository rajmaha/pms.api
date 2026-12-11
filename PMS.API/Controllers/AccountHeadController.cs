using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Services.Mapping;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    public class AccountHeadController : Controller
    {
        private readonly IAccountHeadService _accountHeadService;
        public AccountHeadController(IAccountHeadService accountHeadService)
        {
            _accountHeadService = accountHeadService;
        }
        [HttpPost]
        [Route("api/AccountHead")]
        public async Task<IActionResult> SaveAccountHead([FromBody] AccountHeadDto accountHeadDto)
        {
            if (!ModelState.IsValid)
                return NotFound("Invalid Request");

            var accountHeadModeState = await _accountHeadService.ValidateAccountHead(accountHeadDto.AccountCode);
            ModelState.Merge(accountHeadModeState);
            if (ModelState.IsValid)
            {
                var accountHead = await _accountHeadService.SaveAccountHead(accountHeadDto);
                return Ok(accountHead.ToDto());
            }
            else
                return BadRequest(ModelState);
        }
        [HttpPut]
        [Route("api/AccountHead/{id}")]
        public async Task<IActionResult> UpdateAccounHead(int id, [FromBody] AccountHeadDto accountHeadDto)
        {
            if (id != accountHeadDto.Id)
                return BadRequest();

            var accountHead = await _accountHeadService.UpdateAccountHead(id, accountHeadDto);

            return Ok(accountHead);
        }

        [HttpGet]
        [Route("api/AccountHead/")]
        public async Task<IActionResult> GetAccountHead(int? accountTypeId)
        {
            if (accountTypeId == null)
            {
                var AccountHead = await _accountHeadService.GetAccountHeadAll();
                return Ok(AccountHead);
            }
            else
            {
                var AccountHeadList = await _accountHeadService.GetAccountHead(accountTypeId ?? 0);

                return Ok(AccountHeadList);
            }
        }

        [HttpDelete]
        [Route("api/AccountHead/{id}")]
        public async Task<IActionResult> DeleteAccountHead(int id)
        {
            var AccountHead = await _accountHeadService.DeleteAccountHead(id);
            return Ok(AccountHead);
        }
    }
}
