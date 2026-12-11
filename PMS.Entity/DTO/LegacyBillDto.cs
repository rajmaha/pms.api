using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    public class LegacyBillDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string ClientCode { get; set; }

        public string AccountCode { get; set; }

        public string Phone { get; set; }

        public string BuySell { get; set; }

        public string BillNumber { get; set; }

        public string BillDate { get; set; }

        public decimal ShareAmount { get; set; }

        public int ShareQty { get; set; }

        public decimal  SeboCommission { get; set; }

        public decimal CommissionAmount { get; set; }

        public decimal CGT { get; set; }

        public decimal NetPayableAmount { get; set; }

        public decimal NetReceivableAmount { get; set; }

        public decimal DpAmount { get; set; }

        public string ClearanceDate { get; set; }

        public string AmountInWords { get; set; }

        public int BrokerId { get; set; }
        public BrokerDto BrokerDto { get; set; }

        public IEnumerable<BillTransactionDto> BillTransactionDtos { get; set; }
        public decimal RemainingAmount { get; set; }
    }
}
