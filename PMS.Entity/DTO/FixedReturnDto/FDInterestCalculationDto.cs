using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO.FixedReturnDto
{
    public class FDInterestCalculationDetailsDto
    {
        public string NameofClient { get; set; }
        public decimal InvestmentAmount { get; set; }
        public string NameofBank { get; set; }
        public DateTime FDOpeningDate { get; set; }
        public string InterestRate { get; set; }
        public DateTime MaturityDate { get; set; }
        public string AccountwithNabil { get; set; }
        public string FdAccountNumber { get; set; }
        public DateTime InterestStartDate { get; set; }
        public DateTime InterestEndDate { get; set; }
        public int DaysInUptoFDMaturity { get; set; }
        public string Tenure { get; set; }
        public decimal BankInterestGross { get; set; }
        public decimal BankTDS { get; set; }
        public decimal BankInterestNet { get; set; }
        public string GuranteedReturn { get; set; }
        public string ReferringBranch { get; set; }
        public decimal GrossInterestPayable { get; set; }
        public decimal TDS { get; set; }
        public decimal NetInterestPayable { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal SebonCommission { get; set; }
        public decimal NetCommission { get; set; }
        public decimal ShareofNI { get; set; }
        public decimal ShareofBranch { get; set; }
        public string Nature { get; set; }

        public decimal? ActualInterestPosted { get; set; }
        public decimal? ActualTDSDeducted { get; set; }
        public decimal AmtPaidToClient { get; set; }
        public string Balance { get; set; }


    }
    public class FDInterestCalculationDto
    {
        public int SN { get; set; }
        public string NameofClient { get; set; }
        public decimal InvestmentAmount { get; set; }
        public string NameofBank { get; set; }
        public DateTime FDOpeningDate { get; set; }
        public string InterestRate { get; set; }
        public DateTime MaturityDate { get; set; }
        public string AccountwithNabil { get; set; }
        public DateTime InterestStartDate { get; set; }
        public DateTime InterestEndDate { get; set; }
        public int DaysInUptoFDMaturity { get; set; }
        public decimal BankInterestGross { get; set; }
        public decimal BankTDS { get; set; }
        public decimal BankInterestNet { get; set; }
        public string GuranteedReturn { get; set; }
        public string ReferringBranch { get; set; }
        public decimal GrossInterestPayable { get; set; }
        public decimal TDS { get; set; }
        public decimal NetInterestPayable { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal SebonCommission { get; set; }
        public decimal NetCommission { get; set; }
        public decimal ShareofNI { get; set; }
        public decimal ShareofBranch { get; set; }
        public string Nature { get; set; }

    }
    public class FdInterestCalculationTotal 
    {
        public decimal TotalInvestmentAmount { get; set; }
        public decimal TotalBankInterestGross { get; set; }
        public decimal TotalBankTDS { get; set; }
        public decimal TotalBankInterestNet { get; set; }
        public decimal TotalGrossInterestPayable { get; set; }
        public decimal TotalTDS { get; set; }
        public decimal TotalNetInterestPayable { get; set; }
        public decimal TotalTotalIncome { get; set; }
        public decimal TotalSebonCommission { get; set; }
        public decimal TotalNetCommission { get; set; }
        public decimal TotalShareofNI { get; set; }
        public decimal TotalShareofBranch { get; set; }

    }

    public class FDInterestCalculationReferenceBranchDto
    {
        public FdInterestCalculationTotal FdInterestCalculationTotal { get; set; }
        public PagedObject<FDInterestCalculationDetailsDto> FDInterestCalculation { get; set; }
    }
    public class FDInterestCalculationSolo
    {
        public IEnumerable<InterestCalculationSoloDetails> InterestCalculationSoloDetails { get; set; }
        public InterestCalculationSoloSummary InterestCalculationSoloSummary { get; set; }
    }
    public class InterestCalculationSoloDetails
    {
        public int SN { get; set; }
        public string NameofClient { get; set; }
        public decimal InvestmentAmount { get; set; }
        public string PlacementBank { get; set; }
        public DateTime FDOpeningDate { get; set; }
        public string InterestRate { get; set; }
        public DateTime PayableDate { get; set; }
        public string Tenure { get; set; }
        public string AccountwithNabil { get; set; }
        public string FdAccountNumber { get; set; }
        public DateTime InterestStartDate { get; set; }
        public DateTime InterestEndDate { get; set; }
        public int DaysInUptoFDMaturity { get; set; }
        public decimal BankInterestGross { get; set; }
        public decimal BankTDS { get; set; }
        public decimal BankInterestNet { get; set; }
        public string GuranteedReturn { get; set; }
        public string ReferringBranch { get; set; }
        public decimal GrossInterestPayable { get; set; }
        public decimal TDS { get; set; }
        public decimal NetInterestPayable { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal SebonCommission { get; set; }
        public decimal NetCommission { get; set; }
        public decimal ShareofNI { get; set; }
        public decimal ShareofBranch { get; set; }
    }
    public class InterestCalculationSoloSummary
    {
        public decimal PrincipalAmount { get; set; }
        public decimal Interest { get; set; }
        public decimal Total { get; set; }
        public decimal ExitLoad { get; set; }
        public decimal NetPayableNPR { get; set; }
    }





}
