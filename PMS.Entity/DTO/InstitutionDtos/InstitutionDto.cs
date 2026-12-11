using System;
using System.ComponentModel.DataAnnotations;

namespace PMS.Entity.DTO.InstitutionDtos
{
    public class InstitutionDto
    {
        public int InstitutionId { get; set; }
        [Required]
        [MaxLength(100)]
        public string InstitutionName { get; set; }
        [Required]
        [MaxLength(100)]
        public string RegistrationNo { get; set; }
        [Required]
        public DateTime RegistrationDate { get; set; }
        [Required]
        [MaxLength(100)]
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
        [Required]
        public int Nationality { get; set; }
        public int LegalStatusId { get; set; }
       
        public InstitutionAddressDto AddressDto { get; set; }

        public string SessionToken { get; set; }
        public string LegalStatusName { get; set; }
        public string NationalityName { get; set; }
        public int ClientId { get; set; }
        public string DematNumber { get; set; }
        public InstitutionConfirmDto ConfirmData { get; set; }
    }
}
