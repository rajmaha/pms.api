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
    public class BFIBankAccountController : Controller
    {
        private IBFIBankAccountService _bFIBankAccountService;

        public BFIBankAccountController(IBFIBankAccountService bFIBankAccountService)
        {
            _bFIBankAccountService = bFIBankAccountService;

        }

        [HttpGet]
        public async Task<IActionResult> GetBFIBankAccount(int? BfiId, int? BfiBranchId, string AccountNumber, int PageSize, int PageNumber)
        {
            var bankAssessmentParameter = await _bFIBankAccountService.GetAllBFIBankAccount(BfiId,BfiBranchId,AccountNumber,PageSize,PageNumber);
            return Ok(bankAssessmentParameter);
        }

        [HttpGet]
        [Route("id")]
        public async Task<IActionResult> GetBFIBankAccountById(int id)
        {
            var bankAssessmentParameterById = await _bFIBankAccountService.GetByIdBFiBankAccount(id);
            return Ok(bankAssessmentParameterById);
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> InsertBFIBankAccount([FromBody] BFIBankAccountDto bFIBankAccountDto)
        {
            if (ModelState.IsValid)
            {
                var broker = await _bFIBankAccountService.SaveBankAssessment(bFIBankAccountDto);
                return Ok(broker);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateBFIBankAccount(int id, [FromBody] BFIBankAccountDto bFIBankAccountDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            else
            {
                var bankAssessmentParameter = await _bFIBankAccountService.UpdateBFIBankAccount(id, bFIBankAccountDto);
                if (bankAssessmentParameter == null)
                {
                    return NotFound();
                }
                return Ok(bankAssessmentParameter);
            }

        }



        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteBFIBankAccount(int id,string deleteRemarks)
        {
            {
                var result= await _bFIBankAccountService.DeleteBFIBankAccount(id,deleteRemarks);
                return Ok(result);
            }
        }

    }
}
