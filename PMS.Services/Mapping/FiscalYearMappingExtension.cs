using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{

    public static class FiscalYearMappingExtension
    { 
        public static FiscalYear ToEntity( this FiscalYearDto fiscalYearDto)
        {
            return new FiscalYear
            {
                Id = fiscalYearDto.Id,
                Name = fiscalYearDto.Name,
                IsRunning = fiscalYearDto.IsRunning,
                StartDate = fiscalYearDto.StartDate,
                EndDate=fiscalYearDto.EndDate,
            };

        }

        public static FiscalYearDto ToDto(this FiscalYear fiscalYear)
        {
            return new FiscalYearDto
            {
                Id = fiscalYear.Id,
                Name = fiscalYear.Name,
                IsRunning = fiscalYear.IsRunning,
                StartDate = fiscalYear.StartDate,
                EndDate=fiscalYear.EndDate,
            };
        }

        public static FiscalPeriod ToEntity(this FiscalPeriodDto fiscalPeriod)
        {
            return new FiscalPeriod
            {
                Id = fiscalPeriod.Id,
                Name = fiscalPeriod.Name,
                StartDate = fiscalPeriod.StartDate,
                EndDate = fiscalPeriod.EndDate,
                FiscalYearId=fiscalPeriod.FiscalYearId
            };

        }

        public static FiscalPeriodDto ToDto(this FiscalPeriod fiscalPeriod)
        {
            return new FiscalPeriodDto
            {
                Id = fiscalPeriod.Id,
                Name = fiscalPeriod.Name,
                StartDate = fiscalPeriod.StartDate,
                EndDate = fiscalPeriod.EndDate,
                FiscalYearId=fiscalPeriod.FiscalYearId
            };
        }
    }
}
