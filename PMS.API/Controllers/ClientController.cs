using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PMS.API.PermissionBasedAuthorization;
using PMS.Entity.DTO;
using PMS.Entity.Infrastructure;
using PMS.Services.Interface;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]

    public class ClientController : Controller
    {
        private readonly IClientService _clientService;
        private readonly IEmailService _emailService;

        public ClientController(IClientService clientService, IEmailService emailService)
        {
            _clientService = clientService;
            _emailService = emailService;
        }

        [HttpGet]
        [Route("")]
        [Authorize]
        public async Task<IActionResult> Get(string name, string accountNo)
        {
            var clients = await _clientService.SearchClient(name, accountNo);

            return Ok(clients);
        }

        [HttpGet]
        [Route("List")]
        [AuthorizeAction(MenuName.CLIENT_MANAGEMENT, TaskName.READ)]
        public async Task<IActionResult> GetClientList(string name, string accountNo, string email, string mobileNumber, ClientType clientType, int pageSize, int pageNumber, bool? isApproved, int StatusId, bool? isRejected)
        {
            var clients = await _clientService.GetClientList(name, accountNo, email, mobileNumber, clientType, pageSize, pageNumber, isApproved, StatusId, isRejected);

            return Ok(clients);
        }

        [HttpGet]
        [Route("LoginUser/{applicationId}")]
        [AuthorizeAction(MenuName.CLIENT_DASHBOARD, TaskName.READ)]
        public async Task<IActionResult> GetClientList(int applicationId)
        {
            var clients = await _clientService.GetClient(applicationId);

            return Ok(clients);
        }


        [HttpPut]
        [Route("UpdateClientStatus")]
        [AuthorizeAction(MenuName.CLIENT_MANAGEMENT, TaskName.UPDATE)]
        public async Task<IActionResult> UpdateClientStatus([FromBody] IEnumerable<ClientApprovalDto> approvalDtos)
        {
            var updateClientStatusObj = await _clientService.UpdateClientStatus(approvalDtos);

            if (updateClientStatusObj == null)
            {
                return BadRequest();
            }
            return Ok();
        }

        [HttpPut]
        [Route("Approve")]
        [AuthorizeAction(MenuName.CLIENT_MANAGEMENT, TaskName.APPROVE)]
        public async Task<IActionResult> ApproveClient([FromBody] IEnumerable<int> clientIdList)
        {
            var clients = await _clientService.ApproveClient(clientIdList.ToList());

            if (clients == null)
            {
                return BadRequest();
            }

            var unapprovedClients = string.Join(',', clients.Where(c => !c.IsApproved).Select(c => c.AccountNo).ToList());

            if (unapprovedClients.Count() > 0)
            {
                ModelState.AddModelError("Invalid Clients", $"Following clients could not be approved: {unapprovedClients}");
                return BadRequest(ModelState);
            }

            return Ok();
        }

        [HttpDelete]
        [Route("{clientId}")]
        [AuthorizeAction(MenuName.CLIENT_MANAGEMENT, TaskName.DELETE)]
        public async Task<IActionResult> DeleteClient(int clientId, string deleteRemarks)
        {
            var brokerModelState = await _clientService.ValidateClientDelete(clientId);
            ModelState.Merge(brokerModelState);

            if (ModelState.IsValid)
            {
                var client = await _clientService.DeleteClient(clientId, deleteRemarks);
                return Ok(client);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet]
        [Route("search")]
        public async Task<IActionResult> GetClientBySearch(string name, int? limit)
        {
            var data = await _clientService.GetClientBySearch(name, limit);
            return Ok(data);
        }

    }

}
