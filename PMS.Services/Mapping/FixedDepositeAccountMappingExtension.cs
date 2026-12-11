using PMS.Entity.DTO.FixedReturnDto;
using PMS.Entity.Entity.FixedReturn;
using PMS.Services.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class FixedDepositeAccountMappingExtension
    {

        public static FixedDepositAccountDto ToDto(this FixedDepositAccount fixedDepositAccount)
        {
            if(fixedDepositAccount is null)
            {
                return null;
            }

            return new FixedDepositAccountDto
            {
                Id = fixedDepositAccount.Id,
                AccountOpeningDate = fixedDepositAccount.AccountOpeningDate,
                AccountMaturityDate = fixedDepositAccount.AccountMaturityDate,
                AccountNumber = fixedDepositAccount.AccountNumber,
                InterestAccountNumber = fixedDepositAccount.InterestAccountNumber,
                AccountTitles = fixedDepositAccount.AccountTitles,
                InvestmentAmount = fixedDepositAccount.InvestmentAmount,
                InterestRate = fixedDepositAccount.InterestRate,
                ClientInterestRate = fixedDepositAccount.ClientInterestRate,
                OwnSharePercent = fixedDepositAccount.OwnSharePercent,
                BranchSharePercent = fixedDepositAccount.BranchSharePercent,
                SebonCommissionPercent = fixedDepositAccount.SebonCommissionPercent,
                TdsPercent = fixedDepositAccount.TdsPercent,
                RelationManagerId = fixedDepositAccount.RelationManagerId,
                RelationManager=fixedDepositAccount.RelationManager?.LoginName,
                ReferringBranchId = fixedDepositAccount.ReferringBranchId,
                ReferringBranch= fixedDepositAccount.ReferringBranch?.CompanyBranchName,
                BfiForInterestId = fixedDepositAccount.BfiForInterestId,
                BfiForInterest=fixedDepositAccount.BfiForInterest?.BankName,
                BfiBranchId = fixedDepositAccount.BfiBranchId,
                BfiBranch=fixedDepositAccount.BfiBranch?.BranchName,
                BfiId = fixedDepositAccount.BfiId,
                Bfi=fixedDepositAccount.BFI?.Bank.BankName,
                ClientId = fixedDepositAccount.ClientId,
                Client=fixedDepositAccount.Client!=null?
                       fixedDepositAccount.Client.Customer!=null?fixedDepositAccount.Client.Customer.FullName(): 
                       fixedDepositAccount.Client.Institution.Name
                       :"",
                CreatedDate = fixedDepositAccount.CreatedDate,
                ReceiptNumber = fixedDepositAccount.ReceiptNumber,
                FDRiskProfilingDto=fixedDepositAccount.FDRiskProfilings.Select(x=>x.ToDto()),
                ReferredBy=fixedDepositAccount.ReferredBy,
                
            };
        }


        public static FixedDepositAccount ToEntity(this FixedDepositAccountDto fixedDepositAccountDto)
        {
            if(fixedDepositAccountDto is null)
            {
                return null;
            }

            return new FixedDepositAccount
            {
                Id = fixedDepositAccountDto.Id,
                AccountOpeningDate = fixedDepositAccountDto.AccountOpeningDate,
                AccountMaturityDate = fixedDepositAccountDto.AccountMaturityDate,
                AccountNumber = fixedDepositAccountDto.AccountNumber,
                InterestAccountNumber = fixedDepositAccountDto.InterestAccountNumber,
                AccountTitles = fixedDepositAccountDto.AccountTitles,
                InvestmentAmount = fixedDepositAccountDto.InvestmentAmount,
                InterestRate = fixedDepositAccountDto.InterestRate,
                ClientInterestRate = fixedDepositAccountDto.ClientInterestRate,
                OwnSharePercent = fixedDepositAccountDto.OwnSharePercent,
                BranchSharePercent = fixedDepositAccountDto.BranchSharePercent,
                SebonCommissionPercent = fixedDepositAccountDto.SebonCommissionPercent,
                TdsPercent = fixedDepositAccountDto.TdsPercent,
                RelationManagerId = fixedDepositAccountDto.RelationManagerId,
                ReferringBranchId = fixedDepositAccountDto.ReferringBranchId,
                BfiForInterestId = fixedDepositAccountDto.BfiForInterestId,
                BfiBranchId = fixedDepositAccountDto.BfiBranchId,
                BfiId = fixedDepositAccountDto.BfiId,
                ClientId = fixedDepositAccountDto.ClientId,
                CreatedDate = fixedDepositAccountDto.CreatedDate,
                ReceiptNumber = fixedDepositAccountDto.ReceiptNumber,
                FDRiskProfilings=fixedDepositAccountDto.FDRiskProfilingDto.Select(x=>x.ToEntity()).ToList(),
                ReferredBy=fixedDepositAccountDto.ReferredBy
            };
        }
    }
}
