using Newtonsoft.Json;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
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
    public interface IUpdateHistoryService<T> where T:class
    {
        public Task InsertUpdateHistory(EditDeleteHistoryModules module, int individualId,T OldData,T NewData,string EditRemarks);
    }
    public class UpdateHistoryService<T> : IUpdateHistoryService<T> where T:class
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IApplicationUserService _applicationUserService;

        public UpdateHistoryService(IUnitOfWork unitOfWork,IApplicationUserService applicationUserService)
        {
            _unitOfWork = unitOfWork;
            _applicationUserService = applicationUserService;
        }

        public async Task InsertUpdateHistory(EditDeleteHistoryModules module, int individualId, T OldData, T NewData,string EditRemarks)
        {
            var users = await _applicationUserService.GetApplicationUser();
            var updateHistory = new UpdateHistory
            {
                ModuleId =(int) module,
                IndividualId=individualId,
                ChangedDate = DateTime.Now,
                ChangedBy = users.Id,
                OldData =JsonConvert.SerializeObject(OldData, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                }),
                NewData = JsonConvert.SerializeObject(NewData, Formatting.None, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                }),
                EditRemarks =EditRemarks
            };
            await _unitOfWork.UpdateHistoryRepository.Insert(updateHistory);
        }
    }
}
