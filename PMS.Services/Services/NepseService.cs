using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class NepseService : INepseService
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IPmsHelper _pmsHelper;

        public string BaseUrl 
        { 
            get
            {
                return _configuration["Merolagani.Api:BaseUrl"];
            }
        }

        public NepseService(IConfiguration configuration, 
            IHttpClientFactory httpClient,
            IPmsHelper pmsHelper)
        {
            this._configuration = configuration;
            this._httpClientFactory = httpClient;
            this._pmsHelper = pmsHelper;
        }
        public async Task<string> GetCompanyDetails(DateTime date, string symbol)
        {
            var todaysSharePrice = _configuration["Merolagani.Api:StockLastTradePrice"];
            string api = BaseUrl + todaysSharePrice;
            api = string.Format(api, symbol, date);

            var data = new FormUrlEncodedContent(new Dictionary<string, string>() 
            {
                { "StockSymbol", symbol},
                //if time is before market open time, then return previous date
                { "SearchDate", date.Date.ToString("MM/dd/yyyy")}
            });

            var client = _httpClientFactory.CreateClient();

            using var httpResponse = await client.PostAsync(api, data);

            httpResponse.EnsureSuccessStatusCode();

            var response = await httpResponse.Content.ReadAsStringAsync();

            return response;

        }
    }
}
