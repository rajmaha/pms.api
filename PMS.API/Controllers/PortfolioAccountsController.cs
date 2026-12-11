using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioAccountsController : ControllerBase
    {
        private readonly IPortfolioTransactionService _portfolioTransactionService;
        private readonly IChargeSetupService _chargeSetupService;
        private readonly IConfiguration _configuration;
        private readonly IPortfolioAccountService _portfolioAccountService;
        public PortfolioAccountsController(IPortfolioTransactionService portfolioTransactionService,
                                           IChargeSetupService chargeSetupService,
                                           IConfiguration configuration,
                                           IPortfolioAccountService portfolioAccountService,
                                           IApplicationUserService applicationUserService)
        {
            _portfolioTransactionService = portfolioTransactionService;
            _chargeSetupService = chargeSetupService;
            _configuration = configuration;
            _portfolioAccountService = portfolioAccountService;
        }

        [HttpGet("[action]")]
        public async Task<object> List()
            => await _portfolioAccountService.SearchList();

        [HttpGet]
        public async Task<PagedObject<PortfolioAccountDTO>> Get([FromQuery] PortfolioAccountFilterModel model)
            => await _portfolioAccountService.Filter(model);

        [HttpGet("{Id:int}")]
        public async Task<ActionResult> Get(int Id)
        {
            var result = await _portfolioAccountService.GetById(Id);
            return result is not null
                    ? Ok(result)
                    : NotFound();
        }

        [HttpGet("InitialData/{Id:int}")]
        public async Task<ActionResult> GetInitialData(int Id)
        {
            var result = await _portfolioAccountService.GetInitialData(Id);
            return result is not null
                    ? Ok(result)
                    : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] PortfolioAccountDTO portfolioAccountDto)
        {
            if (ModelState.IsValid)
            {
                portfolioAccountDto.Transactions.ToList().ForEach(x => x.TransactionDate = portfolioAccountDto.CommencementDate);
                portfolioAccountDto = await _portfolioAccountService.Insert(portfolioAccountDto);

                return CreatedAtAction(nameof(Get), new { portfolioAccountDto.Id }, portfolioAccountDto);
            }
            return BadRequest(ModelState);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] PortfolioAccountDTO portfolioAccountDTO)
        {
            if (ModelState.IsValid)
            {
                if (id != portfolioAccountDTO.Id)
                    return NotFound();
                var entityToEdit = await _portfolioAccountService.GetById(id);
                if (entityToEdit == null)
                    return NotFound();
                await _portfolioAccountService.Update(id,portfolioAccountDTO);
                return Ok(portfolioAccountDTO);
            }
            return BadRequest(ModelState);
        }
        [HttpPatch]
        [Route("UpdateUnApproved")]
        public async Task<IActionResult> UpdateUnApprovedList([FromBody] IEnumerable<int> portfolioAccountDTO)
        {
            var result = await _portfolioAccountService.UpdateUnApproved(portfolioAccountDTO.ToList());
            return Ok(result);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, string deleteRemarks)
        {
            var modelState = await _portfolioAccountService.ValidatePortfolioDelete(id);
            ModelState.Merge(modelState);
            if (ModelState.IsValid)
            {
                var result = await _portfolioAccountService.DeletePortfolio(id, deleteRemarks);
                return Ok(result);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet]
        [Route("search")]
        public async Task<IActionResult> GetPortfolioAccountBySearch(string search,int? limit)
        {
            var data = await _portfolioAccountService.GetPortfolioAccountBySearch(search, limit);
            return Ok(data);
        }

    }
}
