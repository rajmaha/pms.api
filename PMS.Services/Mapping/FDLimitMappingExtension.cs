using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class FDLimitMappingExtension
    {
        public static FDLimitDto ToDto(this FDLimit fDLimit)
        {
            if (fDLimit is null)
                return null;

            return new FDLimitDto
            {
                Id = fDLimit.Id,
                Amount  = fDLimit.Amount,
                CreatedDate = fDLimit.CreatedDate,
                BfiId = fDLimit.BfiId
                
            };
        }


        public static FDLimit ToEntity(this FDLimitDto fDLimitDto)
        {
            if (fDLimitDto is null)
                return null;

            return new FDLimit
            {
                Id = fDLimitDto.Id,
                Amount = fDLimitDto.Amount,
                CreatedDate = fDLimitDto.CreatedDate,
                BfiId = fDLimitDto.BfiId
            };
        }

    }
}
