using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[Controller]")]
    public class ApprovalsGController : Controller
    {
        private readonly IApprovalsGServices _approvalsGServices;

        public ApprovalsGController(IApprovalsGServices approvalsGServices)
        {
            _approvalsGServices = approvalsGServices;
        }

        [HttpPost]
        [Route("UpdateUnApproved")]
        public async Task<IActionResult> UnApprovedData([FromBody] ApprovalsDto approvalsDtos)
        {
            var result = await _approvalsGServices.SaveApprovedData(approvalsDtos);
            if (ModelState.IsValid)
            {
                if (result == ModuleApprovalResults.InvalidUserApproval)
                    ModelState.AddModelError(nameof(ApprovalsDto), "User Has No Permission For Approval");
                else if (result == ModuleApprovalResults.AlreadyApproved)
                    ModelState.AddModelError(nameof(ApprovalsDto), "Already Approved!!");
                else if (result == ModuleApprovalResults.ApprovalPending)
                    ModelState.AddModelError(nameof(ApprovalsDto), "Cannot Approved! Approval Pending");
                else if (result == ModuleApprovalResults.ModuleNotRegisterd)
                    ModelState.AddModelError(nameof(ApprovalsDto), "Approval ModuleSetting Not Registered!");

                else if (result == ModuleApprovalResults.OK)
                    return Ok();
                else
                    return NoContent();
            }
            return BadRequest(ModelState);

        }

    }
}
