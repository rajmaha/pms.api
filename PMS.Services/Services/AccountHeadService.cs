using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions;
using PMS.Entity.DTO;
using PMS.Entity.DTO.APIResultDto;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Net.Http;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IAccountHeadService
    {
        Task<AccountHead> SaveAccountHead(AccountHeadDto accountHeadDto);
        Task<AccountHead> UpdateAccountHead(int id, AccountHeadDto accountHeadDto);
        Task<IEnumerable<AccountHeadDto>> GetAccountHeadAll();
        Task<IEnumerable<AccountHeadDto>> GetAccountHead(int accountTypeId);
        Task<bool> DeleteAccountHead(int id);
        Task<AccountHeadDto> GetAccountHeadById(int id);
        Task<ModelStateDictionary> ValidateAccountHead(string AccountCode);
        Task<AccountHeadDto> GetAccountHeadByPortfoloiId(int portfolioId);

    }
    public class AccountHeadService : IAccountHeadService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public AccountHeadService(IUnitOfWork unitOfWork, HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<AccountHead> SaveAccountHead(AccountHeadDto accountHeadDto)
        {
          
            accountHeadDto.IsActive = true;
            var accountHead = accountHeadDto.ToEntity();
            var accountType = await _unitOfWork.AccountTypeRepository.GetById(accountHeadDto.AccountTypeId);
            accountHeadDto.AccountTypeReferenceId = accountType.ReferenceAccountTypeId;
            accountHead.CreatedDate = DateTime.Now;
            var accounHeadApiDto = accountHeadDto.ToApiDto();
            try
            {
                var outerTransaction = _unitOfWork.CurrentTransaction;
                if (outerTransaction is null)
                    await _unitOfWork.BeginTransactionAsync();             
                var apiResult = await PostAccountHeadApi(accounHeadApiDto);
                accountHead.AccountCode = apiResult.d.accountCode;
                if (apiResult.d.msg != "success")
                {
                    await _unitOfWork.RollbackAsync();
                    throw new Exception(apiResult.d.result);
                }
                
                await _unitOfWork.AccountHeadRepository.Insert(accountHead);
               
                await _unitOfWork.SaveAsync();
                if (outerTransaction is null)
                    await _unitOfWork.CommitAsync();
                return accountHead;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<AccountHead> UpdateAccountHead(int id, AccountHeadDto accountHeadDto)
        {
            var AccountHead = await _unitOfWork.AccountHeadRepository.GetById(id);
            if (AccountHead == null)
                return null;
            AccountHead.Name = accountHeadDto.Name;
            AccountHead.AccountTypeId = accountHeadDto.AccountTypeId;
            _unitOfWork.AccountHeadRepository.Update(AccountHead);
            await _unitOfWork.SaveAsync();
            return AccountHead;
        }

        public async Task<IEnumerable<AccountHeadDto>> GetAccountHeadAll()
        {
            var AccountHead = await _unitOfWork.AccountHeadRepository.SelectWhere(a => a.IsActive == true);
            return AccountHead.Select(a => a.ToDto());
        }
        public async Task<IEnumerable<AccountHeadDto>> GetAccountHead(int accountTypeId)
        {
            var AccountHead = await _unitOfWork.AccountHeadRepository.SelectWhere(a => a.AccountTypeId == accountTypeId && a.IsActive == true);
            return AccountHead.Select(a => a.ToDto());
        }

        public async Task<AccountHeadDto> GetAccountHeadById(int id)
        {
            var AccountHead = await _unitOfWork.AccountHeadRepository.GetById(id);
            return AccountHead.ToDto();
        }
        public async Task<bool> DeleteAccountHead(int id)
        {
            var accountHead = await _unitOfWork.AccountHeadRepository.GetById(id);
            if (accountHead == null)
                return false;
            accountHead.IsActive = false;
            _unitOfWork.AccountHeadRepository.Update(accountHead);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<ModelStateDictionary> ValidateAccountHead(string AccountCode)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var accountHead = (await _unitOfWork.AccountHeadRepository.SelectWhere(ah => ah.AccountCode == AccountCode)).ToList();

            if (accountHead.Count > 0)
                modelState.AddModelError(nameof(AccountHead), "Account Code already exists. ");
            return modelState;
        }


        public async Task<AccountHeadResult> PostAccountHeadApi(AccountHeadApiDto accountHead)
        {
            var json = JsonConvert.SerializeObject(accountHead);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            string url = _configuration["Accounting.Api:AccountHeadUrl"];
            var responseMessage = await _httpClient.PostAsync(url, data);
            var result = await responseMessage.Content.ReadAsStringAsync();
            var jsonResult = JsonConvert.DeserializeObject<AccountHeadResult>(result);
            return jsonResult;
        }

        public async Task<AccountHeadDto> GetAccountHeadByPortfoloiId(int portfolioId)
        {
            var AccountHead = (await _unitOfWork.AccountHeadRepository.SelectWhere(ah=>ah.PortfolioAccountId==portfolioId)).FirstOrDefault();
            return AccountHead.ToDto();
        }
    }
}
