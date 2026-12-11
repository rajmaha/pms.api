using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IRejectedDetailsService
    {
        Task<IEnumerable<RejectedDetailsDto>> SaveRejectedDetails(IEnumerable<RejectedDetailsDto> dtos);
        Task<IEnumerable<int>> GetRejectedDetails(RejectedModules module);
        Task<IEnumerable<RejectedDetailsDto>> GetRejectedDetailsByModule(RejectedModules module);

    }
    public class RejectedDetailsService : IRejectedDetailsService
    {
        private readonly IUnitOfWork _unitofWork;
        private readonly IConfiguration _configuration;
        private readonly IApplicationUserService _applicationUserService;

        public RejectedDetailsService(IUnitOfWork unitOfWork, IConfiguration configuration,
                                      IApplicationUserService applicationUserService)
        {
            _unitofWork = unitOfWork;
            _configuration = configuration;
            _applicationUserService = applicationUserService;
        }

        public async Task<IEnumerable<int>> GetRejectedDetails(RejectedModules module)
        {
            var rejecteddata = (await _unitofWork.RejectedDetailsRepository.SelectWhere(x => x.ModuleId == module)).Select(x => x.IndividualId);
            return rejecteddata;
        }

        public async Task<IEnumerable<RejectedDetailsDto>> GetRejectedDetailsByModule(RejectedModules module)
        {
            var rejecteddata = await _unitofWork.RejectedDetailsRepository.SelectWhere(x => x.ModuleId == module);
            return rejecteddata.Select(x=>x.ToDTO());
        }

        public async Task<IEnumerable<RejectedDetailsDto>> SaveRejectedDetails(IEnumerable<RejectedDetailsDto> dtos)
        {
            try
            {
                await _unitofWork.BeginTransactionAsync();
                var rejected = dtos.Select(x => x.ToEntity());
                await _unitofWork.RejectedDetailsRepository.AddRange(rejected);

                if (dtos.FirstOrDefault().ModuleId == RejectedModules.ClientKyc)
                {
                    var client = await _unitofWork.ClientRepository.SelectWhere(x => dtos.Select(x => x.IndividualId).Contains(x.Id));
                    client.ToList().ForEach(x => x.StatusId = int.Parse(_configuration["FormStatus:KYC:Rejected"]));
                    _unitofWork.ClientRepository.UpdateRange(client);
                }
                await _unitofWork.SaveAsync();
                await _unitofWork.CommitAsync();
                return rejected.Select(x => x.ToDTO());
            }
            catch (Exception)
            {
                await _unitofWork.RollbackAsync();
                throw;
            }

        }
    }
}
