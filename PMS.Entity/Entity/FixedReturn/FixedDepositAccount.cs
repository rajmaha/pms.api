using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity.FixedReturn
{
    [Table("FixedDepositAccount")]
    public class FixedDepositAccount: ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        public DateTime AccountOpeningDate { get; set; }
        public DateTime AccountMaturityDate { get; set; }
        [StringLength(maximumLength: 100)]
        public string ReceiptNumber { get; set; }
        [MaxLength(100)]
        public string AccountNumber { get; set; }
        [MaxLength(100)]
        public string InterestAccountNumber { get; set; }
        [MaxLength(100)]
        public string AccountTitles { get; set; }
        public decimal InvestmentAmount { get; set; }
        public float InterestRate { get; set; }
        public float ClientInterestRate { get; set; }

        public float OwnSharePercent { get; set; }
        public float BranchSharePercent { get; set; }
        public float SebonCommissionPercent { get; set; }
        public float TdsPercent { get; set; }

        public int RelationManagerId { get; set; }
        public ApplicationUser RelationManager { get; set; }
        public int ReferringBranchId { get; set; }
        public CompanyBranch ReferringBranch { get; set; }
        public string ReferredBy { get; set; }
        public int BfiForInterestId { get; set; }
        public Bank BfiForInterest { get; set; }
        public int BfiBranchId { get; set; }
        public BankBranch BfiBranch { get; set; }
        public int BfiId { get; set; }
        public BFI BFI { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }

        public ICollection<FDRiskProfiling> FDRiskProfilings { get; set; }
    }
}
