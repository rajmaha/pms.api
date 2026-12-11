using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class UserDocumentResponseDto
    {
        public int CustomerId { get; set; }
        public string ProfileImageFile { get; set; }
        public string UserSelfieImageFile { get; set; }
        public string CitizenshipFrontImageFile { get; set; }
        public string CitizenshipBackImageFile { get; set; }
        public string ProofOfResidenceImageFile { get; set; }
        public string SignatureImageFile { get; set; }
        public string GuardianPhotoFile { get; set; }
        public string GuardianCitizenshipFrontFile { get; set; }
        public string GuardianCitizenshipBackFile { get; set; }
        public string BirthRegistrationFile { get; set; }
        public string NomineeCitizenshipFrontFile { get; set; }
        public string NomineeCitizenshipBackFile { get; set; }
        public string NomineeProfileImageFile { get; set; }
        public string NomineeSignatureFile { get; set; }
        public bool IsMinorAccount { get; set; }
        public bool KeepNominee { get; set; }
        public bool IsOutsideNepal { get; set; }
    }
}
