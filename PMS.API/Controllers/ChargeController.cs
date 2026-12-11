using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Mapping;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class ChargeController : Controller
    {
        private IChargeSetupService _chargeSetupService;
        public IChargeTransactionService _chargeTransactionService;
        public IChargeCalculationService _chargeCalculationService;
        public IFiscalYearService _fiscalYearService;
        public ChargeController(IChargeSetupService chargeSetupService, IChargeTransactionService chargeTransactionService,IChargeCalculationService chargeCalculationService, IFiscalYearService fiscalYearService)
        {
            _chargeSetupService = chargeSetupService;
            _chargeTransactionService = chargeTransactionService;
            _chargeCalculationService = chargeCalculationService;
            _fiscalYearService = fiscalYearService;
        }

        [HttpGet]
        [Route("{id?}")]
        public async Task<IActionResult> GetCharge(int? id)
        {
            if(id == null)
            {
                var chargeList = await _chargeSetupService.GetCharges();

                if (chargeList == null || chargeList.Count() == 0)
                    return NotFound();

                return Ok(chargeList);
            }
            else
            {
                var charge = await _chargeSetupService.GetCharge(id ?? 0);
                if (charge == null)
                    return NotFound();

                return Ok(charge);
            }
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostCharge([FromBody] ChargeDto charge)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newCharge = await _chargeSetupService.SaveCharge(charge);

            return Ok(newCharge);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> EditCharge(int id,[FromBody] ChargeDto charge)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var newCharge = await _chargeSetupService.UpdateCharge(id,charge);
            return Ok(newCharge);
        }



        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteCharge(int id, string deleteRemarks)
        {
            var chargeModelState = await _chargeSetupService.ValidateChargeDelete(id);
            ModelState.Merge(chargeModelState);
            if (ModelState.IsValid)
            {
                var Charge = await _chargeSetupService.DeleteCharge(id, deleteRemarks);
                return Ok(Charge);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpGet]
        [Route("ChargeExpiration")]
        public async Task<IActionResult> GetExpiredCharge(ExpiredChargeFilter expiredChargeFilter)
        {
            var expiredDetails =await _chargeTransactionService.ExpiredCharge(expiredChargeFilter);            
            return Ok(expiredDetails);
        }

        [HttpPost]
        [Route("ChargeCalculation")]
        public async Task<IActionResult> ChargeCalculation([FromBody]ChargeCalculationDto chargeCalculationDto)
        {
            chargeCalculationDto.AmountForCharge = chargeCalculationDto.AmountForCharge;
            var nextPaymentDate = chargeCalculationDto.ChargeFrom.AddYears(1);
            if (chargeCalculationDto.ChargeDeductionType == ChargeDeductionType.FiscalYear)
            {
                var fiscalYear = await _fiscalYearService.GetFiscalYear(chargeCalculationDto.ChargeFrom);
                nextPaymentDate = fiscalYear.FirstOrDefault().EndDate.AddDays(1);
            }
            chargeCalculationDto.ChargeTo =nextPaymentDate ;
            chargeCalculationDto.PortfolioProductId = chargeCalculationDto.PortfolioProductId;
            var chargeCalculation = await _chargeCalculationService.ChargeCalculationBulk(chargeCalculationDto.ToNewObject());
            return Ok(chargeCalculation);
        }
    }
}
