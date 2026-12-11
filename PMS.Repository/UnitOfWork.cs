using PMS.Data;
using PMS.Repository.Interfaces;
using PMS.Repository.Repository;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.EntityFrameworkCore.Storage;

namespace PMS.Repository
{

    //TODO: Clean up unit of work
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PMSContext _context;
        private bool _disposed = false;

        public IApplicationRoleRepository ApplicationRoleRepository { get; }
        public IUserStatusRepository UserStatusRepository { get; }
        public IUserRoleRepository UserRoleRepository { get; }
        public IRolePermissionRepository RolePermissionRepository { get; }

        public IMenuItemRepository MenuItemRepository { get; }

        private ICustomerRepository _customerRepository;
        private IAbroadCustomerDetailRepository _abroadCustomerDetailRepository;
        private IAddressRepository _addressRepository;
        private IBankRepository _bankRepository;
        private IOccupationRepository _occupationRepository;
        private IUserDocumentRepository _userDocumentRepository;
        private IInstitutionRepository _institutionRepository;
        private IBrokerRepository _brokerRepository;
        private IPortfolioAccountRepository _portfolioAccountRepository;
        private IPortfolioProductRepository _portfolioProductRepository;
        private ITransactionTypeRepository _transactionTypeRepository;
        private IChargeRateRepository _chargeRateRepository;
        private IChargeRepository _chargeRepository;
        private INomineeRepository _nomineeRepository;
        private IGuardianRepository _guardianRepository;
        private IBankAccountRepository _bankAccountRepository;
        private IOrderMappingRepository _orderMappingRepository;
        private IApplicationUserRepository _applicationUserRepository;
        private ICompanyBranchRepository _companyBranchRepository;
        private IFormStatusRepository _formStatusRepository;
        private IBillPaymentRepository _billPaymentRepository;
        private IBankAssessmentParameterRepository _bankAssessmentParamRepository;
        private IBfiBankAccountRepository _bfiBankAccountRepository;
        private IFiscalYearRepository _fiscalYearRepository;
        private IFiscalPeriodRepository _fiscalPeriodRepository;
        private IUpdateHistoryRepository _updateHistoryRepository;
        private IEmailTemplateRepository _emailTemplateRepository;
        private IAccountTypeRepository _accountTypeRepository;
        private IAccountHeadRepository _accountHeadRepository;
        private IRejectedDetailsRepository _rejectedDetailsRepository;
        private IMeroShareDetailRepository _meroShareDetailRepository;
        private IDeletedHistoryRepository _deletedHistoryRepository;

        private IVoucherRepository _voucherRepository;
        private IVoucherDetailsRepository _voucherDetailsRepository;
        private IChargeClientTypeRepository _chargeClientTypeRepository;
        private IChargeGroupRepository _chargeGroupRepository;
        private IChargePortfolioProductRepository _chargePortfolioProductRepository;
        private IChargeTransactionTypeRepository _chargeTransactionTypeRepository;


        private IPortfolioTransactionChargesRepository _portfolioTransactionChargesRepository;
        private IMarketingUserRepository _marketingUserRepository;
        private IDbContextTransaction transaction;

        public UnitOfWork(PMSContext context,
                          IApplicationRoleRepository userGroupRepository,
                          IUserRoleRepository userRoleRepository,
                          IRolePermissionRepository rolePermissionRepository,
                          IMenuItemRepository menuItemRepository)
        {
            _context = context;
            ApplicationRoleRepository = userGroupRepository;
            UserRoleRepository = userRoleRepository;
            RolePermissionRepository = rolePermissionRepository;
            MenuItemRepository = menuItemRepository;
        }

        private IDistrictRepository _districtRepository;
        private IOccupationTypeRepository _occupationTypeRepository;
        private IRelationshipRepository _relationshipRepository;
        private IProvinceRepository _provinceRepository;
        private IBankBranchRepository _bankBranchRepository;
        private IBusinessTypeRepository _businessTypeRepository;
        private IOccupationDesignationRepository _occupationDesignationRepository;
        private IAnnualIncomeRepository _annualIncomeRepository;
        private IBranchRepository _branchRepository;
        private IPortfolioTransactionRepository _portfolioTransactionRepository;
        private IPortfolioAccountCompanyRepository _portfolioAccountCompanyRepository;
        private ICompanyRepository _companyRepository;

