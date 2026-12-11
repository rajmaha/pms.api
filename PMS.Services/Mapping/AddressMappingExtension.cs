using PMS.Entity.DTO;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.DTO.InstitutionDtos;
using PMS.Entity.Entity;
using System.Collections.Generic;
using System.Linq;

namespace PMS.Services.Mapping
{
    public static class AddressMappingExtension
    {
        public static ClientKycAddressDto ToDto(this IEnumerable<Address> address)
        {
            ClientKycAddressDto addressDto = new ClientKycAddressDto();
            var permanentAddress = address.Where(a =>a.IsPermanentAddress).FirstOrDefault();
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
                addressDto.PermanentProvince = permanentAddress.Province?.ToDto();
                addressDto.PermanentDistrictId = permanentAddress.DistrictId;
                addressDto.PermanentDistrict = permanentAddress.District?.ToDto();
                addressDto.CustomerId = permanentAddress.CustomerId ?? 0;

                if (permanentAddress.District is not null)
                    addressDto.PermanentDistrictName = permanentAddress.District.DistrictName;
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
                addressDto.CurrentProvince = currentAddress.Province?.ToDto();
                addressDto.CurrentDistrictId = currentAddress.DistrictId;
                addressDto.CurrentDistrict = currentAddress.District?.ToDto();
                addressDto.CustomerId = currentAddress.CustomerId ?? 0;
                if (permanentAddress is not null)
                    addressDto.IsSameAddress = (permanentAddress.AddressId == currentAddress.AddressId);
                if (currentAddress.District is not null)
                    addressDto.CurrentDistrictName = currentAddress.District.DistrictName;
            }

            return addressDto;
        }

        public static IEnumerable<Address> ToEntity(this ClientKycAddressDto addressDto)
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

        public static Address ToEntity(this InstitutionAddressDto addressDto)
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

        public static InstitutionAddressDto ToInstitutionAddressDto(this Address address)
        {
            if (address == null)
                return null;

            return new InstitutionAddressDto
            {
                InstitutionId = address.InstitutionId ?? 0,
                CountryId = address.CountryId,
                DistrictId = address.DistrictId,
                District = address.District?.ToDto(),
                Fax = address.Fax,
                HouseNumber = address.HouseNumber,
                Municipality = address.Municipality,
                PhoneNumber = address.PhoneNumber,
                ProvinceId = address.ProvinceId,
                Province = address.Province?.ToDto(),
                Tole = address.Tole,
                WardNo = address.WardNo,
                DistrictName = address.District?.DistrictName
            };
        }

        public static AddressDto ToDto(this Address address)
        {
            if (address == null)
                return null;

            return new AddressDto
            {
                CustomerId = address.CustomerId,
                InstitutionId = address.InstitutionId,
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

        public static Address ToEntity(this AddressDto address)
        {
            if (address == null)
                return null;

            return new Address
            {
                CustomerId = address.CustomerId,
                InstitutionId = address.InstitutionId,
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
