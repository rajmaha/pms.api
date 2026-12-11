using Microsoft.AspNetCore.Mvc.ModelBinding;
using PMS.Entity.DTO;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMS.Services.Interface
{
    public interface IClientKycService
    {
        Task<Customer> GetCustomer(int id);
        Task<BankAccountDto> GetCustomerBankAccount(int id);
        Task<UserDocumentResponseDto> GetCustomerDocument(int id);
        Task<OccupationDto> GetCustomerOccupation(int customerId);
        Task<IEnumerable<PersonalInfoDto>> GetPersonalInfo();
        Task<PersonalInfoDto> GetPersonalInfo(int id);
        Task<AbroadCustomerDetailDto> GetAbroadCustomerDetail(int id);
        Task<AbroadCustomerDetailDto> SaveAbroadCustomerDetail(AbroadCustomerDetailDto abroadCustomerDetailDto);
        Task<AbroadCustomerDetailDto> UpdateAbroadCustomerDetail(int id, AbroadCustomerDetailDto abroadCustomerDetailDto);
        Task<ClientKycAddressDto> GetCustomerAddress(int customerId);
        Task<ClientKycAddressDto> SaveCustomerAddress(ClientKycAddressDto addressDto);
        Task<ClientKycAddressDto> UpdateCustomerAddress(int customerId, ClientKycAddressDto addressDto);
        Task<BankAccountDto> SaveCustomerBankAccount(BankAccountDto bankAccountDto);
        Task<BankAccountDto> UpdateCustomerBankAccount(int customerId, BankAccountDto bankAccountDto);
        Task<OccupationDto> SaveOccupation(OccupationDto occupationDto);
        Task<OccupationDto> UpdateOccupation(int customerId, OccupationDto occupationDto);
        Task<PersonalInfoDto> SavePersonalInfo(PersonalInfoDto personalInfo);
        Task<UserDocumentResponseDto> SaveUserDocument(UserDocumentDto userDocumentDto);
        Task<UserDocumentResponseDto> UpdateUserDocument(int customerId, UserDocumentDto userDocumentDto);
        Task<PersonalInfoDto> UpdatePersonalInfo(int id, PersonalInfoDto personalInfo);
        Task<ConfirmDto> GetConfirmDto(int customerId);
        Task<ConfirmDto> UpdateConfirmDto(int customerId, ConfirmDto confirmDto);

        Task<ClientKycDto> GetClientKyc(int id);
        Task<ModelStateDictionary> ValidateClientKyc(int userId);
        Task<ClientKycDto> GetClientKycByUser(string id);

        Task<ModelStateDictionary> ValidateClientContactLogin(PersonalInfoDto personalInfo);
        ModelStateDictionary ValidateOccupation(OccupationDto personalInfo);
        Task<ModelStateDictionary> ValidateClientEmail(PersonalInfoDto personalInfoDto);
    }

}