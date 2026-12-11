using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Entity.Model.TransactionSummary;
using PMS.Repository;
using PMS.Services.Common;
using PMS.Services.Mapping;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioTransactionsController : ControllerBase
    {
        private readonly IPortfolioTransactionService _portfolioTransactionService;
        private readonly IChargeTransactionService _chargeTransactionService;
        private readonly IConfiguration _configuration;
        public PortfolioTransactionsController(IPortfolioTransactionService portfolioTransactionService, IChargeTransactionService chargeTransactionService,IConfiguration configuration)
        {
            _portfolioTransactionService = portfolioTransactionService;
            _chargeTransactionService = chargeTransactionService;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<PagedObject<PortfolioTransactionDTO>> Get(DateTime? from,
                                                                    DateTime? to,
                                                                    int? portfolioAccountId,
                                                                    int? transactionType,
                                                                    int pageSize,
                                                                    int pageNumber,
                                                                    ClientType? clientType)
            => await _portfolioTransactionService.Filter(pageSize,
                                                         pageNumber,
                                                         from,
                                                         to,
                                                         portfolioAccountId,
                                                         transactionType,
                                                         clientType);

        [HttpGet("{Id:int}")]
        public async Task<PortfolioTransactionDTO> Get(int Id)
            => await _portfolioTransactionService.GetById(Id);

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] PortfolioTransactionDTO portfolioTransactionDTO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var resultDto = await _portfolioTransactionService.Insert(portfolioTransactionDTO);
                    return CreatedAtAction(nameof(Get), new { resultDto.Id }, resultDto);
                }
                catch (Exception ex)
                {
                    if (ex.GetType() == typeof(StockNotInPossessionException))
                        ModelState.AddModelError(nameof(StockTransactionDTO.Quantity), "Selected stock quantity is currently not in possession.");

                    else if (ex.GetType() == typeof(ReferenceNumberRequiredException))
                        ModelState.AddModelError(nameof(PortfolioTransactionDTO.ReferenceNumber), "The field Reference Number is required.");

                    else if (ex.GetType() == typeof(InvalidReferenceNumberException))
                        ModelState.AddModelError(nameof(PortfolioTransactionDTO.ReferenceNumber), "Transaction not found for provided Reference Number.");
                    else
                        throw;
                    return BadRequest(ModelState);
                }
            }
            return BadRequest(ModelState);
        }

        [HttpGet("[action]")]
        public async Task<PortfolioTransactionSummary> Summarize(DateTime? transactionDate,
                                            int? portfolioAccountId)
            => await _portfolioTransactionService.SummarizeByDateAndPortfolioAccountId(transactionDate, portfolioAccountId);

        //[HttpPut]
        //[Route("{id}")]
        //public async Task<IActionResult> UpdatePortfolioTransaction(int id, [FromBody] PortfolioTransactionDTO dto)
        //{
        //    if (id != dto.Id)
        //        return BadRequest();
        //    var updatedPortfolioProduct = await _portfolioTransactionService.Update(id, dto);
        //    return Ok(updatedPortfolioProduct);
        //}

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdatePortfolioTransaction(int id, [FromBody] PortfolioTransactionDTO dto)
        {
            if (id != dto.Id)
                return BadRequest();
            var updatedPortfolioProduct = await _portfolioTransactionService.Edit(id, dto);
            return Ok(updatedPortfolioProduct);
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, string deleteRemarks)
        {
            var modelState = await _portfolioTransactionService.ValidatePortfolioTransactionDelete(id);
            ModelState.Merge(modelState);
            if (ModelState.IsValid)
            {
                var result = await _portfolioTransactionService.DeletePortfolioTransaction(id, deleteRemarks);
                return Ok(result);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        [Route("ChargeCalculation")]
        public async Task<IActionResult> ChargeCalculation(PortfolioTransactionDTO portfolioTransactionDTO)
        {
            var portfolioTransactionCharge = await _chargeTransactionService.PostPortfolioCharges(portfolioTransactionDTO);

            return Ok(portfolioTransactionCharge);
        }

        [HttpGet]
        [Route("WithdrawAmount")]
        public async Task<IActionResult> InvestmentWithdraw([FromQuery] InvestmentTransactionModel investmentModel)
        {
            if (investmentModel == null)
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest();
            investmentModel.TransactionTypeId= int.Parse(_configuration["TransactionTypeIds:Withdraw"]);
            var charges = await _portfolioTransactionService.CalculateExitLoadFee(investmentModel);
            return Ok(charges);
        }

        [HttpPost]
        [Route("Withdraw")]
        public async Task<IActionResult> InvestmentWithdraw([FromBody] IEnumerable<PortfolioTransactionDTO> portfolioTransactionDTO)
        {
            if (portfolioTransactionDTO == null)
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest();           
           var portfolioTransaction= await _portfolioTransactionService.CreateWithdraw(portfolioTransactionDTO);
            return Ok(portfolioTransaction);
        }
    }
}
