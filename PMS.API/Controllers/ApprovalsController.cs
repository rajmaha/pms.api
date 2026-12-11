using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Infrastructure;
using PMS.Repository.Interfaces;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[Controller]")]
    public class ApprovalsController : Controller
    {
        private IApprovalsService<ApprovalsDto> _approvalsService;
        private IApprovalsService<ClientDto> _clientDto;
        private IApprovalsService<TransactionTypeDto> _transactiontypeDto;
        private IApprovalsService<PortfolioAccountDTO> _portfolioAccountDto;


        public ApprovalsController(IApprovalsService<ApprovalsDto> approvalsService,
            IApprovalsService<ClientDto> clientDto,
            IApprovalsService<TransactionTypeDto> transactiontypeDto,
            IApprovalsService<PortfolioAccountDTO> portfolioAccountDto)
        {
            _approvalsService = approvalsService;
            _clientDto = clientDto;
            _transactiontypeDto = transactiontypeDto;
            _portfolioAccountDto = portfolioAccountDto;

        }

        [HttpPost]
        [Route("UpdateUnApproved")]
        public async Task<IActionResult> UnApprovedDta([FromBody] ApprovalsDto approvalsDtos)
        {
            var result = await _approvalsService.SaveApprovedData(approvalsDtos);
            return Ok(result);
        }
        [HttpGet]
        [Route("UnApproved")]
        public async Task<IActionResult> UnApprovedList(int ModuleId, int UserId)
        {
            dynamic result = null;
            if (ModuleId == (int)ModuleName.ClientKyc)
            {
                result = await _clientDto.GetUnApprovedList(UserId, ModuleId);
            }
            if (ModuleId == (int)ModuleName.PortfolioAccount)
            {
                result = await _transactiontypeDto.GetUnApprovedList(UserId, ModuleId);
            }
            return Ok(result);
        }
    }

}
