using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity
{
    public class PortfolioAccount : ChangeTrackFieldsNew
    {
        public PortfolioAccount()
        {
            PortfolioAccountCompanies ??= new List<PortfolioAccountCompany>();
        }
        public int Id { get; set; }
        public string PortfolioAccountNumber { get; set; }

        [Column(TypeName = "money")]
        public decimal AvailableAmount { get; set; }
        public decimal InvestmentAmount { get; set; }
        public decimal StockDepositAmount { get; set; }

        public int InvestmentMonth { get; set; }

        public float HurdleRate { get; set; }

        public float DefaultHurdleRate { get; set; }

        public DateTime CommencementDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        public string Referrer { get; set; }

        public decimal Receivable { get; set; }
        public decimal Payable { get; set; }
        public float Amc { get; set; }

        public int PortfolioProductId { get; set; }
        public PortfolioProduct PortfolioProduct { get; set; }
        public int ResourceManagerId { get; set; }
        public ApplicationUser ResourceManager { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }

        public ChargeDeductionType ChargeDeductionType { get; set; }
        public AccountHead AccountHead { get; set; }

        public ICollection<PortfolioTransaction> PortfolioTransactions { get; set; }
        public ICollection<OrderMapping> OrderMappings { get; set; }
        public ICollection<DealerOrder> DealerOrders { get; set; }
        public ICollection<PortfolioAccountCompany> PortfolioAccountCompanies { get; set; }
        public ICollection<Bill> Bills { get; set; }
        public ICollection<IpoRightShare> IpoRightShares { get; set; }

    }
}
