using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PMS.API.PermissionBasedAuthorization;
using PMS.Entity.DTO;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Services.Common;
using PMS.Services.Interface;
using System;
using System.Net;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class ClientKycController : Controller
    {
        private IClientKycService _clientKycService;
        private readonly IClientService _clientService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ClientKycController(IClientKycService clientKycService, IClientService clientService, IHttpContextAccessor httpContextAccessor)
        {
            _clientKycService = clientKycService;
            this._clientService = clientService;
            this._httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [Route("PersonalInfo/{id}")]
        public async Task<IActionResult> GetPersonalInfo(int? id)
        {
            if (id == null)
            {
                var personalInfoList = _clientKycService.GetPersonalInfo();

                return Ok(personalInfoList);
            }
            else
            {
                var hasPermission = await _clientService.CheckEditPermission(id??0);

                if (!hasPermission)
                    return Unauthorized();

                var personalInfo = await _clientKycService.GetPersonalInfo(id ?? 0);

                if (personalInfo == null)
                    return NotFound();

                return Ok(personalInfo);
            }
        }

        [HttpPut]
        [Route("PersonalInfo/{id}")]
        public async Task<IActionResult> UpdatePersonalInfo(int id, [FromBody] PersonalInfoDto personalInfoDto)
        {
            if (id != personalInfoDto.CustomerId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var customer = await _clientKycService.UpdatePersonalInfo(id, personalInfoDto);

            return Ok(customer);
        }

        [HttpPost]
        [Route("PersonalInfo")]
        [AllowAnonymous]
        public async Task<IActionResult> PostPersonalInfo([FromBody] PersonalInfoDto personalInfoDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            //if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
            //{
                //check client email already exist
                var emailState = await _clientKycService.ValidateClientEmail(personalInfoDto);
                ModelState.Merge(emailState);

                //check client for contact number & login 
                var modelState = await _clientKycService.ValidateClientContactLogin(personalInfoDto);
                ModelState.Merge(modelState);
            //}

            if (ModelState.IsValid)
            {
                try
                {
                    var customer = await _clientKycService.SavePersonalInfo(personalInfoDto);
                    return Ok(customer);
                }
                catch(UserNameOrEmailAlreadyExist ex)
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

        [HttpGet]
        [Route("AbroadDetail/{id}")]
        public async Task<IActionResult> GetAbroadCustomerDetail(int id)
        {
            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var abroadDetail = await _clientKycService.GetAbroadCustomerDetail(id);

            if (abroadDetail == null)
                return NotFound();

            return Ok(abroadDetail);
        }

        [HttpPost]
        [Route("AbroadDetail")]
        public async Task<IActionResult> AbroadCustomerDetail([FromBody] AbroadCustomerDetailDto abroadCustomerDetailDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var hasPermission = await _clientService.CheckEditPermission(abroadCustomerDetailDto.CustomerId);

            if (!hasPermission)
                return Unauthorized();

            var data = await _clientKycService.SaveAbroadCustomerDetail(abroadCustomerDetailDto);

            if (data == null)
                return BadRequest();

            return Ok(data);
        }

        [HttpPut("AbroadDetail/{customerId:int}")]
        public async Task<IActionResult> AbroadCustomerDetail(int customerId, [FromBody] AbroadCustomerDetailDto abroadCustomerDetailDto)
        {
            if (customerId != abroadCustomerDetailDto.CustomerId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var data = await _clientKycService.UpdateAbroadCustomerDetail(customerId, abroadCustomerDetailDto);

            if (abroadCustomerDetailDto.IsOutsideNepal)
            {
                if (data == null)
                    return BadRequest();
                else
                    return Ok(data);
            }
            else
            {
                return Ok(new AbroadCustomerDetailDto { IsOutsideNepal = abroadCustomerDetailDto.IsOutsideNepal, });
            }
        }

        [HttpGet]
        [Route("Address/{id}")]
        public async Task<IActionResult> Address(int id)
        {
            var hasPermission = await _clientService.CheckEditPermission(id);

            if (!hasPermission)
                return Unauthorized();

            var addressDto = await _clientKycService.GetCustomerAddress(id);

            if (addressDto == null)
                return NotFound();

            return Ok(addressDto);
        }

        [HttpPost]
        [Route("Address")]
        public async Task<IActionResult> Address([FromBody] ClientKycAddressDto addressDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(addressDto.CustomerId??0);

            if (!hasPermission)
                return Unauthorized();

            var addresses = await _clientKycService.SaveCustomerAddress(addressDto);

            if (addresses == null)
                return BadRequest();

            return Ok(addresses);
        }

        [HttpPut]
        [Route("Address/{customerId}")]
        public async Task<IActionResult> Address(int customerId, [FromBody] ClientKycAddressDto addressDto)
        {
            if (customerId != addressDto.CustomerId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var addresses = await _clientKycService.UpdateCustomerAddress(customerId, addressDto);

            if (addresses == null)
                return BadRequest();

            return Ok(addresses);
        }


        [HttpGet]
        [Route("BankAccount/{customerId}")]
        public async Task<IActionResult> BankAccount(int customerId)
        {
            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var bankAccount = await _clientKycService.GetCustomerBankAccount(customerId);

            if (bankAccount == null)
                return NotFound();

            return Ok(bankAccount);
        }

        [HttpPost]
        [Route("BankAccount")]
        public async Task<IActionResult> BankAccount([FromBody] BankAccountDto bankAccountDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(bankAccountDto.CustomerId);

            if (!hasPermission)
                return Unauthorized();

            var bankAccount = await _clientKycService.SaveCustomerBankAccount(bankAccountDto);

            if (bankAccount == null)
                return BadRequest();

            return Ok(bankAccount);
        }

        [HttpPut]
        [Route("BankAccount/{customerId}")]
        public async Task<IActionResult> BankAccount(int customerId, [FromBody] BankAccountDto bankAccountDto)
        {
            if (customerId != bankAccountDto.CustomerId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var bankAccountNew = await _clientKycService.UpdateCustomerBankAccount(customerId, bankAccountDto);

            if (bankAccountDto == null)
                return BadRequest();

            return Ok(bankAccountNew);
        }

        [HttpGet]
        [Route("UserDocument/{customerId}")]
        public async Task<ActionResult<ResponseDto<object>>> GetCustomerDocument(int customerId)
        {
            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var customerDocumentResponseDto = await _clientKycService.GetCustomerDocument(customerId);

            if (customerDocumentResponseDto == null)
                return NotFound();

            return Ok(customerDocumentResponseDto);
        }

        [HttpPost]
        [Route("UserDocument")]
        public async Task<IActionResult> SaveCustomerDocument(UserDocumentDto userDocumentDto)
        {
            var customer = await _clientKycService.GetCustomer(userDocumentDto.CustomerId);

            if (customer == null)
                return BadRequest();

            var hasPermission = await _clientService.CheckEditPermission(userDocumentDto.CustomerId);

            if (!hasPermission)
                return Unauthorized();

            if (!customer.IsOutsideNepal)
            {
                ModelState.Remove("ProofOfResidenceImage");
            }

            if (!customer.IsOutsideNepal)
            {
                ModelState.Remove("ProofOfResidenceImage");
            }
            if (!customer.IsMinorAccount)
            {
                ModelState.Remove("GuardianPhoto");
                ModelState.Remove("GuardianCitizenshipFront");
                ModelState.Remove("GuardianCitizenshipBack");
                ModelState.Remove("BirthRegistration");
            }
            else
            {
                ModelState.Remove("CitizenshipFrontImage");
                ModelState.Remove("CitizenshipBackImage");
            }

            if (!customer.KeepNominee)
            {
                ModelState.Remove("NomineeCitizenshipFront");
                ModelState.Remove("NomineeCitizenshipBack");
                ModelState.Remove("NomineeSignature");
                ModelState.Remove("NomineeProfile");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userDocumentResponseDto = await _clientKycService.SaveUserDocument(userDocumentDto);

            if (userDocumentDto == null)
                return BadRequest();

            return Ok(userDocumentResponseDto);
        }

        [HttpPut]
        [Route("UserDocument/{customerId}")]
        public async Task<IActionResult> UpdateCustomerDocument(int customerId, UserDocumentDto userDocumentDto)
        {
            if (customerId != userDocumentDto.CustomerId)
                return null;

            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var customer = await _clientKycService.GetCustomer(userDocumentDto.CustomerId);

            if (customer == null)
                return BadRequest();

            if (!customer.IsOutsideNepal)
            {
                ModelState.Remove("ProofOfResidenceImage");
            }
            if (!customer.IsMinorAccount)
            {
                ModelState.Remove("GuardianPhoto");
                ModelState.Remove("GuardianCitizenshipFront");
                ModelState.Remove("GuardianCitizenshipBack");
                ModelState.Remove("BirthRegistration");
            }
            else
            {
                ModelState.Remove("CitizenshipFrontImage");
                ModelState.Remove("CitizenshipBackImage");
            }

            if (!customer.KeepNominee)
            {
                ModelState.Remove("NomineeCitizenshipFront");
                ModelState.Remove("NomineeCitizenshipBack");
                ModelState.Remove("NomineeSignature");
                ModelState.Remove("NomineeProfile");
            }


            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userDocumentResponseDto = await _clientKycService.UpdateUserDocument(customerId, userDocumentDto);

            if (userDocumentDto == null)
                return BadRequest();

            return Ok(userDocumentResponseDto);
        }

        [HttpGet]
        [Route("Occupation/{customerId}")]
        public async Task<IActionResult> GetOccupation(int customerId)
        {
            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var occupationDto = await _clientKycService.GetCustomerOccupation(customerId);

            if (occupationDto == null)
                return NotFound();

            return Ok(occupationDto);
        }

        [HttpPost]
        [Route("Occupation")]
        public async Task<IActionResult> SaveOccupation([FromBody] OccupationDto occupationDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(occupationDto.CustomerId);

            if (!hasPermission)
                return Unauthorized();

            occupationDto = await _clientKycService.SaveOccupation(occupationDto);

            if (occupationDto == null)
                return BadRequest();

            return Ok(occupationDto);
        }


        [HttpPut]
        [Route("Occupation/{customerId}")]
        public async Task<IActionResult> PutOccupation(int customerId, [FromBody] OccupationDto occupationDto)
        {
            if (customerId != occupationDto.CustomerId)
                return BadRequest();

            var occupationModelState = _clientKycService.ValidateOccupation(occupationDto);
            ModelState.Merge(occupationModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            occupationDto = await _clientKycService.UpdateOccupation(customerId, occupationDto);

            if (occupationDto == null)
                return BadRequest();

            return Ok(occupationDto);
        }

        [HttpGet]
        [Route("Confirm/{customerId}")]
        public async Task<IActionResult> GetConfirm(int customerId)
        {
            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var confirmData = await _clientKycService.GetConfirmDto(customerId);

            if (confirmData is null)
                return BadRequest();

            return Ok(confirmData);
        }

        [HttpPut]
        [Route("Confirm/{customerId}")]
        public async Task<IActionResult> PutConfirm(int customerId, [FromBody] ConfirmDto confirmDto)
        {
            if (customerId != confirmDto.CustomerId)
                return null;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hasPermission = await _clientService.CheckEditPermission(customerId);

            if (!hasPermission)
                return Unauthorized();

            var clientKycModelState = await _clientKycService.ValidateClientKyc(customerId);
            ModelState.Merge(clientKycModelState);

            if (ModelState.IsValid)
            {
                var responseDto = await _clientKycService.UpdateConfirmDto(customerId, confirmDto);

                return Ok(responseDto);
            }
            else
                return BadRequest(ModelState);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetClientKyc(int id)
        {
            var clientKyc = await _clientKycService.GetClientKyc(id);

            var hasPermission = await _clientService.CheckEditPermission(clientKyc.PersonalInfo.CustomerId??0);

            if (!hasPermission)
                return Unauthorized();

            return Ok(clientKyc);
        }
        [HttpGet]
        [Route("Validate/{id}")]
        public async Task<IActionResult> ValidateClientKyc(int id)
        {
            var clientKycModelState = await _clientKycService.ValidateClientKyc(id);
            ModelState.Merge(clientKycModelState);

            if (ModelState.IsValid)
                return Ok();
            else
                return BadRequest(ModelState);
        }
    }
}
