using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IRiskGradingParameterDescriptionService
    {
        public Task<PagedObject<RiskGradingParameterDescriptionDto>> GetRiskGradingParameterDescription(int? RiskLevelId, int? RiskGradingId, string Description, int pageSize, int pageNo);
        public Task<RiskGradingParameterDescriptionDto> SaveRiskGradingParameterDescription(RiskGradingParameterDescriptionDto dto);
        public Task<RiskGradingParameterDescriptionDto> EditRiskGradingParameterDescription(int id, RiskGradingParameterDescriptionDto dto);
    }
    public class RiskGradingParameterDescriptionService : IRiskGradingParameterDescriptionService
    {
        public RiskGradingParameterDescriptionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private readonly IUnitOfWork _unitOfWork;

        public async Task<RiskGradingParameterDescriptionDto> EditRiskGradingParameterDescription(int id, RiskGradingParameterDescriptionDto dto)
        {
            var data = await _unitOfWork.RiskGradingParameterDescriptionRepository.GetById(id);
            data.RiskLevelId = dto.RiskLevelId;
            data.RiskGradingParameterId = dto.RiskGradingParameterId;
            data.Description = dto.Description;
            _unitOfWork.RiskGradingParameterDescriptionRepository.Update(data);
            await _unitOfWork.SaveAsync();
            return data.ToDto();
        }

        public async Task<RiskGradingParameterDescriptionDto> SaveRiskGradingParameterDescription(RiskGradingParameterDescriptionDto dto)
        {
            var entity = dto.ToEntity();
            await _unitOfWork.RiskGradingParameterDescriptionRepository.Insert(entity);
            await _unitOfWork.SaveAsync();
            return entity.ToDto();
        }

        public async Task<PagedObject<RiskGradingParameterDescriptionDto>> GetRiskGradingParameterDescription(int? RiskLevelId, int? RiskGradingId, string Description, int pageSize, int pageNo)
        {
            var includes = new string[]
         {
                nameof(RiskGradingParameterDescription.RiskLevel),
                nameof(RiskGradingParameterDescription.RiskGradingParameter),
         };

            var data = await _unitOfWork.RiskGradingParameterDescriptionRepository.SelectWhereIncludeQuery(includes,
                 x => (!RiskLevelId.HasValue || x.RiskLevelId == RiskLevelId)
                      && (!RiskGradingId.HasValue || x.RiskGradingParameterId == RiskGradingId)
                      && (string.IsNullOrWhiteSpace(Description)) || EF.Functions.Like(x.Description, $"%{Description}%")
                       ).PageAsync(pageSize, pageNo);
            var result = new PagedObject<RiskGradingParameterDescriptionDto>(data.Contents.ConvertAll(x => x.ToDto()), data.TotalPages, data.CurrentPage);
            return result;
        }
    }
}
