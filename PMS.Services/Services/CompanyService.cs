using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface ICompanyService
    {
        public Task<bool> DeleteCompany(int cId, string deleteRemarks);
        Task<IEnumerable<CompanyDto>> GetCompanyAll();
        public Task<CompanyDto> GetCompanyInfo(int cId);
        public Task<CompanyDto> SaveCompany(CompanyDto companyDto);
        public Task<CompanyDto> UpdateCompanyInfo(int id, CompanyDto companyDto);
        public Task<ModelStateDictionary> ValidateDeleteCompany(int id);
        public Task<IEnumerable<CompanyDto>> GetCompanybySearch(string name, int? limit);
    }

    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IUpdateHistoryService<Company> _updateHistoryService;

        public CompanyService(IUnitOfWork unitOfWork, IDeleteHistoryService deleteHistoryService, IUpdateHistoryService<Company> updateHistoryService)
        {
            _unitOfWork = unitOfWork;
            _deleteHistoryService = deleteHistoryService;
            _updateHistoryService = updateHistoryService;
        }


        //Get Company by id....
        public async Task<CompanyDto> GetCompanyInfo(int id)
        {
            var company = (await _unitOfWork.CompanyRepository.SelectWhereInclude(new string[] { nameof(Company.Sector) }, c => c.Id == id && c.IsActive == true)).FirstOrDefault();
            if (company == null)
            {
                return null;
            }
            return company.ToDto();
        }


        //Get Company All....
        public async Task<IEnumerable<CompanyDto>> GetCompanyAll()
        {
            // var companyList = await _unitOfWork.CompanyRepository.GetAll();
            var companyList = await _unitOfWork.CompanyRepository.SelectWhere(x => x.IsActive == true);
            if (companyList is null)
                return null;

            return companyList.Select(c => c.ToDto());
        }

        //post
        public async Task<CompanyDto> SaveCompany(CompanyDto companyDto)
        {
            var company = companyDto.ToEntity();
            company.CreatedDate = DateTime.Now;
            await _unitOfWork.CompanyRepository.Insert(company);
            await _unitOfWork.SaveAsync();
            return company.ToDto();
        }

        //Update Company....
        public async Task<CompanyDto> UpdateCompanyInfo(int id, CompanyDto companyDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var company = await _unitOfWork.CompanyRepository.GetById(id);
                if (company == null)
                    return null;
                var OldData = company;
                company.StockSymbol = companyDto.StockSymbol;
                company.Name = companyDto.Name;
                company.SectorId = companyDto.SectorId;
                var NewData = company;
                _unitOfWork.CompanyRepository.Update(company);
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.Company, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return company.ToDto();

            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }


        //Delete....
        public async Task<bool> DeleteCompany(int cId, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var company = await _unitOfWork.CompanyRepository.GetById(cId);
                if (company == null)
                    return false;
                company.IsActive = false;
                _unitOfWork.CompanyRepository.Update(company);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.Company, cId, deleteRemarks);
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

        public async Task<ModelStateDictionary> ValidateDeleteCompany(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[]
           {
                nameof(Company.Announcements),
                nameof(Company.PortfolioAccountCompanies),
                nameof(Company.DealerOrders),
            };
            var company = (await _unitOfWork.CompanyRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();
            if (company.Announcements.Count > 0 || company.PortfolioAccountCompanies.Count > 0 || company.DealerOrders.Count > 0)
            {
                List<string> ErrorMessage = new List<string>();
                if (company.Announcements.Count > 0)
                    ErrorMessage.Add("Announcements");
                if (company.PortfolioAccountCompanies.Count > 0)
                    ErrorMessage.Add("PortfolioAccountCompanies");
                if (company.DealerOrders.Count > 0)
                    ErrorMessage.Add("DealerOrders");
                modelState.AddModelError(nameof(Company), string.Concat("Cannot Delete Company! Exists in ",string.Join(",",ErrorMessage)));
            }
            return modelState;
        }
        public async Task<IEnumerable<CompanyDto>> GetCompanybySearch(string name, int? limit)
        {
            var data = (await _unitOfWork.CompanyRepository.SelectWhere(x => EF.Functions.Like(x.Name, $"%{name}%")  
                                                                        || EF.Functions.Like(x.StockSymbol, $"%{name}%") 
                                                                        && x.IsActive)).Take(limit??50);
            return data.Select(x => x.ToDto());
        }
    }
}
