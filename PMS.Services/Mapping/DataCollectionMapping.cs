using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;



namespace PMS.Services.Mapping
{
    public interface IDataCollectionMapping
    {
        AnnualIncomeDto GetAnnualIncomeDto(AnnualIncome annualIncome);
        AnnualIncome GetAnnualIncomeModel(AnnualIncomeDto annualIncomeDto);
        BankBranchDto GetBankBranchDto(BankBranch bankBranch);
        BankBranch GetBankBranchModel(BankBranchDto bankBranchDto);
        BankDto GetBankDto(Bank bank);
        Bank GetBankModel(BankDto bankDto);
        BranchDto GetBranchDto(Branch branch);
        Branch GetBranchModel(BranchDto branchDto);
        BusinessTypeDto GetBusinessTypeDto(BusinessType businessType);
        BusinessType GetBusinessTypeModel(BusinessTypeDto businessTypeDto);
        DesignationDto GetDesignationDto(OccupationDesignation occupationDesignation);
        DistrictDto GetDistrictInfoDto(District district);
        District GetDistrictModel(DistrictDto districtDto);
        OccupationDesignation GetOccupationDesignationModel(OccupationTypeDto occupationTypeDto);
        OccupationTypeDto GetOccupationTypeDto(OccupationType occupationType);
        OccupationType GetOccupationTypeModel(OccupationTypeDto occupationTypeDto);
        ProvinceDto GetProviceDto(Province province);
        Province GetProvinceModel(ProvinceDto provinceDto);
        RelationshipDto GetRelationshipDto(Relationship relationship);
        Relationship GetRelationshipModel(RelationshipDto relationshipDto);
    }

    public class DataCollectionMapping : IDataCollectionMapping
    {
        public DistrictDto GetDistrictInfoDto(District district)
        {
            if (district is null)
                return null;

            var districtInfo = new DistrictDto
            {
                DistrictId = district.DistrictId,
                DistrictName = district.DistrictName,
                DistrictCode = district.DistrictCode,
                ProvinceId = district.ProvinceId ?? 0
            };
            return districtInfo;
        }

        public District GetDistrictModel(DistrictDto districtDto)
        {
            if (districtDto is null)
                return null;

            var district = new District
            {
                DistrictId = districtDto.DistrictId,
                DistrictName = districtDto.DistrictName,
                DistrictCode = districtDto.DistrictCode,
                ProvinceId = districtDto.ProvinceId
            };
            return district;
        }

        public RelationshipDto GetRelationshipDto(Relationship relationship)
        {
            if (relationship is null)
                return null;

            var relationshipInfo = new RelationshipDto
            {
                RelationshipId = relationship.RelationshipId,
                RelationshipName = relationship.RelationshipName,
            };
            return relationshipInfo;
        }

        public Relationship GetRelationshipModel(RelationshipDto relationshipDto)
        {
            if (relationshipDto is null)
                return null;

            var relationship = new Relationship
            {
                RelationshipId = relationshipDto.RelationshipId,
                RelationshipName = relationshipDto.RelationshipName
            };
            return relationship;
        }

        public ProvinceDto GetProviceDto(Province province)
        {
            if (province is null)
                return null;

            var provinceInfo = new ProvinceDto
            {
                ProvinceId = province.ProvinceId,
                ProvinceName = province.ProvinceName,
                Districts = (province.Districts is null) ? null : province.Districts.Select(d => GetDistrictInfoDto(d)).ToList()
            };
            return provinceInfo;

        }

        public Province GetProvinceModel(ProvinceDto provinceDto)
        {
            if (provinceDto is null)
                return null;

            var province = new Province
            {
                ProvinceId = provinceDto.ProvinceId,
                ProvinceName = provinceDto.ProvinceName,
            };
            return province;
        }

        public BankDto GetBankDto(Bank bank)
        {
            if (bank is null)
                return null;
            var bankInfo = new BankDto
            {
                Id = bank.Id,
                BankName = bank.BankName,
                BankCode = bank.BankCode,
            };
            return bankInfo;
        }


        public Bank GetBankModel(BankDto bankDto)
        {
            if (bankDto is null)
                return null;

            var bank = new Bank
            {
                Id = bankDto.Id,
                BankName = bankDto.BankName,
                BankCode = bankDto.BankCode,
            };
            return bank;
        }

        public BankBranchDto GetBankBranchDto(BankBranch bankBranch)
        {
            if (bankBranch is null)
                return null;

            var bankBranchDtoInfo = new BankBranchDto
            {
                Id = bankBranch.Id,
                BranchName = bankBranch.BranchName,
                BranchCode = bankBranch.BranchCode,
                BankId = bankBranch.BankId,
            };
            return bankBranchDtoInfo;
        }

