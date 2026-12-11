using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity.FixedReturn
{
    [Table("BankAssessmentParameter")]
    public class BankAssessmentParameter:ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        public decimal PaidUpCapital { get; set; }
        public decimal NPAT { get; set; }
        public float CAR { get; set; }
        public float CDRatio { get; set; }
        public float NPA { get; set; }
        public decimal NetWorthPerShare { get; set; }
        public float ROE { get; set; }
        public float LiquidityRatio { get; set; }
        public BankAssessmentParameterType BankAssessmentParameterType { get; set; }

        public FiscalPaymentPeriod FiscalPaymentPeriod { get; set; }
        public int BfiId { get; set; }
        public BFI Bfi { get; set; }

        public int ? FiscalYearId { get; set; }
        public FiscalYear FiscalYear { get; set; }

        [NotMapped]
        public bool? Eligibility { get; set; }
    }
}
