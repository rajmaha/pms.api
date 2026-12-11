using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PMS.Entity.Entity
{
    [Table("Occupation")]
    public class Occupation
    {
        [Key]
        public int OccupationId { get; set; }

        [Display(Name = "Occupation")]
        public int OccupationTypeId { get; set; }
        public OccupationType OccupationType { get; set; }

        [Display(Name = "Types of Business")]
        public int? BusinessTypeId { get; set; }
        public BusinessType BusinessType { get; set; }

        [MaxLength(100)]
        [Display(Name = "Organization's Name")]
        public string OrganisationName { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        [Display(Name = "Designation")]
        public int? OccupationDesignationId { get; set; }
        public OccupationDesignation OccupationDesignation { get; set; }
        [MaxLength(30)]
        [Display(Name = "ID no. of Employee")]
        public string EmployeeID { get; set; }

        [Display(Name = "Estimated Annual Income From All Sources")]
        public int AnnualIncomeId { get; set; }
        public AnnualIncome AnnualIncome { get; set; }
        [Required]
        public bool InvestmentCompanyInvolved { get; set; }

        [MaxLength(100)]
        [Display(Name = "Name of Company")]
        public string InvestmentCompanyName { get; set; }

        [Display(Name = "Designation")]
        public int? InvestmentCompanyDesignationId { get; set; }
        public OccupationDesignation InvestmentCompanyDesignation { get; set; }

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}