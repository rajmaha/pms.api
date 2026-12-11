using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class RiskGradingDataMapping
    {
        public static RiskGradingDataDto ToRiskGradingDto(this RiskGradingParameter entity)
        {
            if (entity == null)
                return null;
            return new RiskGradingDataDto
            {
                Id = entity.Id,
                Parameter = entity.Parameter,
                RiskGradingParameterDescription = entity.RiskGradingParameterDescriptions?.Select(e => e.ToDto()).ToList()
            };
        }

        public static RiskGradingParameter ToEntity(this RiskGradingDataDto dto)
        {
            if (dto == null)
                return null;
            return new RiskGradingParameter
            {
                Id = dto.Id,
                Parameter = dto.Parameter
            };
        }
        public static RiskGradingParameterDescriptionDto ToDto(this RiskGradingParameterDescription entity)
        {
            if (entity == null)
                return null;

            return new RiskGradingParameterDescriptionDto
            {
                Id = entity.Id,
                Description = entity.Description,
                RiskLevelId = entity.RiskLevelId,
                RiskLevel = entity.RiskLevel?.RiskName,
                RiskGradingParameter=entity.RiskGradingParameter?.Parameter,
                RiskGradingParameterId=entity.RiskGradingParameterId
            };
        }

        public static RiskGradingParameterDescription ToEntity(this RiskGradingParameterDescriptionDto dto)
        {
            if (dto == null)
                return null;

            return new RiskGradingParameterDescription
            {
                Id = dto.Id,
                Description = dto.Description,
                RiskLevelId = dto.RiskLevelId,
                RiskGradingParameterId=dto.RiskGradingParameterId
            };
        }
    }
}
