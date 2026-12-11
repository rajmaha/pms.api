using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Entity.Entity
{
    [Table("Customer")]
    public class Customer
    {
        public int CustomerId { get; set; }
        [Required]
        [MaxLength(30)]
        public string FirstName { get; set; }
        [MaxLength(30)]
        public string MiddleName { get; set; }
        [MaxLength(30)]
        public string LastName { get; set; }
        [Required]
        [MaxLength(20)]
        public string ContactNo { get; set; }
        [Required]
        [MaxLength(100)]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string DateOfBirthBS { get; set; }
        [Required]
        [MaxLength(1)]
        public string Gender { get; set; }
        public int CountryId { get; set; }
        public Country Country { get; set; }
        [Required]
        [MaxLength(30)]
        public string CitizenshipNo { get; set; }

        [Required]
        [Display(Name = "Citizenship Issued Date")]
        public DateTime CitizenshipIssuedDate { get; set; }
        [Required]
        public string CitizenshipIssuedDateBS { get; set; }
        [MaxLength(100)]
        public string PassportNo { get; set; }
        public DateTime? PassportIssuedDate { get; set; }
        public DateTime? PassportExpiryDate { get; set; }

        [MaxLength(30)]
        public string BeneficiaryNo { get; set; }
        [MaxLength(30)]
        public string PanNo { get; set; }
        [Required]
        [MaxLength(30)]
        public string FathersName { get; set; }
        [Required]
        [MaxLength(30)]
        public string GrandFathersName { get; set; }
        [Required]
        [MaxLength(30)]
        public string MothersName { get; set; }
        [Required]
        public bool IsMarried { get; set; }
        [MaxLength(30)]
        public string SpouseName { get; set; }
        [MaxLength(30)]
        public string FatherInLawName { get; set; }
        [MaxLength(30)]
        public string MotherInLawName { get; set; }
        [MaxLength(30)]
        public string SonName { get; set; }
        [MaxLength(30)]
        public string DaughterName { get; set; }

        //[Required]
        [MaxLength(50)]
        public string ApplicantName { get; set; }
        [MaxLength(50)]
        public string ReferredBy { get; set; }
        public bool IsMinorAccount { get; set; }
        public bool IsOutsideNepal { get; set; }
        public bool KeepNominee { get; set; }
        public string BrokerClientId { get; set; }
        public string DematNumber { get; set; }

        public Guardian Guardian { get; set; }
        public Nominee Nominee { get; set; }
        public BankAccount BankAccount { get; set; }

        public Occupation Occupation { get; set; }

        public UserDocument UserDocument { get; set; }

        public AbroadCustomerDetail AbroadCustomerDetail { get; set; }
        public RejectedReason RejectedReason { get; set; }
        public int? CompanyBranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }

        [Display(Name = "Citizenship Issued District")]
        public int CitizenshipIssuedDistrict { get; set; }
        public District District { get; set; }
        public int? PassportIssuedDistrict { get; set; }
        public District PassportDistrict { get; set; }

        public DateTime? SubmittedDate { get; set; }

  

        //[Required]
        public int? ClientId { get; set; }
        public Client Client { get; set; }

        public ICollection<Address> Addresses { get; set; }
    }
}