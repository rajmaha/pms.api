using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Repository.Interfaces;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class DataCollectionService : IDataCollectionService
    {
        private IUnitOfWork _unitOfWork;
        private IDataCollectionMapping _dataCollectionMapping;
        public DataCollectionService(IUnitOfWork unitOfWork, IDataCollectionMapping dataCollectionMapping)
        {
            _unitOfWork = unitOfWork;
            _dataCollectionMapping = dataCollectionMapping;
        }

        public async Task<IEnumerable<AnnualIncomeDto>> GetAnnualIncomes()
        {
            var annualIncomeList = await _unitOfWork.AnnualIncomeRepository.SelectWhere(ai => ai.IsActive);
            return annualIncomeList.Select(a => _dataCollectionMapping.GetAnnualIncomeDto(a));
        }

        public async Task<AnnualIncomeDto> GetAnnualIncomeById(int? id)
        {
            var annualIncome = (await _unitOfWork.AnnualIncomeRepository.SelectWhere(ai => ai.AnnualIncomeId == id && ai.IsActive)).FirstOrDefault();
            return annualIncome is null ? null : _dataCollectionMapping.GetAnnualIncomeDto(annualIncome);
        }


        public async Task<IEnumerable<BankBranchDto>> GetBankBranch()
        {
            var bankBranchList = await _unitOfWork.BankBranchRepository.SelectWhere(bb => bb.IsActive);
            return bankBranchList.Select(bb => _dataCollectionMapping.GetBankBranchDto(bb));
        }
        public async Task<BankBranchDto> GetBankBranch(int? Id)
        {
            //from here we get bank id and find bank branch list..
            var bankBranch = (await _unitOfWork.BankBranchRepository.SelectWhere(b => b.Id == Id && b.IsActive)).FirstOrDefault();

            var bankBrankDto =  _dataCollectionMapping.GetBankBranchDto(bankBranch);
            return bankBranch is null ? null : bankBrankDto;
        }

        public async Task<IEnumerable<BankBranchDto>> GetBankBranchList(int? bankId)
        {
            //from here we get bank id and find bank branch list..
            var bankBranch = await _unitOfWork.BankBranchRepository.SelectWhere(b => b.BankId == bankId && b.IsActive);

            var bankBrankDto = bankBranch.Select(bb => _dataCollectionMapping.GetBankBranchDto(bb));
            return bankBranch is null ? null : bankBrankDto;
        }

        public async Task<IEnumerable<BankDto>> GetBanks()
        {
            var bankList = await _unitOfWork.BankRepository.SelectWhere(b => b.IsActive);
            return bankList.Select(b => _dataCollectionMapping.GetBankDto(b));
        }

        public async Task<BankDto> GetBankById(int? id)
        {
            var bank = (await _unitOfWork.BankRepository.SelectWhere(bid => bid.Id == id && bid.IsActive)).FirstOrDefault();
            return bank is null ? null : _dataCollectionMapping.GetBankDto(bank);
        }

        public async Task<IEnumerable<BusinessTypeDto>> GetBusinessTypes()
        {
            var businessTypeList = await _unitOfWork.BusinessTypeRepository.SelectWhere(bt => bt.IsActive);
            return businessTypeList.Select(b => _dataCollectionMapping.GetBusinessTypeDto(b));
        }

        public async Task<BusinessTypeDto> GetBusinessById(int? id)
        {
            var businessType = (await _unitOfWork.BusinessTypeRepository.SelectWhere(bt => bt.BusinessTypeId == id && bt.IsActive)).FirstOrDefault();
            return businessType is null ? null : _dataCollectionMapping.GetBusinessTypeDto(businessType);
        }

        public async Task<IEnumerable<DesignationDto>> GetDesignations()
        {
            var designationList = await _unitOfWork.OccupationDesignationRepository.SelectWhere(d => d.IsActive);
            return designationList.Select(d => _dataCollectionMapping.GetDesignationDto(d));
        }

        public async Task<DesignationDto> GetDesignationById(int? id)
        {
            var designation = (await _unitOfWork.OccupationDesignationRepository.SelectWhere(d => d.DesignationId == id && d.IsActive)).FirstOrDefault();
            if (designation == null)
            {
                return null;
            }
            return _dataCollectionMapping.GetDesignationDto(designation);
        }


        public async Task<IEnumerable<DistrictDto>> GetDistricts()
        {
            var districtList = await _unitOfWork.DistrictRepository.SelectWhereInclude(new string[] { nameof(District.Province) }, d => d.IsActive);
            return districtList.Select(d => _dataCollectionMapping.GetDistrictInfoDto(d));
        }

        public async Task<DistrictDto> GetDistrictById(int? id)
        {
            var district = (await _unitOfWork.DistrictRepository.SelectWhere(d => d.DistrictId == id && d.IsActive)).FirstOrDefault();
            return district is null ? null : _dataCollectionMapping.GetDistrictInfoDto(district);
        }

        public async Task<IEnumerable<OccupationTypeDto>> GetOccupationTypes()
        {
            var occupationTypeList = await _unitOfWork.OccupationTypeRepository.SelectWhere(o => o.IsActive);
            return occupationTypeList.Select(o => _dataCollectionMapping.GetOccupationTypeDto(o));
        }

        public async Task<OccupationTypeDto> GetOccupationTypeById(int? id)
        {
            var occupationType = (await _unitOfWork.OccupationTypeRepository.SelectWhere(o => o.OccupationTypeId == id && o.IsActive)).FirstOrDefault();
            return occupationType is null ? null : _dataCollectionMapping.GetOccupationTypeDto(occupationType);
        }

        public async Task<IEnumerable<ProvinceDto>> GetProvinces()
        {
            var provinceList = await _unitOfWork.ProvinceRepository.SelectWhereInclude(new string[] { nameof(Province.Districts) }, p => p.IsActive);
            return provinceList.Select(p => _dataCollectionMapping.GetProviceDto(p));
        }

        public async Task<ProvinceDto> GetProvinceById(int? id)
        {
            var province = (await _unitOfWork.ProvinceRepository.SelectWhere(p => p.ProvinceId == id && p.IsActive)).FirstOrDefault();
            return province is null ? null : _dataCollectionMapping.GetProviceDto(province);
        }

        public async Task<IEnumerable<RelationshipDto>> GetRelationships()
        {
            var relationList = await _unitOfWork.RelationshipRepository.SelectWhere(r => r.IsActive);
            return relationList.Select(r => _dataCollectionMapping.GetRelationshipDto(r));
        }

        public async Task<RelationshipDto> GetRelationshipById(int? id)
        {
            var relationship = (await _unitOfWork.RelationshipRepository.SelectWhere(r => r.RelationshipId == id && r.IsActive)).FirstOrDefault();
            return relationship is null ? null : _dataCollectionMapping.GetRelationshipDto(relationship);
        }

        public async Task<IEnumerable<DistrictDto>> GetProvinceDistrictList(int id)
        {
            var districtList = await _unitOfWork.DistrictRepository.SelectWhere(d => d.ProvinceId == id);

            return districtList.Select(d => _dataCollectionMapping.GetDistrictInfoDto(d));
        }

        public async Task<IEnumerable<CompanyBranchDto>> GetCompanyBranch(int? id)
        {
            if (id == null)
                return (await _unitOfWork.CompanyBranchRepository.GetAll()).Select(cb => cb.ToDto());

            return (await _unitOfWork.CompanyBranchRepository.SelectWhere(cb => cb.CompanyBranchId == id)).Select(cb => cb.ToDto());
        }

    }
}
