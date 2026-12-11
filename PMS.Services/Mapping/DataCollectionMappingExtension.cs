using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class DataCollectionMappingExtension
    {
        public static CompanyBranchDto ToDto(this CompanyBranch entity)
        {
            if (entity == null)
                return null;

            return new CompanyBranchDto
            {
                CompanyBranchId = entity.CompanyBranchId,
                CompanyBranchName = entity.CompanyBranchName
            };
        }

        public static CompanyBranch ToEntity(this CompanyBranchDto dto)
        {
            if (dto == null)
                return null;

            return new CompanyBranch
            {
                CompanyBranchId = dto.CompanyBranchId,
                CompanyBranchName = dto.CompanyBranchName
            };
        }

        public static BankDto ToDto(this Bank bank)
        {
            if (bank is null)
            {
                return null;
            }

            return new BankDto
            {
                Id = bank.Id,
                BankName = bank.BankName,
                BankCode = bank.BankCode,
                BankClass = bank.BankClass,
                Branches = bank.Branches?.Select(x => x.ToDto())
            };
        }

        public static Bank ToEntity(this BankDto bankDto)
        {
            if (bankDto == null)
                return null;
            return new Bank
            {
                BankName = bankDto.BankName,
                BankCode = bankDto.BankCode,
                Id = bankDto.Id,
                BankClass=bankDto.BankClass,
                Branches = bankDto.Branches?.Select(x => x.ToEntity()).ToList()
            };
        }
        public static RelationshipDto ToDto(this Relationship relationship)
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

        public static Relationship ToEntity(RelationshipDto relationshipDto)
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

        public static DistrictDto ToDto(this District district)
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

        public static District ToEntity(this DistrictDto districtDto)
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


        public static DesignationDto ToDto(this OccupationDesignation occupationDesignation)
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


        public static OccupationDesignation ToEntity(this DesignationDto occupationTypeDto)
        {
            if (occupationTypeDto is null)
                return null;

            var occupationDesignation = new OccupationDesignation
            {
                DesignationId = occupationTypeDto.DesignationId,
                DesignationName = occupationTypeDto.DesignationName,
            };
            return occupationDesignation;
        }


        public static OccupationTypeDto ToDto(this OccupationType occupationType)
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

        public static OccupationType ToEntity(this OccupationTypeDto occupationTypeDto)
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

        public static BusinessTypeDto ToDto(this BusinessType businessType)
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

        public static BusinessType ToEntity(this BusinessTypeDto businessTypeDto)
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


        public static AnnualIncomeDto ToDto(this AnnualIncome annualIncome)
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

        public static AnnualIncome ToEntity(this AnnualIncomeDto annualIncomeDto)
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


        public static BankBranchDto ToDto(this BankBranch bankBranch)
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
        public static BankBranch ToEntity(this BankBranchDto bankBranchDto)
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

        public static ProvinceDto ToDto(this Province province)
        {
            if (province is null)
                return null;

            var provinceInfo = new ProvinceDto
            {
                ProvinceId = province.ProvinceId,
                ProvinceName = province.ProvinceName,
                Districts = (province.Districts is null) ? null : province.Districts.Select(d => d.ToDto()).ToList()
            };
            return provinceInfo;

        }

        public static Province ToEntity(this ProvinceDto provinceDto)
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
    }
}
