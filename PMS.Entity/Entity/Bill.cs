using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity
{
    [Table("Bill")]
    public class Bill : ChangeTrackFieldsNew
    {
        public Bill()
        {
            PortfolioTransactions ??= new List<PortfolioTransaction>();
            BillPayments ??= new List<BillPayment>();
        }
        public int Id { get; set; }
        public DateTime BillDate { get; set; }
        public string BillNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal DpAmount { get; set; }
        public int TotalQuantity { get; set; }
        public decimal SeboCommissionAmount { get; set; }
        public decimal BrokerCommissionAmount { get; set; }
        public decimal CGTAmount { get; set; }
        
        public StockDirection StockDirection { get; set; }
        public int PortfolioAccountId { get; set; }
        public PortfolioAccount PortfolioAccount { get; set; }

        public int? BrokerId { get; set; }
        public Broker Broker { get; set; }
        
        public BillStatus BillStatus { get; set; }


        public ICollection<PortfolioTransaction> PortfolioTransactions { get; set; }
        public ICollection<BillPayment> BillPayments { get; set; }
    }
}
