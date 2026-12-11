using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class UpdateHistoryMapping
    {
        public static UpdateHistoryDto ToDTO(this UpdateHistory entity)
          => entity is null
              ? null
              : new UpdateHistoryDto
              {
                  Id = entity.Id,
                  ModuleId = entity.ModuleId,
                  IndividualId = entity.IndividualId,
                  OldData = entity.OldData,
                  NewData = entity.NewData,
                  ChangedDate = entity.ChangedDate,
                  ChangedBy = entity.ChangedBy
              };


        public static UpdateHistory ToEntity(this UpdateHistoryDto dto)
            => dto is null
                ? null
                : new UpdateHistory
                {
                    Id = dto.Id,
                    ModuleId = dto.ModuleId,
                    IndividualId = dto.IndividualId,
                    OldData = dto.OldData,
                    NewData = dto.NewData,
                    ChangedDate = dto.ChangedDate,
                    ChangedBy = dto.ChangedBy
                };
    }
}
