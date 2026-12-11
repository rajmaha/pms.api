using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IDeleteHistoryService
    {
        public Task InsertDeleteHistory(EditDeleteHistoryModules module, int individualId, string deleteRemarks);
    }
    public class DeleteHistoryService : IDeleteHistoryService
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteHistoryService(IUnitOfWork unitOfWork,IApplicationUserService applicationUserService)
        {
            _unitOfWork = unitOfWork;
            _applicationUserService = applicationUserService;
        }


        public async Task InsertDeleteHistory(EditDeleteHistoryModules module, int individualId, string deleteRemarks)
        {
            //deleted data initiliazation
            var deletedUser = await _applicationUserService.GetApplicationUser();
            var deleteHistory = new DeletedHistory
            {
                ModuleId = module,
                IndividualId = individualId,
                DeletedBy = deletedUser.Id,
                DeletedDate = DateTime.Now,
                DeletedRemarks = deleteRemarks
            };
            await _unitOfWork.DeletedHistoryRepository.Insert(deleteHistory);
        }
    }
}