        private ISectorRepository _SectorRepository;
        private IDealerOrderRepository _orderRepository;
        private IContactRepository _contactRepository;
        private IClientRepository _clientRepository;

        private IBrokerClientCodeRepository _brokerClientCodeRepository;
        private IAnnouncementRepository _announcementRepository;

        private IFixedDepositAccountRepository _fixedDepositAccountRepository;

        private IBFIRepository _bFIRepository;

        private IFDLimitRepository _fDLimitRepository;
        private IAppSettingsRepository _appSettingsRepository;
        private IRiskGradingParameterRepository _riskGradingParameterRepository;
        private IFDRiskProfilingRepository _fDRiskProfilingRepository;
        private IRiskGradingParameterDescriptionRepository _riskGradingParameterDescriptionRepository;
        private IMemoTemplateRepository _memoTemplateRepository;
        public IFDLimitRepository FDLimitRepository
        {
            get
            {
                if (_fDLimitRepository == null)
                    _fDLimitRepository = new FDLimitRepository(_context);
                return _fDLimitRepository;
            }
        }


        public IMarketingUserRepository MarketingUserRepository
        {
            get
            {
                if (_marketingUserRepository == null)
                    _marketingUserRepository = new MarketingUserRepository(_context);
                return _marketingUserRepository;
            }
        }

        public IBFIRepository BFIRepository
        {
            get
            {
                if (_bFIRepository == null)
                    _bFIRepository = new BFIRepository(_context);
                return _bFIRepository;
            }
        }

        private IApprovalsRepository _approvalsRepository;
        private IApprovalModuleSettingRepository _approvalModuleSettingRepository;

        public IFixedDepositAccountRepository FixedDepositAccountRepository
        {
            get
            {
                if (_fixedDepositAccountRepository == null)
                    _fixedDepositAccountRepository = new FixedDepositAccountRepository(_context);

                return _fixedDepositAccountRepository;

            }
        }

        IContactRepository IUnitOfWork.ContactRepository
        {
            get
            {
                if (_contactRepository == null)
                    _contactRepository = new ContactRepository(_context);
                return _contactRepository;
            }
        }
        ISectorRepository IUnitOfWork.SectorRepository
        {
            get
            {
                if (_SectorRepository == null)
                    _SectorRepository = new SectorRepository(_context);
                return _SectorRepository;
            }
        }
        private IFloorSheetImportRepository _floorSheetImportRepository;
        private IFloorSheetImportDetailRepository _floorSheetImportDetailRepository;
        private IJournalEntryRepository _journalEntryRepository;
        private IBillRepository _billRepository;
        private IIpoRightShareRepository _ipoRightShareRepository;
        private DepositoryParticipantRepository _depositoryParticipantRepository;

        public IAnnouncementRepository AnnouncementRepository
        {
            get
            {
                if (_announcementRepository == null)
                    _announcementRepository = new AnnouncementRepository(_context);
                return _announcementRepository;
            }
        }

        public ICompanyRepository CompanyRepository
        {
            get
            {
                if (_companyRepository == null)
                    _companyRepository = new CompanyRepository(_context);
                return _companyRepository;
            }
        }

        public IApplicationUserRepository ApplicationUserRepository
        {
            get
            {
                if (_applicationUserRepository == null)
                    _applicationUserRepository = new ApplicationUserRepository(_context);
                return _applicationUserRepository;
            }
        }


        #region repository instantiate
        public ICustomerRepository CustomerRepository
        {
            get
            {
                if (_customerRepository == null)
                    _customerRepository = new CustomerRepository(_context);
                return _customerRepository;
            }
        }

        public IBrokerClientCodeRepository BrokerClientCodeRepository
        {
            get
            {
                if (_brokerClientCodeRepository == null)
                    _brokerClientCodeRepository = new BrokerClientCodeRepository(_context);
                return _brokerClientCodeRepository;
            }
        }

