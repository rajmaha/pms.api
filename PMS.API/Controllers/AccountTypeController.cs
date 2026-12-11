using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using PMS.Data.Migrations;
using PMS.Entity.DTO;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    public class AccountTypeController : Controller
    {
        private readonly IAccountTypeService _accountTypeService;

        public AccountTypeController(IAccountTypeService accountTypeService)
        {
            _accountTypeService = accountTypeService;
        }
        [HttpPost]
        [Route("api/AccountType")]
        public async Task<IActionResult> CreateAccountType([FromBody] AccountTypeDto accountTypeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var accountType = await _accountTypeService.SaveAccountType(accountTypeDto);
            return Ok(accountType);
        }

        [HttpPut]
        [Route("api/AccountType/{id}")]
        public async Task<IActionResult> UpdateAccountType(int id, [FromBody] AccountTypeDto accountTypeDto)
        {
            if (id != accountTypeDto.Id)
                return BadRequest();

            var accountType = await _accountTypeService.UpdateAccountType(id, accountTypeDto);

            return Ok(accountType);
        }
        [HttpGet]
        [Route("api/AccountType/")]
        public async Task<IActionResult> GetAccountType(int? accountTypeId)
        {
            if (accountTypeId == null)
            {
                var AccountTypeList = await _accountTypeService.GetAccountTypeAll();

                return Ok(AccountTypeList);
            }
            else
            {
                var AccountTypeList = await _accountTypeService.GetAccountType(accountTypeId ?? 0);

                return Ok(AccountTypeList);
            }
        }

        [HttpDelete]
        [Route("api/AccountType/{id}")]
        public async Task<IActionResult> DeleteAccountType(int id)
        {
            var childAccount = _accountTypeService.ChildAccountTypeExist(id).Result;
            if (childAccount)
            {
                ModelState.AddModelError("AccountType", "Child Account Type Exist");
                return BadRequest(ModelState);
            }
            var AccountHead = _accountTypeService.AccountHeadExist(id).Result;
            if (AccountHead)
            {
                ModelState.AddModelError("AccountType", "Account Head Exist");
                return BadRequest(ModelState);
            }
            var AccountType = await _accountTypeService.DeleteAccountType(id);
            return Ok(AccountType);
        }
    }
}
