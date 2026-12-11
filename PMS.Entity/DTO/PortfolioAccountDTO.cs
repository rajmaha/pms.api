using PMS.Entity.DTO.Transaction;
using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class PortfolioAccountDTO
    {
        public int Id { get; set; }

        public string PortfolioAccountNumber { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public ClientType ClientType { get; set; }
        public decimal AvailableAmount { get; set; }
        public decimal InvestmentAmount { get; set; }
        public decimal StockDepositAmount { get; set; }

        public int InvestmentMonth { get; set; }

        public float HurdleRate { get; set; }

        public float DefaultHurdleRate { get; set; }
        public float Amc { get; set; }

        public DateTime CommencementDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public int PortfolioProductId { get; set; }
        public string PortfolioProductName { get; set; }

        public string Referrer { get; set; }
        public bool Discretionary { get; set; }

        public int ResourceManagerId { get; set; }
        public string ResourceManagerName { get; set; }
        public decimal Receivable { get; set; }
        public decimal Payable { get; set; }

        public ChargeDeductionType ChargeDeductionType { get; set; }
       // public int AccountHeadId { get; set; }
        public IEnumerable<TransactionDto> Transactions { get; set; }
        public IEnumerable<PortfolioTransactionChargeDTO> PortfolioTransactionCharges { get; set; }
    }

    public class PortfolioAccountUpDTO
    {
        public int Id { get; set; }
    }



}
