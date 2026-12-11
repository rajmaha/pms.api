using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.DTO.InstitutionDtos;
using PMS.Services.Common;
using PMS.Services.Interface;
using PMS.Services.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class InstitutionKycController : Controller
    {
        private IInstitutionService _institutionService;
        private readonly IClientService _clientService;

        public InstitutionKycController(IInstitutionService institutionService, IClientService clientService)
        {
            _institutionService = institutionService;
            this._clientService = clientService;
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetInstitutionData(int id)
        {
            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var institution = await _institutionService.GetInstitution(id);

            if (institution == null)
                return NotFound();

            return Ok(institution);
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> SaveInstitutionData([FromBody] InstitutionDto institutionDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            //check email already exists 
            var emailState = await _institutionService.ValidateInstitutionEmail(institutionDto);
            ModelState.Merge(emailState);

            //check institution for contact number & login 
            var modelState = await _institutionService.ValidateInstitutionContactLogin(institutionDto);
            ModelState.Merge(modelState);

            if (ModelState.IsValid)
            {
                try
                {
                    var institution = await _institutionService.SaveInstitution(institutionDto);

                    if (institution == null)
                        return BadRequest();
                    return Ok(institution);
                }
                catch (UserNameOrEmailAlreadyExist ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return BadRequest(ModelState);
                }
                catch (Exception ex)
                {
                    throw;
                }

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateInstitutionData(int id, [FromBody] InstitutionDto institutionDto)
        {
            if (id != institutionDto.InstitutionId)
                return BadRequest();

            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            ModelState.Remove("ConfirmData.ApplicantName");//not required while updating
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var institution = await _institutionService.UpdateInstitution(id, institutionDto);

            return Ok(institution);
        }

        [HttpGet]
        [Route("Address/{id}")]
        public async Task<IActionResult> GetInstitutionAddress(int id)
        {
            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var institution = await _institutionService.GetInstitution(id);

            if (institution == null)
                return NotFound();

            return Ok(institution);
        }

        [HttpPut]
        [Route("Address/{id}")]
        public async Task<IActionResult> PutInstitutionAddress(int id, [FromBody] InstitutionAddressDto addressDto)
        {
            if (id != addressDto.InstitutionId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var institution = await _institutionService.UpdateInstitutionAddress(id, addressDto);

            if (institution == null)
                return BadRequest();

            return Ok(institution);
        }

        [HttpGet]
        [Route("Confirm/{id}")]
        public async Task<IActionResult> GetConfirmData(int id)
        {
            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var institution = await _institutionService.GetConfirmData(id);

            if (institution == null)
                return BadRequest();

            return Ok(institution);
        }

        [HttpPut]
        [Route("Confirm/{id}")]
        public async Task<IActionResult> UpdateConfirmData(int id, [FromBody] InstitutionConfirmDto confirmDto)
        {
            if (id != confirmDto.InstitutionId)
                return BadRequest();

            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var modelState = await _institutionService.ValidateInstitution(id);
            ModelState.Merge(modelState);

            if (modelState.IsValid)
            {

                var institution = await _institutionService.UpdateConfirmData(id, confirmDto);
                if (institution == null)
                    return BadRequest();
                else return Ok(institution);
            }

            else
            {
                return BadRequest(ModelState);

            }
        }


        [HttpGet]
        [Route("Detail/{id}")]
        public async Task<IActionResult> GetInstitutionDetail(int id)
        {
            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var institution = await _institutionService.GetInstitutionDetail(id);

            if (institution == null)
                return BadRequest();

            return Ok(institution);
        }


        [HttpGet]
        [Route("InstitutionalValidation/{id}")]
        public async Task<IActionResult> InstitutionalValidation(int id)
        {
            var modelState = await _institutionService.ValidateInstitution(id);
            ModelState.Merge(modelState);

            if (modelState.IsValid)
                return Ok();
            else
                return BadRequest(ModelState);

        }
    }
}