using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PMS.Services.Mapping
{
    public class CustomerMapping : ICustomerMapping
    {
        public PersonalInfoDto GetPersonalInfoDto(Customer customer)
        {
            if (customer is null)
                return null;

            var personalInfo = new PersonalInfoDto
            {
                CustomerId = customer.CustomerId,
                FirstName = customer.FirstName,
                MiddleName = customer.MiddleName,
                LastName = customer.LastName,
                ContactNo = customer.ContactNo,
                Email = customer.Email,
                DateOfBirth = customer.DateOfBirth,
                DateOfBirthBS = customer.DateOfBirthBS,
                Gender = customer.Gender,
                Nationality = customer.CountryId,
                CitizenshipNo = customer.CitizenshipNo,
                CitizenshipIssuedFrom = customer.CitizenshipIssuedDistrict,
                CitizenshipIssuedDate = customer.CitizenshipIssuedDate,
                CitizenshipIssuedDateBS = customer.CitizenshipIssuedDateBS,
                BeneficiaryNo = customer.BeneficiaryNo,
                PanNo = customer.PanNo,
                IsMarried = customer.IsMarried,
                FathersName = customer.FathersName,
                GrandFatherName = customer.GrandFathersName,
                MothersName = customer.MothersName,
                SpouseName = customer.SpouseName,
                FatherInLawName = customer.FatherInLawName,
                MotherInLawName = customer.MotherInLawName,
                SonName = customer.SonName,
                DaughterName = customer.DaughterName,
                PassportNo = customer.PassportNo,
                PassportIssuedDate = customer.PassportIssuedDate,
                PassportIssuedDistrict = customer.PassportIssuedDistrict ?? 0,
                PassportExpiryDate = customer.PassportExpiryDate,
                IsMinorAccount = customer.IsMinorAccount,
                KeepNominee = customer.KeepNominee,
                Status = customer.StatusId
            };

            if (customer.Guardian != null)
            {
                personalInfo.GuardianName = customer.Guardian.GuardianName;
                personalInfo.GuardianContact = customer.Guardian.GuardianMobile;
                personalInfo.GuardianEmail = customer.Guardian.GuardianEmail;
                personalInfo.RelationshipId = customer.Guardian.RelationshipId ?? 0;
            }

            if (customer.Nominee != null)
            {
                personalInfo.NomineeName = customer.Nominee.NomineeName;
                personalInfo.NomineeFatherName = customer.Nominee.FatherName;
                personalInfo.NomineeGrandFatherName = customer.Nominee.GrandfatherName;
                personalInfo.NomineeRelationId = customer.Nominee.RelationshipId ?? 0;
                personalInfo.NomineeContactNo = customer.Nominee.ContactNo;
            }

            return personalInfo;
        }

        public Customer GetCustomerModel(PersonalInfoDto personalInfo)
        {
            if (personalInfo == null)
                return null;

            var customer = new Customer
            {
                CustomerId = personalInfo.CustomerId ?? 0,
                FirstName = personalInfo.FirstName,
                MiddleName = personalInfo.MiddleName,
                LastName = personalInfo.LastName,
                ContactNo = personalInfo.ContactNo,
                Email = personalInfo.Email.ToLower(),
                DateOfBirth = personalInfo.DateOfBirth.Value,
                DateOfBirthBS = personalInfo.DateOfBirthBS,
                Gender = personalInfo.Gender,
                CountryId = personalInfo.Nationality,
                CitizenshipNo = personalInfo.CitizenshipNo,
                CitizenshipIssuedDate = personalInfo.CitizenshipIssuedDate.Value,
                CitizenshipIssuedDateBS = personalInfo.CitizenshipIssuedDateBS,
                CitizenshipIssuedDistrict = personalInfo.CitizenshipIssuedFrom,
                BeneficiaryNo = personalInfo.BeneficiaryNo,
                PanNo = personalInfo.PanNo,
                FathersName = personalInfo.FathersName,
                MothersName = personalInfo.MothersName,
                GrandFathersName = personalInfo.GrandFatherName,
                IsMarried = personalInfo.IsMarried,
                SpouseName = personalInfo.SpouseName,
                FatherInLawName = personalInfo.FatherInLawName,
                MotherInLawName = personalInfo.MotherInLawName,
                SonName = personalInfo.SonName,
                DaughterName = personalInfo.DaughterName,
                PassportNo = personalInfo.PassportNo,
                PassportIssuedDistrict = personalInfo.PassportIssuedDistrict,
                PassportIssuedDate = personalInfo.PassportIssuedDate,
                PassportExpiryDate = personalInfo.PassportExpiryDate,
                IsMinorAccount = personalInfo.IsMinorAccount,
                KeepNominee = personalInfo.KeepNominee,
                StatusId = personalInfo.Status,
                Guardian = null,
                Nominee = null,
                CreatedDate = DateTime.Now,
            };

            if (personalInfo.IsMinorAccount)
            {
                customer.Guardian = new Guardian
                {
                    GuardianName = personalInfo.GuardianName,
                    RelationshipId = personalInfo.RelationshipId,
                    GuardianEmail = personalInfo.GuardianEmail.ToLower(),
                    GuardianMobile = personalInfo.GuardianContact,
                    CreatedDate = DateTime.Now,
                };
            }

            if (personalInfo.KeepNominee)
            {
                customer.Nominee = new Nominee
                {
                    NomineeName = personalInfo.NomineeName,
                    FatherName = personalInfo.NomineeFatherName,
                    GrandfatherName = personalInfo.NomineeGrandFatherName,
                    RelationshipId = personalInfo.NomineeRelationId,
                    ContactNo = personalInfo.NomineeContactNo,
                    CreatedDate = DateTime.Now,
                };
            }

            return customer;
        }

        public Customer CopyDtoToModel(PersonalInfoDto personalInfo, Customer customer)
        {
            if (personalInfo == null)
                return null;

            
                customer.CustomerId = personalInfo.CustomerId ?? 0;
                customer.FirstName = personalInfo.FirstName;
                customer.MiddleName = personalInfo.MiddleName;
                customer.LastName = personalInfo.LastName;
                customer.ContactNo = personalInfo.ContactNo;
                customer.Email = personalInfo.Email.ToLower();
                customer.DateOfBirth = personalInfo.DateOfBirth.Value;
                customer.DateOfBirthBS = personalInfo.DateOfBirthBS;
                customer.Gender = personalInfo.Gender;
                customer.CountryId = personalInfo.Nationality;
                customer.CitizenshipNo = personalInfo.CitizenshipNo;
                customer.CitizenshipIssuedDistrict = personalInfo.CitizenshipIssuedFrom;
                customer.CitizenshipIssuedDate = personalInfo.CitizenshipIssuedDate.Value;
                customer.CitizenshipIssuedDateBS = personalInfo.CitizenshipIssuedDateBS;
                customer.BeneficiaryNo = personalInfo.BeneficiaryNo;
                customer.PanNo = personalInfo.PanNo;
                customer.FathersName = personalInfo.FathersName;
                customer.MothersName = personalInfo.MothersName;
                customer.GrandFathersName = personalInfo.GrandFatherName;
                customer.IsMarried = personalInfo.IsMarried;
                customer.SpouseName = personalInfo.SpouseName;
                customer.FatherInLawName = personalInfo.FatherInLawName;
                customer.MotherInLawName = personalInfo.MotherInLawName;
                customer.SonName = personalInfo.SonName;
                customer.DaughterName = personalInfo.DaughterName;
                customer.PassportNo = personalInfo.PassportNo;
                customer.PassportIssuedDistrict = personalInfo.PassportIssuedDistrict;
                customer.PassportIssuedDate = personalInfo.PassportIssuedDate;
                customer.PassportExpiryDate = personalInfo.PassportExpiryDate;
                customer.IsMinorAccount = personalInfo.IsMinorAccount;
                customer.KeepNominee = personalInfo.KeepNominee;
                customer.StatusId = personalInfo.Status;
                customer.Guardian = null;
                customer.Nominee = null;
                customer.CreatedDate = DateTime.Now;
            

            if (personalInfo.IsMinorAccount)
            {
                customer.Guardian = new Guardian
                {
                    GuardianName = personalInfo.GuardianName,
                    RelationshipId = personalInfo.RelationshipId,
                    GuardianEmail = personalInfo.GuardianEmail.ToLower(),
                    GuardianMobile = personalInfo.GuardianContact,
                    CreatedDate = DateTime.Now,
                };
            }

            if (personalInfo.KeepNominee)
            {
                customer.Nominee = new Nominee
                {
                    NomineeName = personalInfo.NomineeName,
                    FatherName = personalInfo.NomineeFatherName,
                    GrandfatherName = personalInfo.NomineeGrandFatherName,
                    RelationshipId = personalInfo.NomineeRelationId,
                    ContactNo = personalInfo.NomineeContactNo,
                    CreatedDate = DateTime.Now,
                };
            }

            return customer;
        }


    }

    public interface ICustomerMapping
    {
        public PersonalInfoDto GetPersonalInfoDto(Customer customer);
        public Customer GetCustomerModel(PersonalInfoDto personalInfo);
        public UserDocumentResponseDto GetUserDocumentResponseDto(Customer customer);
    }
}
