using Microsoft.EntityFrameworkCore.Storage;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository
{
    public interface IUnitOfWork
    {
        public IApplicationRoleRepository ApplicationRoleRepository { get; }
        public IUserStatusRepository UserStatusRepository { get; }
        public IRolePermissionRepository RolePermissionRepository { get; }
        public IUserRoleRepository UserRoleRepository { get; }
        public IMenuItemRepository MenuItemRepository { get; }

        public IBrokerRepository BrokerRepository { get; }
        public ICustomerRepository CustomerRepository { get; }
        public IAbroadCustomerDetailRepository AbroadCustomerDetailRepository { get; }
        public IAddressRepository AddressRepository { get; }
        public IBankRepository BankRepository { get; }
        public IOccupationRepository OccupationRepository { get; }
        public IUserDocumentRepository UserDocumentRepository { get; }
        public IInstitutionRepository InstitutionRepository { get; }
        public IPortfolioProductRepository PortfolioProductRepository { get; }
        public IDistrictRepository DistrictRepository { get; }
        public IOccupationTypeRepository OccupationTypeRepository { get; }
        public IRelationshipRepository RelationshipRepository { get; }
        public IProvinceRepository ProvinceRepository { get; }
        public IBankBranchRepository BankBranchRepository { get; }

        public IBankAssessmentParameterRepository BankAssessmentParameterRepository { get; }

        public IBfiBankAccountRepository BFIBankRepository { get; }

        public IBusinessTypeRepository BusinessTypeRepository { get; }
        public IOccupationDesignationRepository OccupationDesignationRepository { get; }
        public IAnnualIncomeRepository AnnualIncomeRepository { get; }
        public ICompanyRepository CompanyRepository { get; }
        public ISectorRepository SectorRepository { get; }
        public IContactRepository ContactRepository { get; }

        public IChargeRepository ChargeRepository { get; }
        public IChargeRateRepository ChargeRateRepository { get; }
        public ITransactionTypeRepository TransactionTypeRepository { get; }
        public IPortfolioAccountCompanyRepository PortfolioAccountCompanyRepository { get; }
        public IPortfolioAccountRepository PortfolioAccountRepository { get; }
        IPortfolioTransactionRepository PortfolioTransactionRepository { get; }
        public INomineeRepository NomineeRepository { get; }
        public IGuardianRepository GuardianRepository { get; }
        public IBankAccountRepository BankAccountRepository { get; }
        public IDealerOrderRepository DealerOrderRepository { get; }
        public IFloorSheetImportRepository FloorSheetImportRepository { get; }
        public IFloorSheetImportDetailRepository FloorSheetImportDetailRepository { get; }

        public IBrokerClientCodeRepository BrokerClientCodeRepository { get; }
        public IOrderMappingRepository OrderMappingRepository { get; }
        public IClientRepository ClientRepository { get; }
        public IApplicationUserRepository ApplicationUserRepository { get; }


        public IJournalEntryRepository JournalEntryRepository { get; }
        public ICompanyBranchRepository CompanyBranchRepository { get; }
        public IAnnouncementRepository AnnouncementRepository { get; }
        public IFormStatusRepository FormStatusRepository { get; }
        public IBillRepository BillRepository { get; }
        public IApprovalsRepository ApprovalsRepository { get;}
        public IApprovalModuleSettingRepository ApprovalModuleSettingRepository { get;}
        public IBillPaymentRepository BillPaymentRepository { get; }

        public IFixedDepositAccountRepository FixedDepositAccountRepository { get; }

        public IBFIRepository BFIRepository { get; }

        public IFDLimitRepository FDLimitRepository { get; }
        public IUpdateHistoryRepository UpdateHistoryRepository { get; }

        public IFiscalYearRepository FiscalYearRepository { get; }
        public IFiscalPeriodRepository FiscalPeriodRepository { get; }
        public IEmailTemplateRepository EmailTemplateRepository { get; }


        public IAccountTypeRepository AccountTypeRepository { get; }

        public IAccountHeadRepository AccountHeadRepository { get; }

        public IVoucherRepository VoucherRepository { get; }
        public IVoucherDetailsRepository VoucherDetailsRepository { get; }
        public IRejectedDetailsRepository RejectedDetailsRepository { get; }
        public IDbContextTransaction CurrentTransaction { get; }
        public IIpoRightShareRepository IpoRightShareRepository { get; }
        public IMeroShareDetailRepository MeroShareDetailRepository { get; }
        public IDeletedHistoryRepository DeletedHistoryRepository { get; }
        public IDepositoryParticipantRepository DepositoryParticipantRepository { get; }

        public IChargeClientTypeRepository ChargeClientTypeRepository { get;}
        public IChargeGroupRepository ChargeGroupRepository { get; }
        public IChargeTransactionTypeRepository ChargeTransactionTypeRepository { get; }
        public IChargePortfolioProductRepository ChargePortfolioProductRepository { get; }
        public IAppSettingsRepository AppSettingsRepository { get; }
        public IRiskGradingParameterRepository RiskGradingParameterRepository { get; }
        public IFDRiskProfilingRepository FDRiskProfilingRepository { get; }
        public IPortfolioTransactionChargesRepository PortfolioTransactionChargesRepository { get; }

        public IRiskGradingParameterDescriptionRepository RiskGradingParameterDescriptionRepository { get; }
        public IMemoTemplateRepository MemoTemplateRepository { get; }
        IMarketingUserRepository MarketingUserRepository { get; }

        public Task BeginTransactionAsync();
        public Task CommitAsync();
        public Task RollbackAsync();

        public Task<int> SaveAsync();
        public void Dispose();

    }
}
