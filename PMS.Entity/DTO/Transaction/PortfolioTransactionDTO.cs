using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO.Transaction
{
    public class PortfolioTransactionDTO
    {
        public PortfolioTransactionDTO()
        {
            PortfolioTransactionChargesDTOs ??= new List<PortfolioTransactionChargeDTO>();
        }
        public int Id { get; set; }
        public int PortfolioAccountId { get; set; }
        public PortfolioAccountDTO PortfolioAccountDTO { get; set; }
        public DateTime TransactionDate { get; set; }
        public int TransactionTypeId { get; set; }
        public TransactionTypeDto TransactionTypeDto { get; set; }
        [DataType(DataType.MultilineText)]
        public string Remarks { get; set; }
        public string TransactionNumber { get; set; }
        public string VoucherNumber { get; set; }

        public ReferenceType ReferenceType { get; set; }
        public string ReferenceNumber { get; set; }
        public string EditRemarks { get; set; }
        public bool IsVoucher { get; set; }
        public bool? IsEdited { get; set; }
        public StockTransactionDTO StockTransactionDTO { get; set; }
        public CashTransactionDto CashTransactionDTO { get; set; }
        public IList<PortfolioTransactionChargeDTO> PortfolioTransactionChargesDTOs { get; set; }
    }
}