        public BankBranch GetBankBranchModel(BankBranchDto bankBranchDto)
        {
            if (bankBranchDto is null)
                return null;

            var bankBranch = new BankBranch
            {
                Id = bankBranchDto.Id,
                BranchName = bankBranchDto.BranchName,
                BranchCode = bankBranchDto.BranchCode,
                BankId = bankBranchDto.BankId,

            };
            return bankBranch;
        }


        public OccupationTypeDto GetOccupationTypeDto(OccupationType occupationType)
        {
            if (occupationType is null)
                return null;

            var occupationTypeInfo = new OccupationTypeDto
            {
                OccupationTypeId = occupationType.OccupationTypeId,
                OccupationTypeName = occupationType.OccupationTypeName,
                BOOccupationCode = occupationType.BOOccupationCode,
            };
            return occupationTypeInfo;
        }

        public OccupationType GetOccupationTypeModel(OccupationTypeDto occupationTypeDto)
        {
            if (occupationTypeDto is null)
                return null;

            var occupationType = new OccupationType
            {
                OccupationTypeId = occupationTypeDto.OccupationTypeId,
                OccupationTypeName = occupationTypeDto.OccupationTypeName,
                BOOccupationCode = occupationTypeDto.BOOccupationCode,
            };
            return occupationType;
        }

        public BusinessTypeDto GetBusinessTypeDto(BusinessType businessType)
        {
            if (businessType is null)
                return null;

            var businessTypeDtoInfo = new BusinessTypeDto
            {
                BusinessTypeId = businessType.BusinessTypeId,
                BusinessTypeName = businessType.BusinessTypeName,
            };
            return businessTypeDtoInfo;
        }

        public BusinessType GetBusinessTypeModel(BusinessTypeDto businessTypeDto)
        {
            if (businessTypeDto is null)
                return null;
            var businessType = new BusinessType
            {
                BusinessTypeId = businessTypeDto.BusinessTypeId,
                BusinessTypeName = businessTypeDto.BusinessTypeName,

            };
            return businessType;
        }

        public DesignationDto GetDesignationDto(OccupationDesignation occupationDesignation)
        {
            if (occupationDesignation is null)
                return null;

            var designationDtoInfo = new DesignationDto
            {
                DesignationId = occupationDesignation.DesignationId,
                DesignationName = occupationDesignation.DesignationName,
            };
            return designationDtoInfo;
        }


        public OccupationDesignation GetOccupationDesignationModel(OccupationTypeDto occupationTypeDto)
        {
            if (occupationTypeDto is null)
                return null;

            var occupationDesignation = new OccupationDesignation
            {
                DesignationId = occupationTypeDto.OccupationTypeId,
                DesignationName = occupationTypeDto.OccupationTypeName,
            };
            return occupationDesignation;
        }


        public AnnualIncomeDto GetAnnualIncomeDto(AnnualIncome annualIncome)
        {
            if (annualIncome is null)
                return null;

            var annualIncomeDtoInfo = new AnnualIncomeDto
            {
                AnnualIncomeId = annualIncome.AnnualIncomeId,
                AnnualIncomeCategory = annualIncome.AnnualIncomeCategory,
                IncomeCode = annualIncome.IncomeCode,
            };
            return annualIncomeDtoInfo;
        }

        public AnnualIncome GetAnnualIncomeModel(AnnualIncomeDto annualIncomeDto)
        {
            if (annualIncomeDto is null)
                return null;

            var annualIncome = new AnnualIncome
            {
                AnnualIncomeId = annualIncomeDto.AnnualIncomeId,
                AnnualIncomeCategory = annualIncomeDto.AnnualIncomeCategory,
                IncomeCode = annualIncomeDto.IncomeCode,
            };
            return annualIncome;
        }


        public BranchDto GetBranchDto(Branch branch)
        {
            if (branch is null)
                return null;

            var branchaDtoInfo = new BranchDto
            {
                Id = branch.Id,
                BranchName = branch.BranchName,
                IsActive = branch.IsActive,
            };
            return branchaDtoInfo;
        }

        public Branch GetBranchModel(BranchDto branchDto)
        {
            if (branchDto is null)
                return null;

            var branch = new Branch
            {
                Id = branchDto.Id,
                BranchName = branchDto.BranchName,
                IsActive = branchDto.IsActive,

            };
            return branch;
        }
    }
}
