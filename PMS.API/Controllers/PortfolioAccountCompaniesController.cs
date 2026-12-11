using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioAccountCompaniesController : ControllerBase
    {
        private readonly IPortfolioAccountCompanyService _portfolioAccountCompanyService;

        public PortfolioAccountCompaniesController(IPortfolioAccountCompanyService portfolioAccountCompanyService)
        {
            _portfolioAccountCompanyService = portfolioAccountCompanyService;
        }

        [HttpGet("{PortfolioAccountId:int}")]
        public async Task<ActionResult> GetAsync(int PortfolioAccountId)
        {
            var result = await _portfolioAccountCompanyService.GetSummaryValuation(PortfolioAccountId);
            return result is null
                    ? NotFound()
                    : Ok(result);
        }
    }
}
