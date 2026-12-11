using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Entity.Entity
{
    [Table("Institution")]
    public class Institution
    {
        [Key]
        public int InstitutionId { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(100)]
        [Required]
        public string RegistrationNo { get; set; }
        [Required]
        public DateTime RegistrationDate { get; set; }
        [MaxLength(100)]
        [Required]
        public string PanNo { get; set; }
        [Required]
        [MaxLength(100)]
        public string RegisteringAuthority { get; set; }
        [Required]
        [MaxLength(100)]
        public string PlaceOfRegistration { get; set; }
        [Required]
        [MaxLength(100)]
        public string PrimaryBusinessActivity { get; set; }
        [Required]
        [MaxLength(100)]
        public string ContactPerson { get; set; }
        [Required]
        [MaxLength(200)]
        public string Email { get; set; }
        [Required]
        [MaxLength(20)]
        public string ContactNo { get; set; }
        [MaxLength(100)]
        public string ReferredBy { get; set; }
        [MaxLength(100)]
        public string ApplicantName { get; set; }
        [Required]
        public int Nationality { get; set; }

        public DateTime? SubmittedDate { get; set; }
        public Country Country { get; set; }
        public int LegalStatusId { get; set; }
        public LegalStatus LegalStatus { get; set; }
        public string DematNumber { get; set; }
        [Required]
        public int AddressId { get; set; }
        public Address Address { get; set; }

        public int? CompanyBranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }

        [Required]
        public int ClientId { get; set; }
        public Client Client { get; set; }

    }
}
