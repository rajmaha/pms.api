using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public interface IInstitutionMapping
    {
        Institution GetInstitution(InstitutionDto institutionDto);
        InstitutionDto GetInstitutionDto(Institution institution);
    }

    public class InstitutionMapping : IInstitutionMapping
    {
        private IAddressMapping _addressMapping;
        public InstitutionMapping(IAddressMapping addressMapping)
        {
            _addressMapping = addressMapping;
        }
        public InstitutionDto GetInstitutionDto(Institution institution)
        {
            if (institution == null)
                return null;

            var institutionDto = new InstitutionDto
            {
                ContactPerson = institution.ContactPerson,
                InstutionName = institution.Name,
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
                Telephone = institution.Telephone
            };

            if(institution.Address != null)
            {
                institutionDto.AddressDto = _addressMapping.GetInstitutionAddressDto(institution.Address);
            }

            return institutionDto;
        }

        public Institution GetInstitution(InstitutionDto institutionDto)
        {
            var institution =  new Institution
            {
                ContactPerson = institutionDto.ContactPerson,
                Name = institutionDto.InstutionName,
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
                Telephone = institutionDto.Telephone
            };

            if(institutionDto.AddressDto != null)
            {
                institution.Address = _addressMapping.GetInstitutionAddress(institutionDto.AddressDto);
            }

            return institution;
        }
    }
}
