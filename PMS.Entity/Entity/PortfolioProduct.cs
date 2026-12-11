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
    [Table("PortfolioProduct")]
    public class PortfolioProduct : ChangeTrackFieldsNew
    {
        public int Id { get; set; }
        [MaxLength(10)]
        public string ProductAlias { get; set; }
        [Required]
        [MaxLength(50)]
        public string ProductName { get; set; }
        [Required]
        [Column(TypeName = "money")]
        public decimal MinimunInvestmentAmount { get; set; }
        [Required]
        public int MinimunInvestmentMonth { get; set; }
        public float Stock { get; set; }
        public float Bond { get; set; }
        public float Tbills { get; set; }
        public float FixedDeposit { get; set; }
        public float Cash { get; set; }
        public float HurdleRate { get; set; }
        [Required]
        public bool Discretionary { get; set; }
        public int? AccountTypeId { get; set; }
        public AccountType AccountType { get; set; }
        public ICollection<ChargePortfolioProduct> ChargePortfolioProducts { get; set; }
        public ICollection<PortfolioAccount> PortfolioAccounts { get; set; }
       
    }
}
