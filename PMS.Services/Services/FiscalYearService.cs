using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{

    public interface IFiscalYearService
    {
        Task<IEnumerable<FiscalYearDto>> GetFiscalYear(DateTime? date=null);

        Task<IEnumerable<FiscalYearDto>> GetFiscalYearByDateRange(DateTime? StartDate, DateTime? EndDate);
    }
    public class FiscalYearService : IFiscalYearService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FiscalYearService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<FiscalYearDto>> GetFiscalYear(DateTime? date)
        {
            var fiscalYearList = await _unitOfWork.FiscalYearRepository.SelectWhere(fy => date == null || (fy.StartDate <= date && fy.EndDate >= date));
            return fiscalYearList.Select(f => f.ToDto());
        }

        public async Task<IEnumerable<FiscalYearDto>> GetFiscalYearByDateRange(DateTime? StartDate, DateTime? EndDate)
        {
            var fiscalYearList = await _unitOfWork.FiscalYearRepository.SelectWhere(x =>
            (!StartDate.HasValue ||x.StartDate<= EndDate)
            && (!EndDate.HasValue || x.EndDate>= StartDate));
            return fiscalYearList.Select(f => f.ToDto());
        }
    }
}
