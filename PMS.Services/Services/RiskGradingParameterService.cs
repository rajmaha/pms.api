using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IRiskGradingParameterService
    {
        public Task<IEnumerable<RiskGradingDataDto>> GetRiskGradingData();
        public Task<RiskGradingDataDto> SaveRiskGradingParameter(RiskGradingDataDto dto);
        public Task<RiskGradingDataDto> EditRiskGradingParameter(int id, RiskGradingDataDto dto);

    }
    public class RiskGradingParameterService : IRiskGradingParameterService
    {
        private readonly IUnitOfWork _unitOfWork;
        public RiskGradingParameterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RiskGradingDataDto> EditRiskGradingParameter(int id, RiskGradingDataDto dto)
        {
            var data = await _unitOfWork.RiskGradingParameterRepository.GetById(id);
            data.Parameter = dto.Parameter;
            _unitOfWork.RiskGradingParameterRepository.Update(data);
            await _unitOfWork.SaveAsync();
            return data.ToRiskGradingDto();
        }

        public async Task<IEnumerable<RiskGradingDataDto>> GetRiskGradingData()
        {
            var includes = new[]
            {
                nameof(RiskGradingParameter.RiskGradingParameterDescriptions),
                $"{nameof(RiskGradingParameter.RiskGradingParameterDescriptions)}.{nameof(RiskGradingParameterDescription.RiskLevel)}"

            };
            var riskdata = (await _unitOfWork.RiskGradingParameterRepository.SelectWhereInclude(includes, null));
            return riskdata.Select(x => x.ToRiskGradingDto());
        }

        public async Task<RiskGradingDataDto> SaveRiskGradingParameter(RiskGradingDataDto dto)
        {
            var entity = dto.ToEntity();
            await _unitOfWork.RiskGradingParameterRepository.Insert(entity);
            await _unitOfWork.SaveAsync();
            return entity.ToRiskGradingDto();
        }
    }
}
