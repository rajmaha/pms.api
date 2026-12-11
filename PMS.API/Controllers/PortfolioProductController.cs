using Microsoft.AspNetCore.Mvc;
using PMS.API.PermissionBasedAuthorization;
using PMS.Entity.DTO;
using PMS.Entity.Infrastructure;
using PMS.Services.Common;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class PortfolioProductController : Controller
    {
        private IPortfolioProductService _portfolioProductService;
        public PortfolioProductController(IPortfolioProductService portfolioProductService)
        {
            _portfolioProductService = portfolioProductService;
        }

        [HttpPost]
        [Route("")]
        [AuthorizeAction(MenuName.SETUP_PRODUCT, TaskName.CREATE)]
        public async Task<IActionResult> PostPortfolioProduct([FromBody]PortfolioProductDto portfolioProduct)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var portfolioProductDto = await _portfolioProductService.SavePortfolioProduct(portfolioProduct);

            if (portfolioProduct == null)
                return NotFound();

            return Ok(portfolioProductDto);
        }

        [HttpGet]
        [Route("")]
        [AuthorizeAction(MenuName.SETUP_PRODUCT, TaskName.READ)]
        public async Task<IActionResult> GetPortfolioProductList()
        {
           return Ok(await _portfolioProductService.GetAllPortfolioProduct());
        }

        [HttpGet]
        [Route("{id}")]
        [AuthorizeAction(MenuName.SETUP_PRODUCT, TaskName.READ)]
        public async Task<IActionResult> GetPortfolioProduct(int id)
        {
            var portfolioProduct = await _portfolioProductService.GetPortfolioProduct(id);

            return Ok(portfolioProduct);
        }

        [HttpPut]
        [Route("{id}")]
        [AuthorizeAction(MenuName.SETUP_PRODUCT, TaskName.UPDATE)]
        public async Task<IActionResult> UpdatePortfolioProduct(int id, [FromBody]PortfolioProductDto portfolioProductDto)
        {
            if (id != portfolioProductDto.Id)
                return BadRequest();

            var updatedPortfolioProduct = await _portfolioProductService.UpdatePortfolioProduct(id, portfolioProductDto);

            return Ok(updatedPortfolioProduct);
        }

        [HttpDelete]
        [Route("{id}")]
        [AuthorizeAction(MenuName.SETUP_PRODUCT, TaskName.DELETE)]
        public async Task<IActionResult> DeletePortfolioProduct(int id,string deleteRemarks)
        {
            var modelState = await _portfolioProductService.ValidatePortfolioProductDelete(id);
            ModelState.Merge(modelState);
            if (ModelState.IsValid)
            {
                var portfolio = await _portfolioProductService.DeletePortfolioProduct(id, deleteRemarks);
                return Ok(portfolio);
            }
            else 
            {
                return BadRequest(ModelState);
            }
        }
    }
}
