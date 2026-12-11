using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PMS.Entity.Infrastructure;

namespace PMS.Entity.DTO
{
    public class PersonalInfoDto : IValidatableObject
    {
        public int? CustomerId { get; set; }
        //public bool IsDmatAccount { get; set; }
        //public bool IsTradingAccount { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        [Display(Name = "Middle Name")]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string MiddleName { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        [Required]
        [MaxLength(10, ErrorMessage = "The {0} must be of {1} characters.")]
        [MinLength(10, ErrorMessage = "The {0} must be of {1} characters.")]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Mobile No.")]
        public string ContactNo { get; set; }
        [Required]
        [DataType(DataType.EmailAddress, ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }
        [Required]
        [Display(Name = "Date of Birth")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfBirth { get; set; }
        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public string DateOfBirthBS { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public int Nationality { get; set; }
        [Required]
        [MaxLength(15, ErrorMessage = "{0} should not be more than {1} characters.")]
        [Display(Name = "Citizenship No.")]
        public string CitizenshipNo { get; set; }
        [Required]
        public int CitizenshipIssuedFrom { get; set; }
        public DistrictDto CitizenshipDistrict { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public DateTime? CitizenshipIssuedDate { get; set; }
        [Required]
        public string CitizenshipIssuedDateBS { get; set; }
        //[Required]
        [MinLength(16, ErrorMessage = "Beneficiary No. must be of 16 digit")]
        [MaxLength(16, ErrorMessage = "Beneficiary No. must be of 16 digit")]
        public string BeneficiaryNo { get; set; }

        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string PanNo { get; set; }
        [Required]
        public bool IsMarried { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string FathersName { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string GrandFatherName { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string MothersName { get; set; }

        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string SpouseName { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string FatherInLawName { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string MotherInLawName { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string SonName { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string DaughterName { get; set; }
        public string PassportNo { get; set; }
        public int? PassportIssuedDistrict { get; set; }
        public DistrictDto PassportIssuedFromDistrict { get; set; }
        public DateTime? PassportIssuedDate { get; set; }
        public DateTime? PassportExpiryDate { get; set; }
        public bool KeepNominee { get; set; }

        [Display(Name = "Nominee Name")]
        public string NomineeName { get; set; }

        [Display(Name = "Nominee Father's Name")]
        public string NomineeFatherName { get; set; }

        [Display(Name = "Nominee Mother's Name")]
        public string NomineeGrandFatherName { get; set; }

        [Display(Name = "Nominee Contact No.")]
        public string NomineeContactNo { get; set; }
        [Display(Name = "Nominee Relationship")]
        public int? NomineeRelationId { get; set; }
        public RelationshipDto NomineeRelationship { get; set; }
        public bool IsMinorAccount { get; set; }
        [Display(Name = "Guardian Name")]
        public string GuardianName { get; set; }
        [Display(Name = "Guardian Relationship")]
        public int? RelationshipId { get; set; }
        public RelationshipDto GuardianRelationship { get; set; }
        [Display(Name = "Guardian Contact")]
        public string GuardianContact { get; set; }
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Guardian Email")]
        public string GuardianEmail { get; set; }
        public int? Status { get; set; }
        public string SessionToken { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (KeepNominee)
            {
                if (string.IsNullOrEmpty(NomineeName))
                    yield return new ValidationResult($"{nameof(NomineeName)} is required.", new[] { nameof(NomineeName) });

                if (string.IsNullOrEmpty(NomineeFatherName))
                    yield return new ValidationResult($"{nameof(NomineeFatherName)} is required.", new[] { nameof(NomineeFatherName) });

                if (string.IsNullOrEmpty(NomineeGrandFatherName))
                    yield return new ValidationResult($"{nameof(NomineeGrandFatherName)} is required.", new[] { nameof(NomineeGrandFatherName) });

                if (string.IsNullOrEmpty(NomineeContactNo))
                    yield return new ValidationResult($"{nameof(NomineeContactNo)} is required.", new[] { nameof(NomineeContactNo) });


                if (NomineeRelationId <= 0)
                    yield return new ValidationResult($"{nameof(NomineeRelationId)} is required.", new[] { nameof(NomineeRelationId) });
            }
            if (IsMinorAccount)
            {
                if (string.IsNullOrEmpty(GuardianName))
                    yield return new ValidationResult($"{nameof(GuardianName)} is required.", new[] { nameof(GuardianName) });

                if (string.IsNullOrEmpty(GuardianContact))
                    yield return new ValidationResult($"{nameof(GuardianContact)} is required.", new[] { nameof(GuardianContact) });

                if (string.IsNullOrEmpty(GuardianEmail))
                    yield return new ValidationResult($"{nameof(GuardianEmail)} is required.", new[] { nameof(GuardianEmail) });

                if (RelationshipId <= 0)
                    yield return new ValidationResult($"{nameof(RelationshipId)} is required.", new[] { nameof(RelationshipId) });
            }
            if (IsMarried)
            {
                if (string.IsNullOrEmpty(SpouseName))
                    yield return new ValidationResult($"{nameof(SpouseName)} is required.", new[] { nameof(SpouseName) });

                if(Gender.ToLower() != "m")
                {
                    if (string.IsNullOrEmpty(FatherInLawName))
                        yield return new ValidationResult($"{nameof(FatherInLawName)} is required.", new[] { nameof(FatherInLawName) });

                    if (string.IsNullOrEmpty(MotherInLawName))
                        yield return new ValidationResult($"{nameof(MotherInLawName)} is required.", new[] { nameof(MotherInLawName) });
                }

            }
        }
    }




}
