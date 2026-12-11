using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity
{
    public class PortfolioTransaction : ChangeTrackFieldsNew
    {
        public PortfolioTransaction()
        {
            PortfolioTransactionCharges ??= new List<PortfolioTransactionCharge>();
        }
        public int Id { get; set; }

        public int PortfolioAccountId { get; set; }
        public PortfolioAccount PortfolioAccount { get; set; }

        public DateTime TransactionDate { get; set; }
        public string TransactionNumber { get; set; }

        [DefaultValue(ReferenceType.Transaction)]
        public ReferenceType ReferenceType { get; set; }
        public string ReferenceNumber { get; set; }

        public int TransactionTypeId { get; set; }
        public TransactionType TransactionType { get; set; }

        [DataType(DataType.MultilineText)]
        public string Remarks { get; set; }

        public CashTransaction CashTransaction { get; set; }
        public StockTransaction StockTransaction { get; set; }

        public ICollection<PortfolioTransactionCharge> PortfolioTransactionCharges { get; set; }

        public JournalEntry JournalEntry { get; set; }
        public JournalEntry ReferencedJournalEntry { get; set; }

        public int? BillId { get; set; }
        public bool? IsEdited { get; set; }
        public Bill Bill { get; set; }

        public Voucher Voucher { get; set; }

    }
}
