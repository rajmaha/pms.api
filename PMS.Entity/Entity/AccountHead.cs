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
    [Table("AccountHead")]
    public class AccountHead : ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int AccountTypeId { get; set; }
        public AccountType AccountType { get; set; }
        public string AccountCode { get; set; }
        public int SortOrder { get; set; }
        public bool IsSystem { get; set; }
        public int? ClientId { get; set; }
        public Client Clients { get; set; }
        public int? PortfolioAccountId { get; set; }
        public PortfolioAccount PortfolioAccount { get; set; }
        public ICollection<VoucherDetails> VoucherDetails { get; set; }
        public Broker Broker { get; set; }
    }
}
