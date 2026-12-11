using PMS.Entity.DTO;
using PMS.Repository;
using PMS.Services.Interface;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.Services.Common
{
    public class PmsHelper : IPmsHelper
    {
        private readonly IAppSettingsService _appSettingsService;

        public PmsHelper(IAppSettingsService appSettingsService)
        {
            this._appSettingsService = appSettingsService;
        }
        public string GetRandomString(int length)
        {
            var random = new Random();
            const string allowedChars = "abcdefghijklmnopqrstuvwxyz0123456789";
            char[] chars = new char[length];
            var result = string.Empty;
            do
            {
                for (int i = 0; i < length; i++)
                {
                    chars[i] = allowedChars[random.Next(allowedChars.Length)];
                }
                result = new string(chars);
            } while (long.TryParse(result, out long x));   //Prevent username with all letters as numeric

            return result;
        }

        public async Task<DateTime> GetMarketOpenDate()
        {
            var appsettingDto = new AppSettingsDto()
            {
                Name = "MARKET_OPEN_TIME"
            };

            var appSettings = (await _appSettingsService.GetAppSetting(appsettingDto)).FirstOrDefault();
            var time = appSettings.Value;
            return DateTime.Parse($"{DateTime.Today.ToString("yyyy-MM-dd")} {time.Trim()}");
        }


        public async Task<DateTime> GetMarketCloseDate()
        {
            var appsettingDto = new AppSettingsDto()
            {
                Name = "MARKET_CLOSE_TIME"
            };
            var appSettings = (await _appSettingsService.GetAppSetting(appsettingDto)).FirstOrDefault();
            var time = appSettings.Value;
            return DateTime.Parse($"{DateTime.Today.ToString("yyyy-MM-dd")} {time.Trim()}");
        }
    }
}
