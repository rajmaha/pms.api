using PMS.Entity.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity
{

    public class FloorsheetImportDetail: ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string ClientCode { get; set; }
        public string StockSymbol { get; set; }
        public string TransactionNumber { get; set; }
        public DateTime DateBS { get; set; }
        public DateTime DateAD { get; set; }
        public string ShareType { get; set; }
        public uint Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal CommissionAmount { get; set; }
        public uint CoQty { get; set; }
        public string Status { get; set; }
        public int BrokerNumber { get; set; }
        
        public int FloorsheetImportId { get; set; }
        public FloorsheetImport FloorsheetImport { get; set; }
        public OrderMapping OrderMapping { get; set; }
    }
}
