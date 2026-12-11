using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Repository.Interfaces;
using PMS.Services.Common;
using PMS.Services.Services;
using System.Net;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class DataController : Controller
    {
        private IDataCollectionService _dataCollectionService;
       
        public DataController(IDataCollectionService dataCollectionService)
        {
            _dataCollectionService = dataCollectionService;
           
        }

        [HttpGet]
        [Route("AnnualIncome/{id?}")]
        public async Task<IActionResult> GetAnnualIncome(int? id)
        {
            if (id == null)
            {
                var annualIncomeList = await _dataCollectionService.GetAnnualIncomes();

                if (annualIncomeList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(annualIncomeList);
                }
            }
            else
            {
                var annualIncome = await _dataCollectionService.GetAnnualIncomeById(id);
                if (annualIncome == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(annualIncome);
                }
            }
        }

        [HttpGet]
        [Route("BankBranch/{id?}")]
        public async Task<IActionResult> GetBankBranch(int? id)
        {
            if (id == null)
            {
                var bankBranchlist = await _dataCollectionService.GetBankBranch();
                if (bankBranchlist == null)
                {
                    return NoContent();
                }
                else
                {
                    return Ok(bankBranchlist);
                }
            }
            else
            {
                var bankBranch = await _dataCollectionService.GetBankBranch(id);
                if (bankBranch == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(bankBranch);
                }
            }
        }

        [HttpGet]
        [Route("BankBranchList/{bankId}")]
        public async Task<IActionResult> GetBankBranchList(int bankId)
        {
                var bankBranch = await _dataCollectionService.GetBankBranchList(bankId);
                if (bankBranch == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(bankBranch);
                }
        }

        [HttpGet]
        [Route("Bank/{id?}")]
        public async Task<IActionResult> GetBank(int? id)
        {
            if (id == null)
            {
                var bankList = await _dataCollectionService.GetBanks();
                if (bankList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(bankList);
                }

            }
            else
            {
                var bank = await _dataCollectionService.GetBankById(id);
                if (bank == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(bank);
                }
            }
        }

        [HttpGet]
        [Route("BusinessType/{id?}")]
        public async Task<IActionResult> GetBusinessType(int? id)
        {
            if (id == null)
            {
                var businessTypeList = await _dataCollectionService.GetBusinessTypes();

                if (businessTypeList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(businessTypeList);
                }
            }
            else
            {
                var businessType = await _dataCollectionService.GetBusinessById(id);
                if (businessType == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(businessType);
                }
            }
        }

        [HttpGet]
        [Route("Designation/{id?}")]
        public async Task<IActionResult> GetDesignation(int? id)
        {
            if (id == null)
            {
                var designationList = await _dataCollectionService.GetDesignations();
                if (designationList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(designationList);
                }
            }
            else
            {
                var designation = await _dataCollectionService.GetDesignationById(id);
                if (designation == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(designation);
                }
            }
        }

        [HttpGet]
        [Route("District/{id?}")]
        public async Task<IActionResult> GetDistrict(int? id)
        {
            if (id == null)
            {
                var districtList = await _dataCollectionService.GetDistricts();
                if (districtList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(districtList);
                }
            }
            else
            {
                var district = await _dataCollectionService.GetDistrictById(id);
                if (district == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(district);
                }
            }
        }

        [HttpGet]
        [Route("OccupationType/{id?}")]
        public async Task<IActionResult> GetoccupationType(int? id)
        {
            if (id == null)
            {
                var occupationtypeList = await _dataCollectionService.GetOccupationTypes();
                if (occupationtypeList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(occupationtypeList);
                }
            }
            else
            {
                var occupationType = await _dataCollectionService.GetOccupationTypeById(id);
                if (occupationType == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(occupationType);
                }
            }
        }

        [HttpGet]
        [Route("ProvinceDistrict/{id}")]
        public async Task<IActionResult> GetProvinceDistrictList(int id)
        {
                var province = await _dataCollectionService.GetProvinceDistrictList(id);
                if (province == null)
                    return NotFound();
                else
                    return Ok(province);
        }

        [HttpGet]
        [Route("Province/{id?}")]
        public async Task<IActionResult> GetProvince(int? id)
        {
            if (id == null)
            {
                var provinceList = await _dataCollectionService.GetProvinces();
                if (provinceList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(provinceList);
                }
            }
            else
            {
                var province = await _dataCollectionService.GetProvinceById(id);
                if (province == null)
                {
                    return NotFound();
                }

                else
                {
                    return Ok(province);
                }
            }
        }

        [HttpGet]
        [Route("Relationship/{id?}")]
        public async Task<IActionResult> GetRelationships(int? id)
        {
            if (id == null)
            {
                var relationshipList = await _dataCollectionService.GetRelationships();
                if (relationshipList == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(relationshipList);
                }
            }
            else
            {
                var relationship = await _dataCollectionService.GetRelationshipById(id);
                if (relationship == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(relationship);
                }
            }
        }

        [HttpGet]
        [Route("CompanyBranch/{id?}")]
        public async Task<IActionResult> GetCompanyBranch(int? id)
        {
            return Ok(await _dataCollectionService.GetCompanyBranch(id));
        }
    }
}
