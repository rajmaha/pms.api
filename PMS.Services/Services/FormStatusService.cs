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
    public interface IFormStatusService
    {
        public Task<IEnumerable<FormStatus>> GetAllFormStatusData(string formGroup);

/*        public Task<FormStatusDto> SaveFormStatus(FormStatusDto formStatusObj);
*/
    }


    public class FormStatusService : IFormStatusService
    {
        private readonly IUnitOfWork _unitOfWork;


        public FormStatusService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IEnumerable<FormStatus>> GetAllFormStatusData(string formGroup)
        {
            if (string.IsNullOrEmpty(formGroup))
            {
                var FormStatusList = await _unitOfWork.FormStatusRepository.GetAll();
                return FormStatusList;
            }
            else
            {
                var formStatusList = await _unitOfWork.FormStatusRepository.SelectWhere(f => f.StatusGroup == formGroup);
                return formStatusList;
            }
        }

     /*   public async Task<FormStatusDto> SaveFormStatus(FormStatusDto formStatusDtoObj)
        {
            var formStatus = formStatusDtoObj.
            await _unitOfWork.FormStatusRepository.Insert(formStatus);
            await _unitOfWork.SaveAsync();
            return _formStatusMapping.GetFormStatusDto(formStatus);
        }*/
    }
}
