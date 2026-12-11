using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PMS.Entity.Entity
{
    [Table("UserDocument")]
    public class UserDocument
    {
        public int UserDocumentId { get; set; }
        [Required]
        [MaxLength(100)]
        public string ProfileImage { get; set; }
        [Required]
        [MaxLength(100)]
        public string UserSelfieImage { get; set; }
        [MaxLength(100)]
        public string CitizenshipBackImage { get; set; }
        [MaxLength(100)]
        public string CitizenshipFrontImage { get; set; }
        [MaxLength(100)]
        public string ProofOfResidenceImage { get; set; }
        [MaxLength(100)]
        public string GuardianPhoto { get; set; }
        [MaxLength(100)]
        public string GuardianCitizenshipFront { get; set; }
        [MaxLength(100)]
        public string GuardianCitizenshipBack { get; set; }
        [MaxLength(100)]
        public string BirthRegistration { get; set; }
        [MaxLength(100)]
        public string SignatureImage { get; set; }
        [MaxLength(100)]
        public string NomineeCitizenshipFrontImage { get; set; }
        [MaxLength(100)]
        public string NomineeCitizenshipBackImage { get; set; }
        [MaxLength(100)]
        public string NomineeProfileImage { get; set; }
        [MaxLength(100)]
        public string NomineeSignatureImage { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}