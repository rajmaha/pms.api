using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Entity.Entity
{
    [Table("BillPayment")]
    public class BillPayment : ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string BankAccountNo { get; set; }
        public int? BankId { get; set; }
        public Bank Bank { get; set; }
        public int BillId { get; set; }
        public Bill Bill { get; set; }
        public string ReceiptNo { get; set; }
        public string CashReceiptNo { get; set; }
        public string PaidBy { get; set; }
        public bool? CreateJournal { get; set; }

            //public int PortfolioTransactionId { get; set; }
            //public PortfolioTransaction PortfolioTransaction { get; set; }
        }
    }

