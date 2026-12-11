using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity
{
    public class Broker:ChangeTrackFieldsNew
    {
        public Broker()
        {
            BrokerClientCodes ??= new List<BrokerClientCode>();
        }
        public int BrokerId { get; set; }
        [Required]
        public string BrokerNo { get; set; }
        [MaxLength(250)]
        [Required]
        public string BrokerName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string PanNumber { get; set; }
        public string Fax { get; set; }
        //public string CreatedBy { get; set; }
        //public DateTime CreatedDate { get; set; }
        public int? AccountHeadId { get; set; }
        public AccountHead AccountHead { get; set; }
        public ICollection<BrokerClientCode> BrokerClientCodes { get; set; }
        public ICollection<Contact> Contacts { get; set; }
        public ICollection<DealerOrder> DealerOrders { get; set; }
        public ICollection<FloorsheetImport> FloorsheetImports { get; set; }
        public ICollection<StockTransaction> StockTransactions { get; set; }
        public ICollection<Bill> Bills { get; set; }
    }
}

/*public class ExtraDetailsOfBroker
{
    public string PhoneNumber { get; set; }
    public string PanNumber { get; set; }
    public string Fax { get; set; }
}*/