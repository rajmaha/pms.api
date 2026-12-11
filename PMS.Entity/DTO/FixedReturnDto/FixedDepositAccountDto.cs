using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO.FixedReturnDto
{
    public class FixedDepositAccountDto
    {
        public int Id { get; set; }
        public DateTime AccountOpeningDate { get; set; }
        public DateTime AccountMaturityDate { get; set; }
        public DateTime? CreatedDate { get; set; }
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
        public string RelationManager { get; set; }
        public int ReferringBranchId { get; set; }
        public string ReferringBranch { get; set; }
        public string ReferredBy { get; set; }
        public int BfiForInterestId { get; set; }
        public string BfiForInterest { get; set; }
        public int BfiBranchId { get; set; }
        public string BfiBranch { get; set; }
        public int BfiId { get; set; }
        public string Bfi { get; set; }
        public int ClientId { get; set; }
        public string Client { get; set; }
        public IEnumerable<FDRiskProfilingDto> FDRiskProfilingDto { get; set; }

    }
}
