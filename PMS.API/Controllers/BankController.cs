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
    [ApiController]
    public class BankController : ControllerBase
    {
        private readonly IBankService _bankService;

        public BankController(IBankService bankService)
        {
            _bankService = bankService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBank(int? bankId, string bankName, string bankClass, int pageSize, int pageNumber)
        {
            var bank = await _bankService.GetBankData(bankId,bankName, bankClass, pageSize, pageNumber);
            return Ok(bank);
        }

        [HttpPost]
        public async Task<IActionResult> PostBank(BankDto dto)
        {
            var modelStateBank = await _bankService.CheckDuplicateBank(null, dto.BankName);
            ModelState.Merge(modelStateBank);
            if (ModelState.IsValid)
            {
                var bank = await _bankService.SaveBankData(dto);
                return Ok(bank);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBank(int id, BankDto dto)
        {
            if (id != dto.Id)
                return BadRequest();
            var modelStateBank = await _bankService.CheckDuplicateBank(id, dto.BankName);
            var modelStateBankBranch = await _bankService.CheckDuplicateBranchName(dto);
            ModelState.Merge(modelStateBank);
            ModelState.Merge(modelStateBankBranch);


            if (ModelState.IsValid)
            {
                var bank = await _bankService.EditBankData(id, dto);
                return Ok(bank);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBank(int id, string deleteRemarks)
        {
            var result = await _bankService.DeleteBankData(id, deleteRemarks);
            return Ok(result);
        }

    }
}
