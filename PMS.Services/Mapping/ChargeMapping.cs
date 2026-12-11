using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{

    public static class ChargeMapping
    {
        public static ChargeDto GetChargeDto(this Charge charge)
        {
            if (charge == null)
                return null;

            return new ChargeDto
            {
                CalculationMethod = charge.CalculationMethod,
                ChargeName = charge.ChargeName,
                ChargeId = charge.ChargeId,
                //ChargeRates = (charge.ChargeRates == null)? null : charge.ChargeRates.Select(r => GetChargeRateDto(r)),
                ChargeType = charge.ChargeType,
                ValueSource = charge.ValueSource,
                Voucher = charge.Voucher,
                ProRata = charge.ProRata
            };
        }

        public static Charge GetCharge(this ChargeDto chargeDto)
        {
            if (chargeDto == null)
                return null;

            return new Charge
            {
                CalculationMethod = chargeDto.CalculationMethod,
                ChargeName = chargeDto.ChargeName,
                ChargeId = chargeDto.ChargeId,
                ChargeType = chargeDto.ChargeType,
                ValueSource = chargeDto.ValueSource,
                Voucher = chargeDto.Voucher,
                ProRata = chargeDto.ProRata
            };
        }

        public static ChargeClientType ToEntity(this ChargeClientTypeDto chargeClientTypeDto)
        {
            if (chargeClientTypeDto == null)
                return null;

            return new ChargeClientType
            {
                Id = chargeClientTypeDto.Id,
                ClientType = chargeClientTypeDto.ClientType,
                ChargeGroupId = chargeClientTypeDto.ChargeGroupId
            };
        }

        public static ChargePortfolioProduct ToEntity(this ChargePortfolioProductDto chargePortfolioProductDto)
        {
            if (chargePortfolioProductDto == null)
                return null;

            return new ChargePortfolioProduct
            {
                Id = chargePortfolioProductDto.Id,
                PortfolioProductId = chargePortfolioProductDto.PortfolioProductId,
                ChargeGroupId = chargePortfolioProductDto.ChargeGroupId
            };
        }

        public static ChargeTransactionType ToEntity(this ChargeTransactionTypeDto chargeTransactionTypeDto)
        {
            if (chargeTransactionTypeDto == null)
                return null;

            return new ChargeTransactionType
            {
                Id = chargeTransactionTypeDto.Id,
                TransactionTypeId = chargeTransactionTypeDto.TransactionTypeId,
                ChargeGroupId = chargeTransactionTypeDto.ChargeGroupId
            };
        }

        public static ChargeRate ToEntity(this ChargeRateDto chargeRateDto)
        {
            if (chargeRateDto == null)
                return null;

            return new ChargeRate
            {
                Id = chargeRateDto.Id,
                ChargeId = chargeRateDto.ChargeId,
                Rate = chargeRateDto.Rate,
                FromAmount = chargeRateDto.FromAmount,
                ToAmount = chargeRateDto.ToAmount,
                ChargeGroupId = chargeRateDto.ChargeGroupId

            };
        }

        public static ChargeGroup ToEntity(this ChargeGroupDto chargeGroupDto)
        {
            if (chargeGroupDto == null)
                return null;

            var chargeGroup = new ChargeGroup();
            {
                chargeGroup.Id = chargeGroupDto.Id;
                chargeGroup.EffectiveDate = chargeGroupDto.EffectiveDate;
                chargeGroup.ChargeClientTypes = chargeGroupDto.ChargeClientTypeDtos.Select(c => c.ToEntity()).ToList();
                chargeGroup.ChargeTransactionTypes = chargeGroupDto.ChargeTransactionTypeDtos.Select(c => c.ToEntity()).ToList();
                chargeGroup.ChargePortfolioProducts = chargeGroupDto.ChargePortfolioProductDtos.Select(c => c.ToEntity()).ToList();
                chargeGroup.ChargeRates = chargeGroupDto.ChargeRateDtos.Select(c => c.ToEntity()).ToList();
            }
            return chargeGroup;
        }

        public static ChargeGroup ToGroupEntity(this ChargeGroupDto chargeGroupDto)
        {
            if (chargeGroupDto == null)
                return null;

            var chargeGroup = new ChargeGroup();
            {
                chargeGroup.Id = chargeGroupDto.Id;
                chargeGroup.EffectiveDate = chargeGroupDto.EffectiveDate;
            }
            return chargeGroup;
        }



        public static ChargeClientTypeDto ToDto(this ChargeClientType chargeClientType)
        {
            if (chargeClientType == null)
                return null;

            return new ChargeClientTypeDto
            {
                Id = chargeClientType.Id,
                ClientType = chargeClientType.ClientType,
                ChargeGroupId = chargeClientType.ChargeGroupId
            };
        }

        public static ChargePortfolioProductDto ToDto(this ChargePortfolioProduct chargePortfolioProduct)
        {
            if (chargePortfolioProduct == null)
                return null;

            return new ChargePortfolioProductDto
            {
                Id = chargePortfolioProduct.Id,
                PortfolioProductId = chargePortfolioProduct.PortfolioProductId,
                ChargeGroupId = chargePortfolioProduct.ChargeGroupId,
                PortfolioProductName = chargePortfolioProduct.PortfolioProduct != null ? chargePortfolioProduct.PortfolioProduct.ProductName : null,
            };
        }

        public static ChargeTransactionTypeDto ToDto(this ChargeTransactionType chargeTransactionType)
        {
            if (chargeTransactionType == null)
                return null;

            return new ChargeTransactionTypeDto
            {
                Id = chargeTransactionType.Id,
                TransactionTypeId = chargeTransactionType.TransactionTypeId,
                ChargeGroupId = chargeTransactionType.ChargeGroupId,
                TransactionTypeName = chargeTransactionType.TransactionType != null ? chargeTransactionType.TransactionType.TransactionName : null
            };
        }

        public static ChargeRateDto ToDto(this ChargeRate chargeRate)
        {
            if (chargeRate == null)
                return null;

            return new ChargeRateDto
            {
                Id = chargeRate.Id,
                ChargeId = chargeRate.ChargeId,
                Rate = chargeRate.Rate,
                FromAmount = chargeRate.FromAmount,
                ToAmount = chargeRate.ToAmount,
                ChargeGroupId = chargeRate.ChargeGroupId,
                ChargeName = chargeRate.Charge != null ? chargeRate.Charge.ChargeName : null,
                ChargeType = chargeRate.Charge != null ? chargeRate.Charge.ChargeType : ChargeType.Percent,

            };
        }

        public static ChargeGroupDto ToDto(this ChargeGroup chargeGroupData)
        {
            if (chargeGroupData == null)
                return null;

            var chargeGroup = new ChargeGroupDto();
            {
                chargeGroup.Id = chargeGroupData.Id;
                chargeGroup.EffectiveDate = chargeGroupData.EffectiveDate;
                chargeGroup.ChargeClientTypeDtos = chargeGroupData.ChargeClientTypes.Select(c => c.ToDto()).ToList();
                chargeGroup.ChargeTransactionTypeDtos = chargeGroupData.ChargeTransactionTypes.Select(c => c.ToDto()).ToList();
                chargeGroup.ChargePortfolioProductDtos = chargeGroupData.ChargePortfolioProducts.Select(c => c.ToDto()).ToList();
                chargeGroup.ChargeRateDtos = chargeGroupData.ChargeRates.Select(c => c.ToDto()).ToList();
            }
            return chargeGroup;
        }

        public static PortfolioTransactionCharge TransactionCharge(this ChargeCalculationDto chargeCalculationDto)
        {
            if (chargeCalculationDto == null)
                return null;

            var chargeInfo = new PortfolioTransactionCharge();

            {
                chargeInfo.PortfolioTransactionId = chargeCalculationDto.PortfolioTransactionId;
                chargeInfo.ChargeRateId = chargeCalculationDto.ChargeRateId;
                chargeInfo.ChargeAmount = chargeCalculationDto.ChargeAmount;
                chargeInfo.Rate = chargeCalculationDto.ChargeRate;
                chargeInfo.ExpirationDate = chargeCalculationDto.ExpirationDate;
            }
            return chargeInfo;
        }

        public static ChargeCalculationDto ToNewObject(this ChargeCalculationDto chargeCalculationDto)
        {
            if (chargeCalculationDto == null)
                return null;

            var newObject = new ChargeCalculationDto();

            {
                newObject.PortfolioProductId = chargeCalculationDto.PortfolioProductId;
                newObject.ChargeId = chargeCalculationDto.ChargeId;
                newObject.ClientType = chargeCalculationDto.ClientType;
                newObject.TransactionTypeId = chargeCalculationDto.TransactionTypeId;
                newObject.TotalAmount = chargeCalculationDto.TotalAmount;
                newObject.PortfolioAccountId = chargeCalculationDto.PortfolioAccountId;
                newObject.AmountForCharge = chargeCalculationDto.AmountForCharge;
                newObject.ChargeFrom = chargeCalculationDto.ChargeFrom;
                newObject.ChargeTo = chargeCalculationDto.ChargeTo;
                newObject.ChargeRate = chargeCalculationDto.ChargeRate;
                newObject.ChargeAmount = chargeCalculationDto.ChargeAmount;
                newObject.ChargeRateId = chargeCalculationDto.ChargeRateId;
                newObject.ExpirationDate = chargeCalculationDto.ExpirationDate;
                newObject.ChargeName = chargeCalculationDto.ChargeName;
                newObject.AmcRate = chargeCalculationDto.AmcRate;
                newObject.ChargeType = chargeCalculationDto.ChargeType;
            }
            return newObject;
        }
    }
}
