using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PMS.Entity.Entity;
using PMS.Entity.DTO;
using PMS.Entity.EntityConfiguration;
using PMS.Entity.Entity.FixedReturn;
using System.Linq;
using PMS.Entity.Model;

#nullable disable

namespace PMS.Data
{
    public partial class PMSContext : IdentityDbContext<IdentityUser,
                                                        ApplicationRole,
                                                        string,
                                                        IdentityUserClaim<string>,
                                                        ApplicationUserRole,
                                                        IdentityUserLogin<string>,
                                                        IdentityRoleClaim<string>,
                                                        IdentityUserToken<string>>
    {

        public PMSContext(DbContextOptions<PMSContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region MenuItem TaskAction and Role related relationship configs -SA
            modelBuilder.ApplyConfiguration(new RoleMenuItemTaskActionConfiguration());
            modelBuilder.ApplyConfiguration(new UserStatusConfiguration());
            modelBuilder.ApplyConfiguration(new MenuItemTaskActionConfiguration());
            modelBuilder.ApplyConfiguration(new RoleMenuItemTaskActionConfiguration());
            #endregion

            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new AddressConfiguration());
            modelBuilder.ApplyConfiguration(new GuardianConfiguration());
            modelBuilder.ApplyConfiguration(new NomineeConfiguration());
            modelBuilder.ApplyConfiguration(new OccupationConfiguration());
            modelBuilder.ApplyConfiguration(new BankBranchConfiguration());
            modelBuilder.ApplyConfiguration(new BankConfiguration());
            modelBuilder.ApplyConfiguration(new AbroadCustomerDetailConfiguration());
            modelBuilder.ApplyConfiguration(new BrokerConfiguration());
            modelBuilder.ApplyConfiguration(new InstitutionConfiguration());
            modelBuilder.ApplyConfiguration(new PortfolioAccountConfiguration());
            modelBuilder.ApplyConfiguration(new PortfolioTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new StockTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ChargeTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ChargeRateConfiguration());
            modelBuilder.ApplyConfiguration(new PortfolioAccountCompanyConfiguration());
            modelBuilder.ApplyConfiguration(new SectorConfiguration());
            modelBuilder.ApplyConfiguration(new PortfolioTransactionChargeConfiguraiton());
            modelBuilder.ApplyConfiguration(new OrderMappingConfiguration());
            modelBuilder.ApplyConfiguration(new FloorsheetImportConfiguration());
            modelBuilder.ApplyConfiguration(new ContactConfiguration());
            modelBuilder.ApplyConfiguration(new JournalEntryConfiguration());
            modelBuilder.ApplyConfiguration(new ClientConfiguration());
            modelBuilder.ApplyConfiguration(new AnnouncementConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionTypeConfiguration());
            modelBuilder.ApplyConfiguration(new FixedDepositAccountConfiguration());
            modelBuilder.ApplyConfiguration(new BFIConfiguration());
            modelBuilder.ApplyConfiguration(new FDLimitConfiguration());
            modelBuilder.ApplyConfiguration(new FiscalYearConfiguration());
            modelBuilder.ApplyConfiguration(new UpdateHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new RejectedDetailsConfiguration());
            modelBuilder.ApplyConfiguration(new VoucherConfiguration());

            modelBuilder.ApplyConfiguration(new AnnouncementConfiguration());

            modelBuilder.ApplyConfiguration(new ApprovalModuleConfiguration());
            //    modelBuilder.ApplyConfiguration(new ApprovalRoleConfiguration());
            modelBuilder.ApplyConfiguration(new ApprovalConfiguration());
            modelBuilder.ApplyConfiguration(new MeroShareDetailConfiguration());
            modelBuilder.ApplyConfiguration(new BillPaymentConfiguration());
            modelBuilder.ApplyConfiguration(new BillConfiguration());
            modelBuilder.ApplyConfiguration(new AccountHeadConfiguration());
            modelBuilder.ApplyConfiguration(new AccountTypeConfiguration());
            modelBuilder.ApplyConfiguration(new VoucherDetailsConfiguration());
            modelBuilder.ApplyConfiguration(new DeleteHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new ChargeConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyConfiguration());
            modelBuilder.ApplyConfiguration(new FloorSheetImportDetailConfiguration());
            modelBuilder.ApplyConfiguration(new PortfolioProductConfiguration());
            modelBuilder.ApplyConfiguration(new BrokerClientCodeConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());
            modelBuilder.ApplyConfiguration(new RiskGradingParameterDescriptionConfiguration());
            modelBuilder.ApplyConfiguration(new FDRiskProfilingConfiguration());
            modelBuilder.ApplyConfiguration(new BankAssessmentParameterConfiguration());
            modelBuilder.ApplyConfiguration(new BFIBankAccountConfiguration());

            //default value configuration for IsActive
            foreach (var entityType in modelBuilder.Model.GetEntityTypes()
            .Where(t => t.ClrType.IsSubclassOf(typeof(ChangeTrackFieldsNew))))
            {
                modelBuilder.Entity( entityType.Name,x =>{x.Property("IsActive").HasDefaultValue(true);});
            }



        }

