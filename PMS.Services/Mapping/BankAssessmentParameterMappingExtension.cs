using PMS.Entity.DTO;
using PMS.Entity.Entity.FixedReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
   public static class BankAssessmentParameterMappingExtension
    {
        public static BankAssessmentParameterDto ToDto(this BankAssessmentParameter bankAssessmentParameter)
        {
            if (bankAssessmentParameter is null)
            {
                return null;
            }

            return new BankAssessmentParameterDto
            {
                Id = bankAssessmentParameter.Id,
                CAR = bankAssessmentParameter.CAR,
                CDRatio = bankAssessmentParameter.CDRatio,
                NPA = bankAssessmentParameter.NPA,
                NetWorthPerShare = bankAssessmentParameter.NetWorthPerShare,
                ROE = bankAssessmentParameter.ROE,
                LiquidityRatio = bankAssessmentParameter.LiquidityRatio,
                BfiId = bankAssessmentParameter.BfiId,
                BfiBank = bankAssessmentParameter.Bfi?.Bank.BankName,
                BfiBankClass=bankAssessmentParameter.Bfi?.Bank.BankClass,
                FiscalYearId = bankAssessmentParameter.FiscalYear?.Id,
                FiscalYear = bankAssessmentParameter.FiscalYear?.Name,
                BankAssessmentParameterType = bankAssessmentParameter.BankAssessmentParameterType,
                FiscalPaymentPeriod=bankAssessmentParameter.FiscalPaymentPeriod,
                PaidUpCapital=bankAssessmentParameter.PaidUpCapital,
                NPAT=bankAssessmentParameter.NPAT,
                Eligibility = bankAssessmentParameter.Eligibility,
            };
        }

        public static BankAssessmentParameter ToEntity(this BankAssessmentParameterDto bankAssessmentParameterDto)
        {
            if (bankAssessmentParameterDto == null)
                return null;
            return new BankAssessmentParameter
            {
                Id = bankAssessmentParameterDto.Id,
                CAR = bankAssessmentParameterDto.CAR,
                CDRatio = bankAssessmentParameterDto.CDRatio,
                NPA = bankAssessmentParameterDto.NPA,
                NetWorthPerShare = bankAssessmentParameterDto.NetWorthPerShare,
                ROE = bankAssessmentParameterDto.ROE,
                LiquidityRatio = bankAssessmentParameterDto.LiquidityRatio,
                BfiId = bankAssessmentParameterDto.BfiId,
                BankAssessmentParameterType = bankAssessmentParameterDto.BankAssessmentParameterType,
                FiscalYearId=bankAssessmentParameterDto.FiscalYearId,
                FiscalPaymentPeriod=bankAssessmentParameterDto.FiscalPaymentPeriod,
                PaidUpCapital=bankAssessmentParameterDto.PaidUpCapital,
                NPAT=bankAssessmentParameterDto.NPAT
            };
        }


    }
}
