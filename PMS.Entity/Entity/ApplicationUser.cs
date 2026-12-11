using Microsoft.AspNetCore.Identity;
using PMS.Entity.Entity.FixedReturn;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.Entity
{
    public class ApplicationUser
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [MaxLength(256)]
        public string LoginName { get; set; }

        public int StatusId { get; set; }
        [ForeignKey(nameof(StatusId))]
        public UserStatus Status { get; set; }


        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public IdentityUser User { get; set; }

        public DateTime CreatedOn { get; set; }

        public int? RererenceUserId { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
        public Client Client { get; set; }
        public ICollection<Marketing.User> MarketingUser { get; set; }

        public ICollection<FixedDepositAccount> FixedDepositAccounts { get; set; }


        public ICollection<Client> ClientCreatedByUsers { get; set; }
        public ICollection<Client> ClientApprovedByUsers { get; set; }
        public ICollection<Client> ClientChangedByUsers { get; set; }
        public ICollection<PortfolioAccount> PortfolioAccountCreatedByUsers { get; set; }
        public ICollection<PortfolioAccount> PortfolioAccountApprovedByUsers { get; set; }
        public ICollection<PortfolioAccount> PortfolioAccountChangedByUsers { get; set; }
        public ICollection<TransactionType> TransactionTypeCreatedByUsers { get; set; }
        public ICollection<TransactionType> TransactionTypeApprovedByUsers { get; set; }
        public ICollection<TransactionType> TransactionTypeChangedByUsers { get; set; }

        public ICollection<UpdateHistory> UpdateHistory { get; set; }
        public ICollection<RejectedDetails> RejectedDetails { get; set; }

        public ICollection<Approvals> ApprovalApprovedByUsers { get; set; }


        public ICollection<DeletedHistory> DeleteHistory { get; set; }

        public ICollection<AccountHead> AccountHeadCreatedByUsers { get; set; }
        public ICollection<AccountHead> AccountHeadApprovedByUsers { get; set; }
        public ICollection<AccountHead> AccountHeadChangedByUsers { get; set; }

        public ICollection<AccountType> AccountTypeCreatedByUsers { get; set; }
        public ICollection<AccountType> AccountTypeApprovedByUsers { get; set; }
        public ICollection<AccountType> AccountTypeChangedByUsers { get; set; }

        public ICollection<Announcement> AnnouncementCreatedByUsers { get; set; }
        public ICollection<Announcement> AnnouncementApprovedByUsers { get; set; }
        public ICollection<Announcement> AnnouncementChangedByUsers { get; set; }


        public ICollection<Bill> BillCreatedByUsers { get; set; }
        public ICollection<Bill> BillApprovedByUsers { get; set; }
        public ICollection<Bill> BillChangedByUsers { get; set; }

        public ICollection<BillPayment> BillPaymentCreatedByUsers { get; set; }
        public ICollection<BillPayment> BillPaymentApprovedByUsers { get; set; }
        public ICollection<BillPayment> BillPaymentChangedByUsers { get; set; }

        public ICollection<Broker> BrokerCreatedByUsers { get; set; }
        public ICollection<Broker> BrokerApprovedByUsers { get; set; }
        public ICollection<Broker> BrokerChangedByUsers { get; set; }

        public ICollection<BrokerClientCode> BrokerClientCodeCreatedByUsers { get; set; }
        public ICollection<BrokerClientCode> BrokerClientCodeApprovedByUsers { get; set; }
        public ICollection<BrokerClientCode> BrokerClientCodeChangedByUsers { get; set; }

        public ICollection<Charge> ChargeCreatedByUsers { get; set; }
        public ICollection<Charge> ChargeApprovedByUsers { get; set; }
        public ICollection<Charge> ChargeChangedByUsers { get; set; }

        public ICollection<ChargeRate> ChargeRateCreatedByUsers { get; set; }
        public ICollection<ChargeRate> ChargeRateApprovedByUsers { get; set; }
        public ICollection<ChargeRate> ChargeRateChangedByUsers { get; set; }

        public ICollection<Company> CompanyCreatedByUsers { get; set; }
        public ICollection<Company> CompanyApprovedByUsers { get; set; }
        public ICollection<Company> CompanyChangedByUsers { get; set; }

        public ICollection<FloorsheetImportDetail> FloorSheetCreatedByUsers { get; set; }
        public ICollection<FloorsheetImportDetail> FloorSheetApprovedByUsers { get; set; }
        public ICollection<FloorsheetImportDetail> FloorSheetChangedByUsers { get; set; }

        public ICollection<PortfolioProduct> PortfolioProductCreatedByUsers { get; set; }
        public ICollection<PortfolioProduct> PortfolioProductApprovedByUsers { get; set; }
        public ICollection<PortfolioProduct> PortfolioProductChangedByUsers { get; set; }

        public ICollection<PortfolioTransaction> PortfolioTransactionCreatedByUsers { get; set; }
        public ICollection<PortfolioTransaction> PortfolioTransactionApprovedByUsers { get; set; }
        public ICollection<PortfolioTransaction> PortfolioTransactionChangedByUsers { get; set; }

        public ICollection<Voucher> VoucherCreatedByUsers { get; set; }
        public ICollection<Voucher> VoucherApprovedByUsers { get; set; }
        public ICollection<Voucher> VoucherChangedByUsers { get; set; }

        public ICollection<VoucherDetails> VoucherDetailsCreatedByUsers { get; set; }
        public ICollection<VoucherDetails> VoucherDetailsApprovedByUsers { get; set; }
        public ICollection<VoucherDetails> VoucherDetailsChangedByUsers { get; set; }


        public ICollection<OrderMapping> OrderMappingCreatedByUsers { get; set; }
        public ICollection<OrderMapping> OrderMappingApprovedByUsers { get; set; }
        public ICollection<OrderMapping> OrderMappingChangedByUsers { get; set; }

        public ICollection<BankAssessmentParameter> BankAssessmentCreatedByUsers { get; set; }
        public ICollection<BankAssessmentParameter> BankAssessmentApprovedByUsers { get; set; }
        public ICollection<BankAssessmentParameter> BankAssessmentChangedByUsers { get; set; }



        public ICollection<FixedDepositAccount> FixedDepositAccountCreatedByUsers { get; set; }
        public ICollection<FixedDepositAccount> FixedDepositAccountApprovedByUsers { get; set; }
        public ICollection<FixedDepositAccount> FixedDepositAccountChangedByUsers { get; set; }


        public ICollection<BFIBankAccount> BFIBankAccountCreatedByUsers { get; set; }
        public ICollection<BFIBankAccount> BFIBankAccountApprovedByUsers { get; set; }
        public ICollection<BFIBankAccount> BFIBankAccountChangedByUsers { get; set; }


    }
}
