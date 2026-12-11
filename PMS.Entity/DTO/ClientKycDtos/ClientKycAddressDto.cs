using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class ClientKycAddressDto
    {
        public int? CustomerId { get; set; }
        public int? InstitutionId { get; set; }
        public int? BrokerId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Country")]
        public int PermanentCountryId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Province")]
        public int PermanentProvinceId { get; set; }
        public ProvinceDto PermanentProvince { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid District")]
        public int PermanentDistrictId { get; set; }
        public DistrictDto PermanentDistrict { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string PermanentMunicipality { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Ward no.")]
        public int PermanentWardNo { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string PermanentTole { get; set; }

        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string PermanentHouseNumber { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string PermanentPhoneNumber { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string PermanentFax { get; set; }

        [Required(ErrorMessage = "Select one option.")]
        public bool IsSameAddress { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Country")]
        public int CurrentCountryId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Province")]
        public int CurrentProvinceId { get; set; }
        public ProvinceDto CurrentProvince { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid District")]
        public int CurrentDistrictId { get; set; }
        public DistrictDto CurrentDistrict { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string CurrentMunicipality { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Ward No.")]
        public int CurrentWardNo { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string CurrentTole { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string CurrentHouseNumber { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string CurrentPhoneNumber { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string CurrentFax { get; set; }

        public string CurrentDistrictName { get; set; }
        public string PermanentDistrictName { get; set; }
    }
}