        #region DbSet
        public DbSet<Customer> Customer { get; set; }
        public DbSet<BankAccount> BankAccount { get; set; }
        public DbSet<Address> Address { get; set; }
        public DbSet<Occupation> Occupation { get; set; }
        public DbSet<UserDocument> UserDocument { get; set; }
        public DbSet<Province> Province { get; set; }
        public DbSet<District> District { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<AbroadCustomerDetail> AbroadCustomerDetail { get; set; }
        public DbSet<AnnualIncome> AnnualIncome { get; set; }
        public DbSet<BusinessType> BusinessType { get; set; }
        public DbSet<CompanyBranch> CompanyBranch { get; set; }
        public DbSet<OccupationDesignation> OccupationDesignation { get; set; }
        public DbSet<OccupationType> OccupationType { get; set; }
        public DbSet<Relationship> Relationship { get; set; }
        public DbSet<Guardian> Guardian { get; set; }
        public DbSet<EmailTemplate> EmailTemplate { get; set; }
        public DbSet<Nominee> Nominee { get; set; }
        public DbSet<FormStatus> FormStatus { get; set; }
        public DbSet<AppSettings> AppSettings { get; set; }
        public DbSet<Bank> Bank { get; set; }
        public DbSet<BankBranch> BankBranch { get; set; }
        public DbSet<Institution> Institution { get; set; }
        public DbSet<LegalStatus> LegalStatus { get; set; }
        public DbSet<PortfolioProduct> PortfiloProduct { get; set; }
        public DbSet<Branch> Branch { get; set; }
        public DbSet<Broker> Broker { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<TaskAction> TaskActions { get; set; }
        public DbSet<UserStatus> UserStatus { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<MenuItemTaskAction> MenuItemTaskActions { get; set; }
        public DbSet<RoleMenuItemTaskAction> RoleMenuItemTaskActions { get; set; }
        public DbSet<ChargeRate> ChargeRate { get; set; }
        public DbSet<Charge> Charge { get; set; }
        public DbSet<TransactionType> TransactionType { get; set; }
        public DbSet<PortfolioAccount> PortfolioAccounts { get; set; }
        public DbSet<PortfolioTransaction> PortfolioTransactions { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<CashTransaction> CashTransactions { get; set; }
        public DbSet<PortfolioTransactionCharge> PortfolioTransactionCharges { get; set; }
        public DbSet<PortfolioAccountCompany> PortfolioAccountCompanies { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<Sector> Sector { get; set; }
        public DbSet<DealerOrder> DealerOrder { get; set; }
        public DbSet<PriceType> PriceType { get; set; }
        public DbSet<FloorsheetImportDetail> FloorsheetImportDetail { get; set; }
        public DbSet<FloorsheetImport> FloorsheetImport { get; set; }
        public DbSet<OrderMapping> OrderMapping { get; set; }
        public DbSet<BrokerClientCode> BrokerClientCode { get; set; }
        public DbSet<Contact> Contact { get; set; }
        public DbSet<JournalEntry> JournalEntry { get; set; }
        public DbSet<Client> Client { get; set; }
        public DbSet<Bill> Bill { get; set; }
        public DbSet<Announcement> Announcement { get; set; }
        public DbSet<BFIBankAccount> BFIBankAccount { get; set; }

        public DbSet<FixedDepositAccount> FixedDepositAccount { get; set; }
        public DbSet<BFI> Bfi { get; set; }
        public DbSet<FDLimit> FDLimit { get; set; }

        public DbSet<FiscalYear> FiscalYear { get; set; }

        public DbSet<FiscalPeriod> FiscalPeriod { get; set; }
        public DbSet<UpdateHistory> UpdateHistory { get; set; }
        public DbSet<AccountHead> AccountHead { get; set; }

        public DbSet<ApprovalModuleSetting> ApprovalModuleSetting { get; set; }
        //  public DbSet<ApprovalRoleSetting> ApprovalRoleSettings { get; set; }
        public DbSet<Approvals> Approvals { get; set; }
        public DbSet<IpoRightShare> IpoRightShare { get; set; }
        public DbSet<IpoRightShareAllotment> IpoRightShareAllotment { get; set; }
        public DbSet<MeroShareDetail> MeroShareDetail { get; set; }
        public DbSet<DepositoryParticipant> DepositoryParticipant { get; set; }
        public DbSet<BillPayment> BillPayment { get; set; }
        public DbSet<DeletedHistory> DeletedHistory { get; set; }

        public DbSet<RiskGradingParameter> RiskGradingParameter { get; set; }
        public DbSet<RiskLevel> RiskLevel { get; set; }
        public DbSet<RiskGradingParameterDescription> RiskGradingParameterDescription { get; set; }

        public DbSet<FDRiskProfiling> FDRiskProfiling { get; set; }
        public DbSet<ChargeGroup> ChargeGroup { get; set; }
        public DbSet<ChargeClientType> ChargeClientType { get; set; }
        public DbSet<ChargeTransactionType> ChargeTransactionType { get; set; }
        public DbSet<ChargePortfolioProduct> ChargePortfolioProduct { get; set; }
        public DbSet<Template> Template { get; set; }
        #endregion

    }
}
