using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class ChargeCalculationDto
    {
        public int PortfolioAccountId { get; set; }
        public int  PortfolioProductId { get; set; }
        public int ChargeId { get; set; }
        public string ChargeName { get; set; }
        public ClientType ClientType { get; set; }
        public int TransactionTypeId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountForCharge { get; set; }
        public DateTime ChargeFrom { get; set; }
        public DateTime ChargeTo { get; set; }
        public decimal ChargeRate { get; set; }
        public decimal ChargeAmount { get; set; }
        public int ChargeRateId { get; set; }
        public int PortfolioTransactionId { get;set; }
        public ChargeDeductionType ChargeDeductionType { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public float AmcRate { get; set; }
        public ChargeType ChargeType { get; set; }
    }
}
