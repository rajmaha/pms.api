using PMS.Entity.Entity.FixedReturn;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Entity.Entity
{
    [Table("Bank")]
    public class Bank
    {
        public int Id { get; set; }
        [MaxLength(150)]
        public string BankName { get; set; }
        public int BankCode { get; set; }
        [MaxLength(1)]
        public string BankClass { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }

        public BankAssessmentParameter BankAssessmentParameter { get; set; }

        public ICollection<BankBranch> Branches { get; set; }

        public ICollection<BankAccount> BankAccounts { get; set; }
        public ICollection<BillPayment> BillPayments { get; set; }
        public ICollection<FixedDepositAccount> BfiInterestFixedDepositAccounts { get; set; }
        public ICollection<BFIBankAccount> BFIBankAccounts { get; set; }

        public BFI Bfi;
    }
}