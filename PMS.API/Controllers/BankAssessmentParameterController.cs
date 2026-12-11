using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Entity.FixedReturn;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PMS.Services.Mapping;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class BankAssessmentParameterController : Controller
    {
        private IBankAssesmentParameterService _bankAssesmentParameterService;

        public BankAssessmentParameterController(IBankAssesmentParameterService bankAssesmentParameter)
        {
            _bankAssesmentParameterService = bankAssesmentParameter;

        }

        [HttpGet]
        public async Task<IActionResult> Get(int? BfiId, int? FiscalYearId, bool? IsEligible, int PageSize, int PageNumber)
        {
            var result = await _bankAssesmentParameterService.GetAllBankAssessmentParameter(BfiId,FiscalYearId,IsEligible,PageSize,PageNumber);
            return Ok(result);
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> InsertBankAssesmentParameter([FromBody] BankAssessmentParameterDto bankAssessment)
        {
            if (ModelState.IsValid)
            {
                var broker = await _bankAssesmentParameterService.SaveBankAssessment(bankAssessment);
                return Ok(broker);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateBankAssesmentParameter(int id, [FromBody] BankAssessmentParameterDto bankAssessmentParameterDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            else
            {
                var bankAssessmentParameter = await _bankAssesmentParameterService.UpdateBankAssessmentParameter(id, bankAssessmentParameterDto);
                if (bankAssessmentParameter == null)
                {
                    return NotFound();
                }
                return Ok(bankAssessmentParameter);
            }

        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteBankAssesmentParameter(int id,string deleteRemarks)
        {
            var result = await _bankAssesmentParameterService.DeleteBankAssessmentParameter(id,deleteRemarks);
            return Ok(result);       
        }

        [HttpGet]
        [Route("BFIIndicator")]
        public async Task<IActionResult> GetBFiIndicator(int BfiId, int FiscalYearId, FiscalPaymentPeriod? PaymentPeriod, BankAssessmentParameterType? ReportType)
        {
            var result = await _bankAssesmentParameterService.GetBFIIndicator(BfiId, FiscalYearId, PaymentPeriod,ReportType);
            return Ok(result);
        }


    }
}

