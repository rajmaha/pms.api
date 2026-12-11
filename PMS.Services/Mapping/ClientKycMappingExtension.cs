using PMS.Entity.DTO;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.Entity;
using System;

namespace PMS.Services.Mapping
{
    public static class ClientKycMappingExtension
    {
        public static AbroadCustomerDetail ToEntity(this AbroadCustomerDetailDto abroadCustomerDetailDto)
        {
            if (abroadCustomerDetailDto == null)
                return null;

            return new AbroadCustomerDetail
            {
                CustomerId = abroadCustomerDetailDto.CustomerId,
                AbroadCustomerDetailId = abroadCustomerDetailDto.AbroadCustomerDetailId,
                CloseRelativeAddress = abroadCustomerDetailDto.CloseRelativeAddress,
                CloseRelativeContactNo = abroadCustomerDetailDto.CloseRelativeContactNo,
                CloseRelativeIdentityNo = abroadCustomerDetailDto.CloseRelativeIdentityNo,
                CloseRelativeName = abroadCustomerDetailDto.CloseRelativeName,
                IdentificationNo = abroadCustomerDetailDto.IdentificationNo,
                RelationshipId = abroadCustomerDetailDto.RelationshipId,
                ResidenceAddress = abroadCustomerDetailDto.ResidenceAddress,
                VideoVerificationName = abroadCustomerDetailDto.VideoVerificationName
            };
        }

        public static AbroadCustomerDetailDto ToDto(this AbroadCustomerDetail abroadCustomerDetail, bool isOutsideNepal)
        {
            if (abroadCustomerDetail == null)
                return null;

            return new AbroadCustomerDetailDto
            {
                CustomerId = abroadCustomerDetail.CustomerId,
                AbroadCustomerDetailId = abroadCustomerDetail.AbroadCustomerDetailId,
                CloseRelativeAddress = abroadCustomerDetail.CloseRelativeAddress,
                CloseRelativeContactNo = abroadCustomerDetail.CloseRelativeContactNo,
                CloseRelativeIdentityNo = abroadCustomerDetail.CloseRelativeIdentityNo,
                CloseRelativeName = abroadCustomerDetail.CloseRelativeName,
                IdentificationNo = abroadCustomerDetail.IdentificationNo,
                RelationshipId = abroadCustomerDetail.RelationshipId,
                Relationship = abroadCustomerDetail.Relationship?.ToDto(),
                ResidenceAddress = abroadCustomerDetail.ResidenceAddress,
                VideoVerificationName = abroadCustomerDetail.VideoVerificationName,
                IsOutsideNepal = isOutsideNepal
            };
        }

        public static OccupationDto ToDto(this Occupation occupation)
        {
            if (occupation == null)
                return null;

            return new OccupationDto
            {
                Address = occupation.Address,
                AnnualIncomeId = occupation.AnnualIncomeId,
                AnnualIncome = occupation.AnnualIncome?.ToDto(),
                BusinessTypeId = occupation.BusinessTypeId,
                BusinessType = occupation.BusinessType?.ToDto(),
                CustomerId = occupation.CustomerId,
                InvestmentCompanyDesignationId = occupation.InvestmentCompanyDesignationId,
                InvestmentCompanyDesignation = occupation.InvestmentCompanyDesignation?.ToDto(),
                InvestmentCompanyInvolved = occupation.InvestmentCompanyInvolved,
                InvestmentCompanyName = occupation.InvestmentCompanyName,
                OccupationDesignationId = occupation.OccupationDesignationId,
                OccupationDesignation = occupation.OccupationDesignation?.ToDto(),
                OccupationId = occupation.OccupationId,
                OccupationTypeId = occupation.OccupationTypeId,
                OccupationType = occupation.OccupationType?.ToDto(),
                OrganisationName = occupation.OrganisationName,
                EmployeeID = occupation.EmployeeID
            };
        }

        public static Occupation ToEntity(this OccupationDto occupationDto)
        {
            if (occupationDto is null)
                return null;

            return new Occupation
            {
                Address = occupationDto.Address,
                AnnualIncomeId = occupationDto.AnnualIncomeId,
                BusinessTypeId = occupationDto.BusinessTypeId,
                CustomerId = occupationDto.CustomerId,
                InvestmentCompanyDesignationId = occupationDto.InvestmentCompanyDesignationId,
                InvestmentCompanyInvolved = occupationDto.InvestmentCompanyInvolved,
                InvestmentCompanyName = occupationDto.InvestmentCompanyName,
                OccupationDesignationId = occupationDto.OccupationDesignationId,
                OccupationId = occupationDto.OccupationId,
                OccupationTypeId = occupationDto.OccupationTypeId,
                OrganisationName = occupationDto.OrganisationName,
                EmployeeID = occupationDto.EmployeeID
            };
        }