        public IBrokerRepository BrokerRepository
        {
            get
            {
                if (_brokerRepository == null)
                    _brokerRepository = new BrokerRepository(_context);
                return _brokerRepository;

            }
        }

        public IAbroadCustomerDetailRepository AbroadCustomerDetailRepository
        {
            get
            {
                if (_abroadCustomerDetailRepository == null)
                    _abroadCustomerDetailRepository = new AbroadCustomerDetailRepository(_context);
                return _abroadCustomerDetailRepository;

            }
        }

        public IAddressRepository AddressRepository
        {
            get
            {
                if (_addressRepository == null)
                    _addressRepository = new AddressRepository(_context);
                return _addressRepository;

            }
        }


        public IBranchRepository BranchRepository
        {
            get
            {
                if (_branchRepository == null)
                    _branchRepository = new BranchRepository(_context);
                return _branchRepository;
            }
        }

        public IBankRepository BankRepository
        {
            get
            {
                if (_bankRepository == null)
                    _bankRepository = new BankRepository(_context);

                return _bankRepository;
            }
        }

        public IOccupationRepository OccupationRepository
        {
            get
            {
                if (_occupationRepository == null)
                    _occupationRepository = new OccupationRepository(_context);

                return _occupationRepository;
            }
        }

        public IUserDocumentRepository UserDocumentRepository
        {
            get
            {
                if (_userDocumentRepository == null)
                    _userDocumentRepository = new UserDocumentRepository(_context);

                return _userDocumentRepository;
            }
        }

        public IInstitutionRepository InstitutionRepository
        {
            get
            {
                if (_institutionRepository == null)
                    _institutionRepository = new InstitutionRepository(_context);

                return _institutionRepository;
            }
        }

        public IPortfolioProductRepository PortfolioProductRepository
            => (_portfolioProductRepository == null) ? new PortfolioProductRepository(_context) : _portfolioProductRepository;

        public IDistrictRepository DistrictRepository => (_districtRepository == null) ? new DistrictRepository(_context) : _districtRepository;

        public IOccupationTypeRepository OccupationTypeRepository => (_occupationTypeRepository == null) ? new OccupationTypeRepository(_context) : _occupationTypeRepository;

        public IRelationshipRepository RelationshipRepository => (_relationshipRepository == null) ? new RelationshipRepository(_context) : _relationshipRepository;

        public IProvinceRepository ProvinceRepository => (_provinceRepository == null) ? new ProvinceRepository(_context) : _provinceRepository;

        public IBankBranchRepository BankBranchRepository => (_bankBranchRepository == null) ? new BankBranchRepository(_context) : _bankBranchRepository;

        public IBusinessTypeRepository BusinessTypeRepository => (_businessTypeRepository == null) ? new BusinessTypeRepository(_context) : _businessTypeRepository;

        public IOccupationDesignationRepository OccupationDesignationRepository => (_occupationDesignationRepository == null) ? new OccupationDesignationRepository(_context) : _occupationDesignationRepository;

        public IAnnualIncomeRepository AnnualIncomeRepository => (_annualIncomeRepository == null) ? new AnnualIncomeRepository(_context) : _annualIncomeRepository;

        public IChargeRepository ChargeRepository
        {
            get
            {
                if (_chargeRepository == null)
                    _chargeRepository = new ChargeRepository(_context);

                return _chargeRepository;
            }
        }
        public IChargeRateRepository ChargeRateRepository
        {
            get
            {
                if (_chargeRateRepository == null)
                    _chargeRateRepository = new ChargeRateRepository(_context);

                return _chargeRateRepository;
            }
        }
        public ITransactionTypeRepository TransactionTypeRepository
        {
            get
            {
                if (_transactionTypeRepository == null)
                    _transactionTypeRepository = new TransactionTypeRepository(_context);

                return _transactionTypeRepository;
            }
        }
        #endregion repository instantiate

        public IPortfolioAccountRepository PortfolioAccountRepository
            => _portfolioAccountRepository ??= new PortfolioAccountRepository(_context);

