using Microsoft.EntityFrameworkCore.Query;
using PMS.Entity.DTO;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IFiscalPeriodService
    {
        Task<IEnumerable<FiscalPeriodDto>> GetFiscalPeriod(int fiscalYearId);
        Task<IEnumerable<QuaterlyPeriodDto>> GetFiscalPeriodQuaterWiseDate(int FiscalYearId);
    }

    public class FiscalPeriodService : IFiscalPeriodService
    {
        private IUnitOfWork _unitOfWork;

        public FiscalPeriodService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<FiscalPeriodDto>> GetFiscalPeriod(int fiscalYearId)
        {
            var fiscalPeriod = (await _unitOfWork.FiscalPeriodRepository.SelectWhere(f => f.FiscalYearId == fiscalYearId));
            return fiscalPeriod.Select(f => f.ToDto());
        }

        public async Task<IEnumerable<QuaterlyPeriodDto>> GetFiscalPeriodQuaterWiseDate(int FiscalYearId)
        {
            var fiscalPeriod = (await GetFiscalPeriod(FiscalYearId)).OrderBy(x=>x.StartDate);
            var QuaterData = new List<QuaterlyPeriodDto>();
            int i = 1; int j = 1; DateTime StartDate = DateTime.Now;
            foreach (var item in fiscalPeriod)
            {
                if (i == 1)
                    StartDate = item.StartDate;
                if (i % 3 == 0)
                {
                    QuaterData.Add(new QuaterlyPeriodDto
                    {
                        FiscalYearId = FiscalYearId,
                        Quater = j,
                        StartDate = StartDate,
                        EndDate = item.EndDate,
                    }); ;
                    j++;
                }
                if (i % 3 == 0)
                    StartDate = item.EndDate.AddDays(1);
                i++;
            }
            return QuaterData;
        }


    }
}
