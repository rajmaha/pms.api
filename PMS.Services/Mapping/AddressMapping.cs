using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public interface IAddressMapping
    {
        IEnumerable<Address> GetAddress(AddressDto addressDto);
        AddressDto GetAddressDto(IEnumerable<Address> address);
        Address GetInstitutionAddress(InstitutionAddressDto addressDto);
        InstitutionAddressDto GetInstitutionAddressDto(Address address);
    }

    public class AddressMapping : IAddressMapping
    {
        public AddressDto GetAddressDto(IEnumerable<Address> address)
        {
            AddressDto addressDto = new AddressDto();
            var permanentAddress = address.Where(a => a.IsPermanentAddress).FirstOrDefault();

            if (permanentAddress != null)
            {
                addressDto.PermanentMunicipality = permanentAddress.Municipality;
                addressDto.PermanentWardNo = permanentAddress.WardNo;
                addressDto.PermanentTole = permanentAddress.Tole;
                addressDto.PermanentHouseNumber = permanentAddress.HouseNumber;
                addressDto.PermanentPhoneNumber = permanentAddress.PhoneNumber;
                addressDto.PermanentFax = permanentAddress.Fax;
                addressDto.PermanentCountryId = permanentAddress.CountryId;
                addressDto.PermanentProvinceId = permanentAddress.ProvinceId;
                addressDto.PermanentDistrictId = permanentAddress.DistrictId;
                addressDto.CustomerId = permanentAddress.CustomerId ?? 0;
            }

            var currentAddress = address.Where(a => a.IsCurrentAddress).FirstOrDefault();

            if (currentAddress != null)
            {
                addressDto.CurrentMunicipality = currentAddress.Municipality;
                addressDto.CurrentWardNo = currentAddress.WardNo;
                addressDto.CurrentTole = currentAddress.Tole;
                addressDto.CurrentHouseNumber = currentAddress.HouseNumber;
                addressDto.CurrentPhoneNumber = currentAddress.PhoneNumber;
                addressDto.CurrentFax = currentAddress.Fax;
                addressDto.CurrentCountryId = currentAddress.CountryId;
                addressDto.CurrentProvinceId = currentAddress.ProvinceId;
                addressDto.CurrentDistrictId = currentAddress.DistrictId;
                addressDto.CustomerId = currentAddress.CustomerId ?? 0;
                addressDto.IsSameAddress = (permanentAddress.AddressId == currentAddress.AddressId);
            }

            return addressDto;
        }

        public IEnumerable<Address> GetAddress(AddressDto addressDto)
        {
            var permanentAddress = new Address
            {
                Municipality = addressDto.PermanentMunicipality,
                WardNo = addressDto.PermanentWardNo,
                Tole = addressDto.PermanentTole,
                HouseNumber = addressDto.PermanentHouseNumber,
                PhoneNumber = addressDto.PermanentPhoneNumber,
                Fax = addressDto.PermanentFax,
                CountryId = addressDto.PermanentCountryId,
                ProvinceId = addressDto.PermanentProvinceId,
                DistrictId = addressDto.PermanentDistrictId,
                CustomerId = addressDto.CustomerId,
                IsPermanentAddress = true
            };

            if (addressDto.IsSameAddress)
            {
                permanentAddress.IsCurrentAddress = true;
            }
            else
            {
                var currentAddress = new Address
                {
                    Municipality = addressDto.CurrentMunicipality,
                    WardNo = addressDto.CurrentWardNo,
                    Tole = addressDto.CurrentTole,
                    HouseNumber = addressDto.CurrentHouseNumber,
                    PhoneNumber = addressDto.CurrentPhoneNumber,
                    Fax = addressDto.CurrentFax,
                    CountryId = addressDto.CurrentCountryId,
                    ProvinceId = addressDto.CurrentProvinceId,
                    DistrictId = addressDto.CurrentDistrictId,
                    CustomerId = addressDto.CustomerId,
                    IsCurrentAddress = true
                };

                return new List<Address> { currentAddress, permanentAddress };
            }

            return new List<Address> { permanentAddress };
        }

        public Address GetInstitutionAddress(InstitutionAddressDto addressDto)
        {
            if (addressDto == null)
                return null;

            var address = new Address
            {
                Municipality = addressDto.Municipality,
                WardNo = addressDto.WardNo,
                Tole = addressDto.Tole,
                HouseNumber = addressDto.HouseNumber,
                PhoneNumber = addressDto.PhoneNumber,
                Fax = addressDto.Fax,
                CountryId = addressDto.CountryId,
                ProvinceId = addressDto.ProvinceId,
                DistrictId = addressDto.DistrictId,
                InstitutionId = addressDto.InstitutionId,
                IsPermanentAddress = true
            };

            return address;
        }

        public InstitutionAddressDto GetInstitutionAddressDto(Address address)
        {
            if (address == null)
                return null;

            return new InstitutionAddressDto
            {
                InstitutionId = address.InstitutionId??0,
                CountryId = address.CountryId,
                DistrictId = address.DistrictId,
                Fax = address.Fax,
                HouseNumber = address.HouseNumber,
                Municipality = address.Municipality,
                PhoneNumber = address.PhoneNumber,
                ProvinceId = address.ProvinceId,
                Tole = address.Tole,
                WardNo = address.WardNo
            };
        }
    }
}
