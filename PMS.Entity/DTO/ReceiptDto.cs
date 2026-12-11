using PMS.Entity.DTO.Transaction;
using PMS.Entity.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class ReceiptDto
    {
        public int Id { get; set; }
        public int PortfolioAccountId { get; set; }
        public DateTime TransactionDate { get; set; }
        public int TransactionTypeId { get; set; }
        public string Remarks { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string BankAccountNo { get; set; }
        public int? BankId { get; set; }
        public string PaidBy { get; set; }
        public int BillId { get; set; }
        public string ReceiptNo { get; set; }
        public string CashReceiptNo { get; set; }
        public string ClientNameCode { get; set; }

        public int? BrokerId { get; set; }

        public bool CreateJournal { get; set; }

    }
}
