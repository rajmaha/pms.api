using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using PMS.Entity.DTO;
using PMS.Entity.DTO.APIResultDto;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IAccountTypeService
    {
        Task<AccountType> SaveAccountType(AccountTypeDto accountTypeDto);
        Task<IEnumerable<AccountTypeDto>> GetAccountTypeAll();
        Task<IEnumerable<AccountTypeDto>> GetAccountType(int accountTypeId);
        Task<AccountType> UpdateAccountType(int id, AccountTypeDto accountTypeDto);
        Task<bool> DeleteAccountType(int id);
        Task<bool> ChildAccountTypeExist(int id);
        Task<bool> AccountHeadExist(int accountTypeId);
    }
    public class AccountTypeServices : IAccountTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAccountHeadService _accountHeadService;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public AccountTypeServices(IUnitOfWork unitOfWork, IAccountHeadService accountHeadService, HttpClient httpClient, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _accountHeadService = accountHeadService;
            _httpClient = httpClient;
            _configuration = configuration;

        }
        public async Task<AccountType> SaveAccountType(AccountTypeDto accountTypeDto)
        {
            var accountType = accountTypeDto.ToEntity();
            try
            {
                var outerTransaction = _unitOfWork.CurrentTransaction;
                if (outerTransaction is null)
                    await _unitOfWork.BeginTransactionAsync();
                accountType.CreatedDate = DateTime.Now;
                accountType.IsActive = true;
                accountType.SystemAccount = true;
                var PostAccountType = accountType.ToApiDto();
                var apiData=await PostAccountTypeApi(PostAccountType);
                accountType.ReferenceAccountTypeId = apiData.d.accountID;
                if (apiData.d.msg != "success")
                {
                    await _unitOfWork.RollbackAsync();
                    throw new Exception(apiData.d.result);
                }
                await _unitOfWork.AccountTypeRepository.Insert(accountType);
               
                await _unitOfWork.SaveAsync();
                if (outerTransaction is null)
                    await _unitOfWork.CommitAsync();
                return accountType;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<IEnumerable<AccountTypeDto>> GetAccountTypeAll()
        {
            var accountTypeList = (await _unitOfWork.AccountTypeRepository.SelectWhere(a => a.IsActive == true)).Select(a => a.ToDto());
            return accountTypeList;
        }

        public async Task<IEnumerable<AccountTypeDto>> GetAccountType(int accountTypeId)
        {
            var accountTypeList = (await _unitOfWork.AccountTypeRepository.SelectWhere(a => a.ParentAccountTypeId == accountTypeId && a.IsActive == true)).Select(a => a.ToDto());
            return accountTypeList;
        }

        public async Task<AccountType> UpdateAccountType(int id, AccountTypeDto accountTypeDto)
        {
            var accountType = await _unitOfWork.AccountTypeRepository.GetById(id);
            if (accountType == null)
                return null;
            accountType.Name = accountTypeDto.Name;
            accountType.ParentAccountTypeId = accountTypeDto.ParentAccountTypeId;
            _unitOfWork.AccountTypeRepository.Update(accountType);
            await _unitOfWork.SaveAsync();
            return accountType;
        }

        public async Task<bool> DeleteAccountType(int id)
        {
            var AccountType = await _unitOfWork.AccountTypeRepository.GetById(id);
            if (AccountType == null)
                return false;
            AccountType.IsActive = false;
            _unitOfWork.AccountTypeRepository.Update(AccountType);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<bool> ChildAccountTypeExist(int accountTypeId)
        {
            var ChildAccount = await GetAccountType(accountTypeId);
            if (ChildAccount.Count() > 0)
                return true;
            return false;

        }

        public async Task<bool> AccountHeadExist(int accountTypeId)
        {
            var AccountHead = await _accountHeadService.GetAccountHead(accountTypeId);
            if (AccountHead.Count() > 0)
                return true;
            return false;

        }


        public async Task<AccountTypeResult> PostAccountTypeApi(AccountTypeApiDto accountTypeApi)
        {
            var json = JsonConvert.SerializeObject(accountTypeApi);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            string url = _configuration["Accounting.Api:AccountTypeUrl"];
            var responseMessage = await _httpClient.PostAsync(url, data);
            var result = await responseMessage.Content.ReadAsStringAsync();
            var jsonResult = JsonConvert.DeserializeObject<AccountTypeResult>(result);
            return jsonResult;
        }

    }
}
