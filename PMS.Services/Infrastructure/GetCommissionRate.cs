using PMS.Entity.DTO;
using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Infrastructure
{
    public class GetCommissionRate
    {
        //public (decimal, int) GetRate(ChargeDto chargeDto, string RateType, decimal Amount, DateTime dateTime, ClientType clientType)
        //{

        //    if (RateType == "bcr") // broker commission rate
        //    {
        //        IEnumerable<ChargeRateDto> chargeRateDto = chargeDto.ChargeRates;
        //        var data = chargeRateDto?.Where(c => c.FromAmount <= Amount
        //                                            && c.ToAmount >= Amount
        //                                            && c.EffectiveDate <= dateTime
        //                                            && c.ClientType == clientType)
        //                                ?.OrderByDescending(x => x.EffectiveDate)
        //                                ?.FirstOrDefault();

        //        return data is not null
        //            ? (data.Rate, data.Id)
        //            : (0, 0);
        //    }

        //    else if (RateType == "minBcr") // minimum broker commission rate
        //    {
        //        IEnumerable<ChargeRateDto> chargeRateDto = chargeDto.ChargeRates;

        //        var data = chargeRateDto?.Where(c => c.EffectiveDate <= dateTime)
        //                                ?.OrderByDescending(x => x.EffectiveDate)
        //                                ?.FirstOrDefault();

        //        return data is not null
        //            ? (data.Rate, data.Id)
        //            : (0, 0);


        //    }
        //    else if (RateType == "scr")//sebo commission rate
        //    {
        //        IEnumerable<ChargeRateDto> chargeRateDto = chargeDto.ChargeRates;
        //        var data = chargeRateDto?.Where(c => c.EffectiveDate <= dateTime
        //                                            && c.ClientType == clientType)
        //                                ?.OrderByDescending(x => x.EffectiveDate)
        //                                ?.FirstOrDefault();

        //        return data is not null
        //            ? (data.Rate, data.Id)
        //            : (0, 0);


        //    }
        //    else if (RateType == "dp")// dp charge
        //    {
        //        IEnumerable<ChargeRateDto> chargeRateDto = chargeDto.ChargeRates;
        //        var data = chargeRateDto?.Where(c => c.EffectiveDate <= dateTime
        //                                            && c.ClientType == clientType)
        //                                ?.OrderByDescending(x => x.EffectiveDate)
        //                                ?.FirstOrDefault();

        //        return data is not null
        //            ? (data.Rate, data.Id)
        //            : (0, 0);


        //    }
        //    else if (RateType == "cgt")
        //    {
        //        IEnumerable<ChargeRateDto> chargeRateDto = chargeDto.ChargeRates;
        //        var data = chargeRateDto?.Where(c => c.EffectiveDate <= dateTime
        //                                            && c.ClientType == clientType)
        //                                ?.OrderByDescending(x => x.EffectiveDate)
        //                                ?.FirstOrDefault();

        //        return data is not null
        //            ? (data.Rate, data.Id)
        //            : (0, 0);
        //    }
        //    else
        //    {
        //        return (0, 0);
        //    }

        //}
    }
}
