using Microsoft.AspNetCore.Mvc.ModelBinding;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class AppSettingsService : IAppSettingsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUpdateHistoryService<AppSettings> _updateHistory;
        public AppSettingsService(IUnitOfWork unitOfWork, IUpdateHistoryService<AppSettings> updateHistory)
        {
            this._unitOfWork = unitOfWork;
            _updateHistory = updateHistory;
        }
        public async Task<IEnumerable<AppSettingsDto>> GetAppSetting(AppSettingsDto appSettingDto)
        {
            var AppSetting = await _unitOfWork.AppSettingsRepository.SelectWhere(a => (a.Name == appSettingDto.Name || appSettingDto.Name == null) && (a.Value == appSettingDto.Value || appSettingDto.Value == null) && (a.GroupName == appSettingDto.GroupName || appSettingDto.GroupName == null));
            return AppSetting.Select(a => a.ToDto());
        }

        public async Task<List<AppSettingsDto>> SaveAppSetting(List<AppSettingsDto> appSettingsDto)
        {
            var entity = appSettingsDto.Select(a => a.ToEntity());
            await _unitOfWork.BeginTransactionAsync();
            try
            {

                foreach (var item in entity)
                {
                    var accountHeadModeState = await AppsettingInsertValidation(item.Name);
                    if (!accountHeadModeState.IsValid)
                    {
                        var error = accountHeadModeState.Select(x => x.Value.Errors)
                           .Where(y => y.Count > 0).FirstOrDefault();
                        throw new Exception(error.FirstOrDefault().ErrorMessage);
                    }
                    await _unitOfWork.AppSettingsRepository.Insert(item);
                    await _unitOfWork.SaveAsync();

                }
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
                
            }
            return (entity.Select(a => a.ToDto())).ToList();
        }

        public async Task<List<AppSettingsDto>> Update(List<AppSettingsDto> appSettingsDto)
        {
            var appsettingList = new List<AppSettingsDto>();
            foreach (var item in appSettingsDto)
            {
                var appSetting = (await _unitOfWork.AppSettingsRepository.SelectWhere(a => a.Name == item.Name)).FirstOrDefault();
                if (appSetting == null)
                    throw new ArgumentException("Key Not Found");
                var OldData = appSetting;
                appSetting.Name = item.Name;
                appSetting.GroupName = item.GroupName;
                _unitOfWork.AppSettingsRepository.Update(appSetting);
                await _unitOfWork.SaveAsync();
                var newData = appSetting;
                await _updateHistory.InsertUpdateHistory(EditDeleteHistoryModules.Appsettings, appSetting.Id, OldData, newData, null);
                await _unitOfWork.SaveAsync();
                var appsettingDtoNew = appSetting.ToDto();
                appsettingList.Add(appsettingDtoNew);
            }
            return appsettingList;
        }

        public async Task<ModelStateDictionary> AppsettingInsertValidation(string key)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var appSettings = (await _unitOfWork.AppSettingsRepository.SelectWhere(ah => ah.Name == key)).ToList();

            if (appSettings.Count > 0)
                modelState.AddModelError(nameof(AppSettings), "Key already exists.");
            return modelState;
        }
    }
}
