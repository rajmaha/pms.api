using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO.InstitutionDtos
{
    public class InstitutionAddressDto
    {
        public int InstitutionId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Country")]
        public int CountryId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Province")]
        public int ProvinceId { get; set; }
        public ProvinceDto Province { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid District")]
        public int DistrictId { get; set; }
        public DistrictDto District { get; set; }
        [Required]
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string Municipality { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Ward no.")]
        public int WardNo { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string Tole { get; set; }

        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string HouseNumber { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string PhoneNumber { get; set; }
        [MaxLength(30, ErrorMessage = "The {0} must be less than {1} characters.")]
        public string Fax { get; set; }
        public string DistrictName { get; set; }
    }
}
