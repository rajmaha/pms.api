using Microsoft.AspNetCore.Mvc.ModelBinding;
using PMS.Entity.DTO.InstitutionDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMS.Services.Interface
{
    public interface IInstitutionService
    {
        Task<InstitutionDto> GetInstitution(int id);
        Task<InstitutionDto> SaveInstitution(InstitutionDto institutionDto);
        Task<InstitutionDto> UpdateInstitution(int id, InstitutionDto addressDto);
        Task<InstitutionAddressDto> SaveInstitutionAddress(InstitutionAddressDto addressDto);
        Task<InstitutionAddressDto> GetInstitutionAddress(int id);
        Task<InstitutionAddressDto> UpdateInstitutionAddress(int id, InstitutionAddressDto addressDto);
        Task<InstitutionDto> UpdateConfirmData(int id, InstitutionConfirmDto confirmDto);
        Task<InstitutionConfirmDto> GetConfirmData(int id);
        Task<InstitutionDetailDto> GetInstitutionDetail(int id);
        Task<ModelStateDictionary> ValidateInstitution(int id);
        Task<ModelStateDictionary> ValidateInstitutionContactLogin(InstitutionDto institutionDto);
        Task<ModelStateDictionary> ValidateInstitutionEmail(InstitutionDto institutionDto);
    }
}
