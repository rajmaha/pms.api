using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class FDRiskProfilingMapping
    {

        public static FDRiskProfilingDto ToDto(this FDRiskProfiling entity)
        {
            if (entity is null)
            {
                return null;
            }
            return new FDRiskProfilingDto
            {
                Id = entity.Id,
                FDAccountId = entity.FDAccountId,
                RiskGradingParameterDescriptionId = entity.RiskGradingParameterDescriptionId,
            };
        }

        public static FDRiskProfiling ToEntity(this FDRiskProfilingDto dto)
        {
            if (dto == null)
                return null;
            return new FDRiskProfiling
            {
                Id = dto.Id,
                FDAccountId = dto.FDAccountId,
                RiskGradingParameterDescriptionId=dto.RiskGradingParameterDescriptionId
            };

        }
    }
}