        public IPortfolioTransactionRepository PortfolioTransactionRepository
            => _portfolioTransactionRepository ??= new PortfolioTransactionRepository(_context);

        public INomineeRepository NomineeRepository
        {
            get
            {
                if (_nomineeRepository == null)
                    _nomineeRepository = new NomineeRepository(_context);

                return _nomineeRepository;
            }
        }

        public IGuardianRepository GuardianRepository
        {
            get
            {
                if (_guardianRepository == null)
                    _guardianRepository = new GuardianRepository(_context);

                return _guardianRepository;
            }
        }

        public IBankAccountRepository BankAccountRepository
        {
            get
            {
                if (_bankAccountRepository == null)
                    _bankAccountRepository = new BankAccountRepository(_context);

                return _bankAccountRepository;
            }
        }

        public IClientRepository ClientRepository
        {
            get
            {
                if (_clientRepository == null)
                    _clientRepository = new ClientRepository(_context);

                return _clientRepository;
            }
        }

        public IPortfolioAccountCompanyRepository PortfolioAccountCompanyRepository =>
            _portfolioAccountCompanyRepository ??= new PortfolioAccountCompanyRepository(_context);

        public IDealerOrderRepository DealerOrderRepository => _orderRepository ??= new DealerOrderRepository(_context);

        public IFloorSheetImportRepository FloorSheetImportRepository
        => _floorSheetImportRepository ??= new FloorSheetImportRepository(_context);

        public IFloorSheetImportDetailRepository FloorSheetImportDetailRepository
       => _floorSheetImportDetailRepository ??= new FloorSheetImportDetailRepository(_context);

        public IOrderMappingRepository OrderMappingRepository
        {
            get
            {
                if (_orderMappingRepository == null)
                    _orderMappingRepository = new OrderMappingRepository(_context);

                return _orderMappingRepository;
            }
        }

        public IJournalEntryRepository JournalEntryRepository => _journalEntryRepository ??= new JournalEntryRepository(_context);

        public ICompanyBranchRepository CompanyBranchRepository
        {
            get
            {
                if (_companyBranchRepository == null)
                    _companyBranchRepository = new CompanyBranchRepository(_context);

                return _companyBranchRepository;
            }
        }

        public IFormStatusRepository FormStatusRepository
        {
            get
            {
                if (_formStatusRepository == null)
                    _formStatusRepository = new FormStatusRepository(_context);

                return _formStatusRepository;
            }
        }

        public IBillRepository BillRepository => _billRepository ??= new BillRepository(_context);

        public IApprovalsRepository ApprovalsRepository
        {
            get
            {
                if (_approvalsRepository == null)
                    _approvalsRepository = new ApprovalsRepository(_context);

                return _approvalsRepository;
            }
        }

        public IApprovalModuleSettingRepository ApprovalModuleSettingRepository => _approvalModuleSettingRepository ??= new ApprovalModuleSettingRepository(_context);

        public IBillPaymentRepository BillPaymentRepository
        {
            get
            {
                if (_billPaymentRepository == null)
                    _billPaymentRepository = new BillPaymentRepository(_context);

                return _billPaymentRepository;
            }
        }

        public IBankAssessmentParameterRepository BankAssessmentParameterRepository => _bankAssessmentParamRepository ??= new BankAssessmentParameterRepository(_context);

        public IBfiBankAccountRepository BFIBankRepository => _bfiBankAccountRepository ??= new BFIBankAccountRepository(_context);

        public IFiscalYearRepository FiscalYearRepository
        {
            get
            {
                if (_fiscalYearRepository == null)
                    _fiscalYearRepository = new FiscalYearRepository(_context);

                return _fiscalYearRepository;
            }
        }