        public static BankAccount ToEntity(this BankAccountDto bankAccountDto)
        {
            if (bankAccountDto == null)
                return null;

            return new BankAccount
            {
                AccountNo = bankAccountDto.AccountNo,
                AccountType = bankAccountDto.AccountType,
                BankAccountId = bankAccountDto.BankAccountId,
                BankBranchId = bankAccountDto.BankBranchId,
                BankId = bankAccountDto.BankId,
                CustomerId = bankAccountDto.CustomerId
            };
        }

        public static BankAccountDto ToDto(this BankAccount bankAccount)
        {
            if (bankAccount == null)
                return null;

            return new BankAccountDto
            {
                AccountNo = bankAccount.AccountNo,
                AccountType = bankAccount.AccountType,
                CustomerId = bankAccount.CustomerId,
                BankAccountId = bankAccount.BankAccountId,
                BankBranchId = bankAccount.BankBranchId,
                BankBranch = bankAccount.BankBranch?.ToDto(),
                BankId = bankAccount.BankId,
                Bank = bankAccount.Bank?.ToDto()
            };
        }

        public static ClientKycDto ToDto(this Customer customer)
        {
            return new ClientKycDto
            {
                PersonalInfo = customer.ToPersonalInfoDto(),
                AbroadCustomerDetail = customer.AbroadCustomerDetail?.ToDto(customer.IsOutsideNepal),
                Occupation = customer.Occupation?.ToDto(),
                BankAccount = customer.BankAccount?.ToDto(),
                UserDocument = customer.ToUserDocumentResponseDto(),
                Address = customer.Addresses?.ToDto(),
                Confirm = customer.ToConfirmDto()
            };
        }

        public static UserDocumentResponseDto ToUserDocumentResponseDto(this Customer customer)
        {
            if (customer == null || customer.UserDocument == null)
                return null;

            return new UserDocumentResponseDto
            {
                BirthRegistrationFile = customer.UserDocument.BirthRegistration,
                CitizenshipBackImageFile = customer.UserDocument.CitizenshipBackImage,
                CitizenshipFrontImageFile = customer.UserDocument.CitizenshipFrontImage,
                CustomerId = customer.UserDocument.CustomerId,
                GuardianCitizenshipBackFile = customer.UserDocument.GuardianCitizenshipBack,
                GuardianCitizenshipFrontFile = customer.UserDocument.GuardianCitizenshipFront,
                GuardianPhotoFile = customer.UserDocument.GuardianPhoto,
                NomineeCitizenshipBackFile = customer.UserDocument.NomineeCitizenshipBackImage,
                NomineeCitizenshipFrontFile = customer.UserDocument.NomineeCitizenshipFrontImage,
                NomineeProfileImageFile = customer.UserDocument.NomineeProfileImage,
                NomineeSignatureFile = customer.UserDocument.NomineeSignatureImage,
                ProfileImageFile = customer.UserDocument.ProfileImage,
                ProofOfResidenceImageFile = customer.UserDocument.ProofOfResidenceImage,
                SignatureImageFile = customer.UserDocument.SignatureImage,
                UserSelfieImageFile = customer.UserDocument.UserSelfieImage,
                IsMinorAccount = customer.IsMinorAccount,
                IsOutsideNepal = customer.IsOutsideNepal,
                KeepNominee = customer.KeepNominee
            };
        }


        public static ConfirmDto ToConfirmDto(this Customer customer)
        {
            return (customer is null)
                ? null
                : new ConfirmDto
                {
                    ApplicantName = customer.ApplicantName,
                    ReferredBy = customer.ReferredBy,
                    CustomerId = customer.CustomerId,
                    CompanyBranchId = customer.CompanyBranchId ?? 0,
                    CompanyBranch = customer.CompanyBranch?.ToDto()
                };
        }

        public static Customer ToEntity(this PersonalInfoDto personalInfo)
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
               Guardian = null,
                Nominee = null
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
                    ContactNo = personalInfo.NomineeContactNo
                };
            }

            return customer;
        }
    }
}
