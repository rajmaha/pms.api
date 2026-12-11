using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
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
    public class CompanyController : Controller
    {
        private ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }


        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetCompanyAll()
        {
            var companyList = await _companyService.GetCompanyAll();
            return Ok(companyList);
        }


        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCompany(int id)
        {

            var company = await _companyService.GetCompanyInfo(id);
            if (company == null)
            {
                return NotFound();
            }

            return Ok(company);
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostCompany([FromBody] CompanyDto companyDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var company = await _companyService.SaveCompany(companyDto);
            return Ok(company);
        }


        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] CompanyDto companyDto)
        {
            if (id != companyDto.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var company = await _companyService.UpdateCompanyInfo(id, companyDto);
            if (company == null)
            {
                return NotFound();
            }

            return Ok(company);
        }


        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteCompany(int id, string deleteRemarks)
        {
            var modelState = await _companyService.ValidateDeleteCompany(id);
            ModelState.Merge(modelState);
            if (ModelState.IsValid)
            {
                var company = await _companyService.DeleteCompany(id, deleteRemarks);
                return Ok(company);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet]
        [Route("Search")]
        public async Task<IActionResult> GetCompanyBySearch(string name,int? limit)
        {
            var companySearch = await _companyService.GetCompanybySearch(name, limit);
            return Ok(companySearch);
        }
    }
}
