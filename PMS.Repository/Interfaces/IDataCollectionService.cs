using PMS.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Interfaces
{
  public interface IDataCollectionService
    {
        Task<AnnualIncomeDto> GetAnnualIncomeById(int? id);
        Task<IEnumerable<AnnualIncomeDto>> GetAnnualIncomes();
        Task<IEnumerable<BankBranchDto>> GetBankBranch();
        Task<BankBranchDto> GetBankBranch(int? id);
        Task<IEnumerable<BankBranchDto>> GetBankBranchList(int? bankId);
        Task<BankDto> GetBankById(int? id);
        Task<IEnumerable<BankDto>> GetBanks();
        Task<BusinessTypeDto> GetBusinessById(int? id);
        Task<IEnumerable<BusinessTypeDto>> GetBusinessTypes();
        Task<IEnumerable<CompanyBranchDto>> GetCompanyBranch(int? id);
        Task<DesignationDto> GetDesignationById(int? id);
        Task<IEnumerable<DesignationDto>> GetDesignations();
        Task<DistrictDto> GetDistrictById(int? id);
        Task<IEnumerable<DistrictDto>> GetDistricts();
        Task<OccupationTypeDto> GetOccupationTypeById(int? id);
        Task<IEnumerable<OccupationTypeDto>> GetOccupationTypes();
        Task<ProvinceDto> GetProvinceById(int? id);
        Task<IEnumerable<DistrictDto>> GetProvinceDistrictList(int id);
        Task<IEnumerable<ProvinceDto>> GetProvinces();
        Task<RelationshipDto> GetRelationshipById(int? id);
        Task<IEnumerable<RelationshipDto>> GetRelationships();
    }
}
