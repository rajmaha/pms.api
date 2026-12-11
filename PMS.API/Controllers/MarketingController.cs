using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO.Marketing;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketingController : ControllerBase
    {
        private readonly IMarketingService _marketingService;
        private readonly IPMSConfiguration _pmsConfiguration;

        public MarketingController(IMarketingService marketingService, IPMSConfiguration pmsConfiguration)
        {
            this._marketingService = marketingService;
            this._pmsConfiguration = pmsConfiguration;
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Post([FromBody]MarketingUserDto dto)
        {
            var user = await _marketingService.AddUserInfo(dto);

            //if (!string.IsNullOrEmpty(user.Token))
            //    HttpContext.Response.Headers.Add("Authorization", $"Bearer {user.Token}");

            var kycUrl = _pmsConfiguration.PMS_UI_BASE_URL + _pmsConfiguration.PMS_UI_KYC_URL + $"?mobile={dto.Mobile}&email={dto.Email}";

            return Redirect(kycUrl);
        }
    }
}
