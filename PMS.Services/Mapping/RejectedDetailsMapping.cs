using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class RejectedDetailsMapping
    {
        public static RejectedDetailsDto ToDTO(this RejectedDetails entity)
        => entity is null
            ? null
            : new RejectedDetailsDto
            {
                Id = entity.Id,
                ModuleId = entity.ModuleId,
                IndividualId =entity.IndividualId,
                RejectedBy =entity.RejectedBy,
                Remarks=entity.Remarks
            };


        public static RejectedDetails ToEntity(this RejectedDetailsDto dto)
            => dto is null
                ? null
                : new RejectedDetails
                {
                    Id = dto.Id,
                    ModuleId = dto.ModuleId,
                    IndividualId = dto.IndividualId,
                    RejectedBy = dto.RejectedBy,
                    Remarks = dto.Remarks,
                    RejectedDate=dto.RejectedDate
                    
                };
    }
}
