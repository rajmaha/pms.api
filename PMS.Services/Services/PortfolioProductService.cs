using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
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
    public interface IPortfolioProductService
    {
        Task<PortfolioProductDto> SavePortfolioProduct(PortfolioProductDto portfolioProductDto);
        Task<IEnumerable<PortfolioProductDto>> GetAllPortfolioProduct();
        Task<PortfolioProductDto> GetPortfolioProduct(int id);
        Task<PortfolioProductDto> UpdatePortfolioProduct(int id, PortfolioProductDto portfolioProductDto);
        Task<bool> DeletePortfolioProduct(int id, string deleteRemarks);
        Task<ModelStateDictionary> ValidatePortfolioProductDelete(int id);
    }

    public class PortfolioProductService : IPortfolioProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private IPortfolioProductMapping _portfolioProductMapping;
        private readonly IUpdateHistoryService<PortfolioProduct> _updateHistoryService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IAccountTypeService _accountTypeService;
        private readonly IConfiguration _configuration;

        public PortfolioProductService(IUnitOfWork unitOfWork, IPortfolioProductMapping portfolioProductMapping, IUpdateHistoryService<PortfolioProduct> updateHistoryService, IAccountTypeService accountTypeService, IDeleteHistoryService deleteHistoryService, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _portfolioProductMapping = portfolioProductMapping;
            _updateHistoryService = updateHistoryService;
            _deleteHistoryService = deleteHistoryService;
            _configuration = configuration;
            _accountTypeService = accountTypeService;
        }

        public async Task<PortfolioProductDto> GetPortfolioProduct(int id)
        {
            // var portfolioProduct = await _unitOfWork.PortfolioProductRepository.GetById(id);
            var portfolioProduct = (await _unitOfWork.PortfolioProductRepository.SelectWhere(x => x.Id == id && x.IsActive == true)).SingleOrDefault();
            if (portfolioProduct == null)
                return null;


            return _portfolioProductMapping.GetPortfiloProductDto(portfolioProduct);
        }

        public async Task<IEnumerable<PortfolioProductDto>> GetAllPortfolioProduct()
        {
            // var portfolioProductList = await _unitOfWork.PortfolioProductRepository.GetAll();
            var portfolioProductList = await _unitOfWork.PortfolioProductRepository.SelectWhere(x => x.IsActive == true);

            if (portfolioProductList == null)
                return null;

            var portfolioProductDtoList = portfolioProductList.Select(p => _portfolioProductMapping.GetPortfiloProductDto(p));
            return portfolioProductDtoList;
        }

        public async Task<PortfolioProductDto> SavePortfolioProduct(PortfolioProductDto portfolioProductDto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                portfolioProductDto.AccountTypeDto = new AccountTypeDto();
                portfolioProductDto.AccountTypeDto.Name = portfolioProductDto.ProductName;
                portfolioProductDto.AccountTypeDto.ParentAccountTypeId = int.Parse(_configuration["AccountTypeId:PayableAccount"]);
                var portfolioProduct = _portfolioProductMapping.GetPortfiloProduct(portfolioProductDto);
                var AccountType = await _accountTypeService.SaveAccountType(portfolioProductDto.AccountTypeDto);
                portfolioProduct.CreatedDate = DateTime.Now;
                portfolioProduct.AccountTypeId = AccountType.Id;
                await _unitOfWork.PortfolioProductRepository.Insert(portfolioProduct);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return _portfolioProductMapping.GetPortfiloProductDto(portfolioProduct);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<PortfolioProductDto> UpdatePortfolioProduct(int id, PortfolioProductDto portfolioProductDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var portfolioProduct = await _unitOfWork.PortfolioProductRepository.GetById(id);
                if (portfolioProduct == null)
                    return null;

                var OldData = portfolioProduct;

                portfolioProduct.Id = portfolioProductDto.Id;
                portfolioProduct.Bond = portfolioProductDto.Bond;
                portfolioProduct.Cash = portfolioProductDto.Cash;
                portfolioProduct.FixedDeposit = portfolioProductDto.FixedDeposit;
                portfolioProduct.HurdleRate = portfolioProductDto.HurdleRate;
                portfolioProduct.MinimunInvestmentAmount = portfolioProductDto.MinimunInvestmentAmount;
                portfolioProduct.MinimunInvestmentMonth = portfolioProductDto.MinimunInvestmentMonth;
                portfolioProduct.ProductAlias = portfolioProductDto.ProductAlias;
                portfolioProduct.ProductName = portfolioProductDto.ProductName;
                portfolioProduct.Stock = portfolioProductDto.Stock;
                portfolioProduct.Tbills = portfolioProductDto.Tbills;
                portfolioProduct.Discretionary = portfolioProductDto.Discretionary;

                portfolioProduct.ChangedDate = DateTime.Now;

                _unitOfWork.PortfolioProductRepository.Update(portfolioProduct);


                var NewData = portfolioProduct;

                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.PortfolioProduct, id, OldData, NewData, null);

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return _portfolioProductMapping.GetPortfiloProductDto(portfolioProduct);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }

        public async Task<bool> DeletePortfolioProduct(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var portfolioproduct = await _unitOfWork.PortfolioProductRepository.GetById(id);
                if (portfolioproduct is null)
                    return false;

                portfolioproduct.IsActive = false;
                _unitOfWork.PortfolioProductRepository.Update(portfolioproduct);
                //insert delete history
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.PortfolioProduct, id, deleteRemarks);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }

        public async Task<ModelStateDictionary> ValidatePortfolioProductDelete(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[]
            {
                nameof(PortfolioProduct.PortfolioAccounts),
                nameof(PortfolioProduct.ChargePortfolioProducts)
            };
            var data = (await _unitOfWork.PortfolioProductRepository.SelectWhereInclude(includes, x => x.Id == id)).FirstOrDefault();
            if (data.PortfolioAccounts.Count(x=>x.IsActive)>0 || data.ChargePortfolioProducts.Count(x=>x.IsActive)> 0)
            {
                List<string> ErrorMessage = new List<string>();
                if (data.PortfolioAccounts != null)
                    ErrorMessage.Add("PortfolioAccounts");
                if (data.ChargePortfolioProducts.Count > 0)
                    ErrorMessage.Add("ChargeRate");
                modelState.AddModelError(nameof(PortfolioProduct), string.Concat("Cannot Delete PortfolioProduct! Exists in ", string.Join(",", ErrorMessage)));
            }
            return modelState;
        }

    }
}
