using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PMS.Entity.DTO;
using PMS.Entity.DTO.APIResultDto;
using PMS.Repository;
using PMS.Services.Common;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class AccountingApplicationService : IAccountingApplicationService
    {
        private readonly HttpClient _httpClient;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public AccountingApplicationService(HttpClient httpClient, IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            this._httpClient = httpClient;
            this._unitOfWork = unitOfWork;
            this._configuration = configuration;
        }

        public async Task<int> CreateUser(UserApiDto dto)
        {
            var apiData = await PostUserApi(dto);
            if (apiData.d.msgType != "success")
            {
                throw new UserNameOrEmailAlreadyExist(apiData.d.msg);
            }

            return apiData.d.UserID;
        }

        public async Task<UserApiResult> PostUserApi(UserApiDto userApiDto)
        {
            var json = JsonConvert.SerializeObject(userApiDto);
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            string url = string.Concat(_configuration["Account.Api:BaseUrl"], _configuration["Account.Api:api"]);
            var responseMessage = await _httpClient.PostAsync(url, data);
            var result = await responseMessage.Content.ReadAsStringAsync();
            var jsonResult = JsonConvert.DeserializeObject<UserApiResult>(result);
            return jsonResult;
        }
    }
}