        public IFiscalPeriodRepository FiscalPeriodRepository
        {
            get
            {
                if (_fiscalPeriodRepository == null)
                    _fiscalPeriodRepository = new FiscalPeriodRepository(_context);

                return _fiscalPeriodRepository;
            }
        }
        public IUpdateHistoryRepository UpdateHistoryRepository => _updateHistoryRepository ??= new UpdateHistoryRepository(_context);
        public IEmailTemplateRepository EmailTemplateRepository => _emailTemplateRepository ??= new EmailTemplateRepository(_context);
        public IAccountTypeRepository AccountTypeRepository
        {
            get
            {
                if (_accountTypeRepository == null)
                    _accountTypeRepository = new AccountTypeRepository(_context);

                return _accountTypeRepository;
            }
        }

        public IAccountHeadRepository AccountHeadRepository
        {
            get
            {
                if (_accountHeadRepository == null)
                    _accountHeadRepository = new AccountHeadRepository(_context);

                return _accountHeadRepository;
            }
        }

        public IVoucherRepository VoucherRepository
        {
            get
            {
                if (_voucherRepository == null)
                    _voucherRepository = new VoucherRepository(_context);
                return _voucherRepository;
            }
        }

        public IVoucherDetailsRepository VoucherDetailsRepository
        {
            get
            {
                if (_voucherDetailsRepository == null)
                    _voucherDetailsRepository = new VoucherDetailsRepository(_context);
                return _voucherDetailsRepository;
            }
        }

        public IPortfolioTransactionChargesRepository PortfolioTransactionChargesRepository
        {
            get
            {
                if (_portfolioTransactionChargesRepository == null)
                    _portfolioTransactionChargesRepository = new PortfolioTransactionChargesRepository(_context);

                return _portfolioTransactionChargesRepository;
            }
        }
        public IRejectedDetailsRepository RejectedDetailsRepository => _rejectedDetailsRepository ??= new RejectedDetailsRepository(_context);

        public IIpoRightShareRepository IpoRightShareRepository => _ipoRightShareRepository ??= new IpoRightShareRepository(_context);

        public IMeroShareDetailRepository MeroShareDetailRepository => _meroShareDetailRepository ??= new MeroshareDetailRepository(_context);

        public IDeletedHistoryRepository DeletedHistoryRepository => _deletedHistoryRepository ??= new DeletedHistoryRepository(_context);

        public IChargeTransactionTypeRepository ChargeTransactionTypeRepository => _chargeTransactionTypeRepository ??= new ChargeTransactionTypeRepository(_context);
        public IChargeClientTypeRepository ChargeClientTypeRepository => _chargeClientTypeRepository ??= new ChargeClientTypeRepository(_context);
        public IChargeGroupRepository ChargeGroupRepository => _chargeGroupRepository ??= new ChargeGroupRepository(_context);
        public IChargePortfolioProductRepository ChargePortfolioProductRepository => _chargePortfolioProductRepository ??= new ChargePortfolioProductRepository(_context);
        public IDepositoryParticipantRepository DepositoryParticipantRepository => _depositoryParticipantRepository ??= new DepositoryParticipantRepository(_context);

        public IAppSettingsRepository AppSettingsRepository
        {
            get
            {
                if (_appSettingsRepository == null)
                    _appSettingsRepository = new AppSettingsRepository(_context);
                return _appSettingsRepository;
            }
        }

        public IRiskGradingParameterRepository RiskGradingParameterRepository => _riskGradingParameterRepository ??= new RiskGradingParameterRepository(_context);
        public IFDRiskProfilingRepository FDRiskProfilingRepository => _fDRiskProfilingRepository ??= new FDRiskProfilingRepository(_context);
        public IRiskGradingParameterDescriptionRepository RiskGradingParameterDescriptionRepository => _riskGradingParameterDescriptionRepository ??= new RiskGradingParameterDescriptionRepository(_context);
        public IMemoTemplateRepository MemoTemplateRepository => _memoTemplateRepository ??= new MemoTemplateRepository(_context);

        public async Task<int> SaveAsync()
       => await _context.SaveChangesAsync();


        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this._disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public IDbContextTransaction CurrentTransaction => transaction;

        public async Task BeginTransactionAsync()
        {
            transaction ??= await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await transaction?.CommitAsync();
        }

        public async Task RollbackAsync()
        {
            await transaction?.RollbackAsync();
        }
    }
}
