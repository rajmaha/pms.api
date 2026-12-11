using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class OccupationDto : IValidatableObject
    {
        public int OccupationId { get; set; }
        [Display(Name = "Occupation type")]
        public int OccupationTypeId { get; set; }
        public OccupationTypeDto OccupationType { get; set; }
        [Display(Name = "Business type")]
        public int? BusinessTypeId { get; set; }
        public BusinessTypeDto BusinessType { get; set; }
        [MaxLength(100)]
        [Display(Name = "Organisation name")]
        public string OrganisationName { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }
        [Display(Name = "Occupation Designation")]
        public int? OccupationDesignationId { get; set; }
        public DesignationDto OccupationDesignation { get; set; }
        [MaxLength(30)]
        [Display(Name = "Employee ID")]
        public string EmployeeID { get; set; }
        [Display(Name = "Annual Income")]
        public int AnnualIncomeId { get; set; }
        public AnnualIncomeDto AnnualIncome { get; set; }
        [Required]
        public bool InvestmentCompanyInvolved { get; set; }
        [MaxLength(100)]
        [Display(Name = "Investment company name")]
        public string InvestmentCompanyName { get; set; }
        [Display(Name = "Investment company designation")]
        public int? InvestmentCompanyDesignationId { get; set; }
        public DesignationDto InvestmentCompanyDesignation { get; set; }
        public int CustomerId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(InvestmentCompanyInvolved)
            {
                if(string.IsNullOrEmpty(InvestmentCompanyName))
                    yield return new ValidationResult($"{nameof(InvestmentCompanyName)} is required.", new[] { nameof(InvestmentCompanyName) });

                if(InvestmentCompanyDesignationId == null || InvestmentCompanyDesignationId <= 0)
                    yield return new ValidationResult($"{nameof(InvestmentCompanyDesignationId)} is required.", new[] { nameof(InvestmentCompanyDesignationId) });
            }
        }
    }
}
