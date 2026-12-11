using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
   public static class AccountTypeMappingExtension
    {
        public static AccountTypeDto ToDto(this AccountType accountType)
        {
            if (accountType == null)
                return null;

            return new AccountTypeDto
            {
                Id = accountType.Id,
                Name = accountType.Name,
                ParentAccountTypeId = accountType.ParentAccountTypeId,
                NodeLevel = accountType.NodeLevel,
                SystemAccount = accountType.SystemAccount,
                ReferenceAccountTypeId = accountType.ReferenceAccountTypeId,

            };
        }

        public static AccountType ToEntity(this AccountTypeDto accountTypedto)
        {
            if (accountTypedto == null)
                return null;

            return new AccountType
            {
                Id = accountTypedto.Id,
                Name = accountTypedto.Name,
                ParentAccountTypeId = accountTypedto.ParentAccountTypeId,
                NodeLevel = accountTypedto.NodeLevel,
                SystemAccount = accountTypedto.SystemAccount,
                ReferenceAccountTypeId=accountTypedto.ReferenceAccountTypeId
            };
        }

        public static AccountHeadDto ToDto(this AccountHead accountHead)
        {
            if (accountHead == null)
                return null;

            return new AccountHeadDto
            {
                Id = accountHead.Id,
                Name = accountHead.Name,
                AccountTypeId = accountHead.AccountTypeId,
                AccountCode = accountHead.AccountCode,
                IsSystem = accountHead.IsSystem,
                ClientId=accountHead.ClientId,
                PortfolioAccountId = accountHead.PortfolioAccountId
            };
        }

        public static AccountHead ToEntity(this AccountHeadDto accountHeadDto)
        {
            if (accountHeadDto == null)
                return null;

            return new AccountHead
            {
                Id = accountHeadDto.Id,
                Name = accountHeadDto.Name,
                AccountTypeId = accountHeadDto.AccountTypeId,
                AccountCode = accountHeadDto.AccountCode,
                IsSystem = accountHeadDto.IsSystem,
                ClientId = accountHeadDto.ClientId,
                PortfolioAccountId = accountHeadDto.PortfolioAccountId
            };
        }

        public static AccountHeadApiDto ToApiDto(this AccountHeadDto accountHeadDto)
        {
            if (accountHeadDto == null)
                return null;

            return new AccountHeadApiDto
            {
                AccountID = accountHeadDto.Id,
                NewAccountName = accountHeadDto.Name,
                NewAccountTypeID = accountHeadDto.AccountTypeReferenceId,
                AccountCode = "0",
                IsActive = Convert.ToInt32(accountHeadDto.IsActive),
            };
        }


        public static AccountTypeApiDto ToApiDto(this AccountType accountType)
        {
            if (accountType == null)
                return null;

            return new AccountTypeApiDto
            {
                BrokerId = 0,
                AccountTypeID = accountType.Id,
                ParentAccountTypeID = accountType.ParentAccountTypeId,
                AccountTypeName = accountType.Name,
                IsCheckActive = accountType.IsActive
            };
        }
    }
}
