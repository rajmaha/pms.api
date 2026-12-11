using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.DTO.InstitutionDtos;
using PMS.Entity.Entity;

namespace PMS.Services.Mapping
{
    public static class InstitutionMappingExtension
    {
        public static InstitutionDto ToDto(this Institution institution)
        {
            if (institution == null)
                return null;

            var institutionDto = new InstitutionDto
            {
                ContactPerson = institution.ContactPerson,
                InstitutionName = institution.Name,
                Email = institution.Email,
                InstitutionId = institution.InstitutionId,
                LegalStatusId = institution.LegalStatusId,
                Nationality = institution.Nationality,
                PanNo = institution.PanNo,
                PlaceOfRegistration = institution.PlaceOfRegistration,
                PrimaryBusinessActivity = institution.PrimaryBusinessActivity,
                RegisteringAuthority = institution.RegisteringAuthority,
                RegistrationDate = institution.RegistrationDate,
                RegistrationNo = institution.RegistrationNo,
                ContactNo = institution.ContactNo,
                LegalStatusName = institution.LegalStatus?.LegalStatusName,
                NationalityName=institution.Country!=null?institution.Country.Nationality:string.Empty,
                ClientId=institution.ClientId,
                DematNumber = institution.DematNumber,
                ConfirmData = institution.ToConfirmDto()
                
            };

            if (institution.Address != null)
            {
                institutionDto.AddressDto = institution.Address.ToInstitutionAddressDto();
            }

            return institutionDto;
        }

        public static Institution ToEntity(this InstitutionDto institutionDto)
        {
            var institution = new Institution
            {
                ContactPerson = institutionDto.ContactPerson,
                Name = institutionDto.InstitutionName,
                Email = institutionDto.Email,
                InstitutionId = institutionDto.InstitutionId,
                LegalStatusId = institutionDto.LegalStatusId,
                Nationality = institutionDto.Nationality,
                PanNo = institutionDto.PanNo,
                PlaceOfRegistration = institutionDto.PlaceOfRegistration,
                PrimaryBusinessActivity = institutionDto.PrimaryBusinessActivity,
                RegisteringAuthority = institutionDto.RegisteringAuthority,
                RegistrationDate = institutionDto.RegistrationDate,
                RegistrationNo = institutionDto.RegistrationNo,
                ContactNo = institutionDto.ContactNo,
                ClientId=institutionDto.ClientId,
                DematNumber = institutionDto.DematNumber
            };

            if (institutionDto.AddressDto != null)
            {
                institution.Address = institutionDto.AddressDto.ToEntity();
            }

            return institution;
        }

        public static InstitutionDetailDto ToDetailDto(this Institution institution)
        {
            if (institution is null)
                return null;

            return new InstitutionDetailDto
            {
                Institution = institution.ToDto(),
                ConfirmData = institution.ToConfirmDto()
            };
        }

        public static InstitutionConfirmDto ToConfirmDto(this Institution institution)
        {
            return (institution is null)
                ? null
                : new InstitutionConfirmDto
                {
                    ApplicantName = institution.ApplicantName,
                    ReferredBy = institution.ReferredBy,
                    InstitutionId = institution.InstitutionId,
                    CompanyBranchId = institution.CompanyBranchId ?? 0,
                    CompanyBranch = institution.CompanyBranch?.ToDto()
                };
        }
    }
}
