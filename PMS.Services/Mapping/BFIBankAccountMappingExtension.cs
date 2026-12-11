using PMS.Entity.DTO;
using PMS.Entity.Entity.FixedReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PMS.Services.Mapping
{
   public static class BFIBankAccountMappingExtension
    {
        public static BFIBankAccountDto ToDto(this BFIBankAccount bfiBankAccount)
        {
            if (bfiBankAccount is null)
            {
                return null;
            }

            return new BFIBankAccountDto
            {
                Id = bfiBankAccount.Id,
                BankAccountNo = bfiBankAccount.BankAccountNo,
                BfiId = bfiBankAccount.BfiId,
                Bfi = bfiBankAccount.Bfi?.ToDto(),
                BfiBranchId = bfiBankAccount.BfiBranchId,
                BfiBranch = bfiBankAccount.BfiBranch?.ToDto()
            };
        }

        public static BFIBankAccount ToEntity(this BFIBankAccountDto bfiBankAccountDto)
        {
            if (bfiBankAccountDto == null)
                return null;
            return new BFIBankAccount
            {
                Id = bfiBankAccountDto.Id,
                BankAccountNo = bfiBankAccountDto.BankAccountNo,
                BfiId = bfiBankAccountDto.BfiId,
                BfiBranchId = bfiBankAccountDto.BfiBranchId
            };
        }


    }
}
