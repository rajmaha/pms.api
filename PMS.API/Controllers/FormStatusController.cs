using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class FormStatusController : Controller
    {
        private IFormStatusService _formatStatusService;

        public FormStatusController(IFormStatusService formatStatusService)
        {
            _formatStatusService = formatStatusService;
        }

        [HttpGet]
        [Route("{formGroup}")]
        public async Task<IActionResult> GetFormStatus(string formGroup)
        {
            var formStatusListDto = await _formatStatusService.GetAllFormStatusData(formGroup);
            return Ok(formStatusListDto);
        }

    /*    [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostFormStatus(FormStatusDto formStatusDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var FormStatusListDto = await _formatStatusService.SaveFormStatus(formStatusDto);

            return Ok(FormStatusListDto);
        }*/
    }
}
