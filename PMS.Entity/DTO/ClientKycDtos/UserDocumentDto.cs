using Microsoft.AspNetCore.Http;
using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class UserDocumentDto
    {
        [Required]
        public int CustomerId { get; set; }
        public string ProfileImageFile { get; set; }
        [RequiredIf("ProfileImageFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Profile Image")]
        public IFormFile ProfileImage { get; set; }

        public string UserSelfieImageFile { get; set; }
        [RequiredIf("UserSelfieImageFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Selfie Image")]
        public IFormFile UserSelfieImage { get; set; }

        public string CitizenshipFrontImageFile { get; set; }
        [RequiredIf("CitizenshipFrontImageFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Citizenship front image")]
        public IFormFile CitizenshipFrontImage { get; set; }

        public string CitizenshipBackImageFile { get; set; }
        [RequiredIf("CitizenshipBackImageFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Citizenship back image")]
        public IFormFile CitizenshipBackImage { get; set; }

        public string ProofOfResidenceImageFile { get; set; }
        [RequiredIf("ProofOfResidenceImageFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Proof of Residence Image")]
        public IFormFile ProofOfResidenceImage { get; set; }

        public string SignatureImageFile { get; set; }
        [RequiredIf("SignatureImageFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Signature Image")]
        public IFormFile SignatureImage { get; set; }

        public string GuardianPhotoFile { get; set; }
        [RequiredIf("GuardianPhotoFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Guardian photo")]
        public IFormFile GuardianPhoto { get; set; }

        public string GuardianCitizenshipFrontFile { get; set; }
        [RequiredIf("GuardianCitizenshipFrontFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Guardian Citizenship Image")]
        public IFormFile GuardianCitizenshipFront { get; set; }

        public string GuardianCitizenshipBackFile { get; set; }
        [RequiredIf("GuardianCitizenshipBackFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Guardian Citizenship Image")]
        public IFormFile GuardianCitizenshipBack { get; set; }

        public string BirthRegistrationFile { get; set; }
        [RequiredIf("BirthRegistrationFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Birth Registration Image")]
        public IFormFile BirthRegistration { get; set; }

        public string NomineeCitizenshipFrontFile { get; set; }
        [RequiredIf("NomineeCitizenshipFrontFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Nominee Citizenship Front Image")]
        public IFormFile NomineeCitizenshipFront { get; set; }

        public string NomineeCitizenshipBackFile { get; set; }
        [RequiredIf("NomineeCitizenshipBackFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Nominee Citizenship Back Image")]
        public IFormFile NomineeCitizenshipBack { get; set; }

        public string NomineeProfileImageFile { get; set; }
        [RequiredIf("NomineeProfileImageFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Nominee Profile Image")]
        public IFormFile NomineeProfile { get; set; }

        public string NomineeSignatureFile { get; set; }
        [RequiredIf("NomineeSignatureFile", "")]
        [FileSizeLimit(6)]
        [FileType("jpg,jpeg,png")]
        [Display(Name = "Nominee Signature Image")]
        public IFormFile NomineeSignature { get; set; }
    }
}
