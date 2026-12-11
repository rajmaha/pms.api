using PMS.Entity.Entity.FixedReturn;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Input;

namespace PMS.Entity.Entity
{
    [Table("Client")]
    public class Client : ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        public string ClientAccountNo { get; set; }
        public bool IsValidated { get; set; }

        public ClientType ClientType { get; set; }
        public int? ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public int? StatusId { get; set; }
        public FormStatus FormStatus { get; set; }

        public Customer Customer { get; set; }
        public Institution Institution { get; set; }
        public ICollection<Bill> Bills { get; set; }
        public ICollection<MeroShareDetail> MeroShareDetails { get; set; }
        public ICollection<FixedDepositAccount> FixedDepositAccounts { get; set; }
        public ICollection<AccountHead> AccountHeads{ get; set; }
        public ICollection<VoucherDetails> VoucherDetails { get; set; }
        public ICollection<PortfolioAccount> PortfolioAccounts { get; set; }
        public ICollection<BrokerClientCode> BrokerClientCodes { get; set; }
    }
}
