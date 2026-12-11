using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PMS.Entity.Entity
{
    [Table("Address")]
    public class Address
    {
        [Key]

        
        public int AddressId { get; set; }
        [Required]
        [MaxLength(30)]
        public string Municipality { get; set; }
        [Required]
        [Display(Name = "Ward No.")]
        public int WardNo { get; set; }
        [MaxLength(30)]
        public string Tole { get; set; }

        public string HouseNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }

        public bool IsPermanentAddress { get; set; }
        public bool IsCurrentAddress { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }


        [Required]
        [Display(Name = "Country")]
        public int CountryId { get; set; }
        public Country Country { get; set; }
        [Required]
        [Display(Name = "Province")]
        public int ProvinceId { get; set; }
        public Province Province { get; set; }
        [Required]
        [Display(Name = "District")]
        public int DistrictId { get; set; }
        public District District { get; set; }

        public int? CustomerId { get; set; }
        public Customer Customer { get; set; }
        public Guardian Guardian { get; set; }
        public int? InstitutionId { get; set; }
        public Institution Institution { get; set; }
    }
}