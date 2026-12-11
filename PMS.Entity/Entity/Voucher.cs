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
    [Table("Voucher")]
    public class Voucher : ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        public int FiscalYearId { get; set; }
        public FiscalYear FiscalYear { get; set; }
        public string ReferenceNo { get; set; }
        public string VoucherNo { get; set; }
        public decimal Amount { get; set; }
        public TransactionNature JournalVoucherType { get; set; }
        public string Remarks { get; set; }
        [Required]
        public DateTime TransactionDate { get; set; }
        public ICollection<VoucherDetails> VoucherDetails { get; set; }
        public int ResponseVoucherId { get; set; }
        public int? PortfolioTransactionId { get; set; }
        public PortfolioTransaction PortfolioTransaction { get; set; }
    }
}
