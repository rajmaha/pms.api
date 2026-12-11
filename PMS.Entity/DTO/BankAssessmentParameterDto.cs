using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class BankAssessmentParameterDto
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
        public int BfiId { get; set; }
        public string BfiBank { get; set; }
        public string BfiBankClass { get; set; }
       // public BankDto Bank { get; set; }
       //public BFIDto Bank { get; set; }
        public int? FiscalYearId { get; set; }
        public string FiscalYear { get; set; }
        public BankAssessmentParameterType BankAssessmentParameterType { get; set; }

        public FiscalPaymentPeriod FiscalPaymentPeriod { get; set; }
        public  bool? Eligibility { get; set; }
    }
}
