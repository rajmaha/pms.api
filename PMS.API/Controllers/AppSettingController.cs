using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using PMS.Data.Migrations;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/appsettings")]
    public class AppSettingController : Controller
    {
        private readonly IAppSettingsService _appSettingsService;
        public AppSettingController(IAppSettingsService appSettingsService)
        {
            _appSettingsService = appSettingsService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateAppSetting([FromBody] List<AppSettingsDto> appSettingsDto)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid Request");           
            var result = await _appSettingsService.SaveAppSetting(appSettingsDto);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAppSetting(AppSettingsDto appSettingsDto)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            var result = await _appSettingsService.GetAppSetting(appSettingsDto);
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAppSetting([FromBody] List<AppSettingsDto> appSettingsDtos)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            if (appSettingsDtos.Count == 0 || appSettingsDtos is null)
                return BadRequest("Invalid Request");

            var result = await _appSettingsService.Update(appSettingsDtos);
            return Ok(result);
        }
    }
}
