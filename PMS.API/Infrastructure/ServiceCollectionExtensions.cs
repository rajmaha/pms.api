using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
//using PMS.API.Common;
using PMS.API.PermissionBasedAuthorization;
using PMS.Repository.Interfaces;
using PMS.Repository.Repository;
using PMS.Services.Common;
using PMS.Services.Infrastructure;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using PMS.Services.Services;

namespace PMS.API.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMappingDI(this IServiceCollection services)
        {
            services.AddScoped<IPortfolioProductMapping, PortfolioProductMapping>();
            services.AddScoped<IDataCollectionMapping, DataCollectionMapping>();
            services.AddScoped<ITransactionTypeMapping, TransactionTypeMapping>();
            return services;
        }

        public static IServiceCollection AddServicesDI(this IServiceCollection services)
        {
            //services.AddSingleton<ICacheService, RedisCacheService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBrokerService, BrokerService>();
            services.AddScoped<IImageProcessingService, ImageProcessingService>();
            services.AddScoped<IInstitutionService, InstitutionService>();
            services.AddScoped<IPortfolioProductService, PortfolioProductService>();
            services.AddScoped<IDataCollectionService, DataCollectionService>();
            services.AddScoped<IChargeSetupService, ChargeSetupService>();
            services.AddScoped<ITransactionTypeService, TransactionTypeService>();
            services.AddScoped<IClientKycService, ClientKycService>();
            services.AddScoped<IPortfolioTransactionService, PortfolioTransactionService>();
            services.AddScoped<IPmsHelper, PmsHelper>();
            services.AddScoped<IPortfolioAccountCompanyService, PortfolioAccountCompanyService>();
            services.AddScoped<ISectorService, SectorService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IApprovalService, ApprovalService>();
            services.AddScoped<IFloorSheetImportService, FloorSheetImportService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IBrokerClientCodeService, BrokerClientCodeService>();
            services.AddScoped<IFloorsheetMappingService, FloorsheetMappingService>();
            services.AddScoped<IOrderMappingService, OrderMappingService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ICustomerTransactionService, CustomerTransactionService>();
            services.AddScoped<IJournalEntryService, JournalEntryService>();
            services.AddScoped<IDateConverterService, DateConverterService>();

            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IAnnouncementService, AnnouncementService>();
            services.AddScoped<IFormStatusService, FormStatusService>();

            services.AddScoped<IPortfolioAccountService, PortfolioAccountService>();
            services.AddScoped<IBillService, BillService>();
            //  services.AddScoped<IApprovalsService, ApprovalsService>();
            services.AddScoped<IApprovalsGServices, ApprovalsGServices>();
            services.AddScoped<IApprovalModuleSetting, ApprovalModuleSettingService>();
            services.AddScoped<IBillPaymentService, BillPaymentService>();
            services.AddScoped<IIpoRightShareService, IpoRightShareService>();
            services.AddScoped<IMeroShareDetailService, MeroShareDetailService>();

            services.AddScoped<IFixedDepositAccountSevice, FixedDepositAccountSevice>();
            
            services.AddScoped<IBankAssesmentParameterService, BankAssessmentParameterService>();
            services.AddScoped<IBFIBankAccountService, BFIBankAccountService>();
            services.AddScoped<IBFIService, BFIService>();
            services.AddScoped<IFDLimitService, FDLimitService>();
            services.AddScoped<IFiscalYearService, FiscalYearService>();
            services.AddScoped<IFiscalPeriodService, FiscalPeriodService>();
            services.AddScoped<IAccountingApplicationService, AccountingApplicationService>();
            services.AddScoped<IFiscalPeriodService, FiscalPeriodService>();

            services.AddScoped(typeof(IUpdateHistoryService<>),typeof(UpdateHistoryService<>));

            services.AddScoped<IFDLimitService, FDLimitService>(); 
            services.AddScoped<IEmailTemplateService, EmailTemplateService>();
            services.AddScoped<IRejectedDetailsService, RejectedDetailsService>();

            services.AddScoped<IAccountTypeService, AccountTypeServices>();
            services.AddScoped<IAccountHeadService, AccountHeadService>();
            services.AddScoped<IDeleteHistoryService, DeleteHistoryService>();
            services.AddScoped<IVoucherService, VoucherService>();
            services.AddScoped<IVoucherDetailService, VoucherDetailsService>();
            services.AddScoped<INepseService, NepseService>();
            services.AddScoped<IAppSettingsService, AppSettingsService>();
            services.AddScoped<IReceiptServices, ReceiptServices>();
            services.AddScoped<IBankService, BankService>();
            services.AddScoped<IRiskGradingParameterService, RiskGradingParameterService>();
            services.AddScoped<IChargeCalculationService, ChargeCalculationService>();
            services.AddScoped<IRiskGradingParameterDescriptionService,RiskGradingParameterDescriptionService>();

            services.AddScoped<IChargeTransactionService, ChargeTransactionService>();
            services.AddScoped<IRiskGradingParameterDescriptionService,RiskGradingParameterDescriptionService>();
            services.AddScoped<IChargeTransactionService, ChargeTransactionService>();



            services.AddScoped<IMarketingService, MarketingService>();
            services.AddScoped<IPMSConfiguration, PMSConfiguration>();
            return services;
        }


        public static IServiceCollection AddAuthenticationDI(this IServiceCollection services)
        {
            services.AddScoped(typeof(JwtGenerator));

            services.AddScoped<IApplicationRoleRepository, ApplicationRoleRepository>();
            services.AddScoped<IUserStatusRepository, UserStatusRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            services.AddScoped<IMenuItemRepository, MenuItemRepository>();
            services.AddScoped<ILedgerDetailsRepository, LedgerDetailsRepository>();

            //services.AddSingleton<IAuthorizationMiddlewareResultHandler, TokenValidationAuthorizationMiddlewareHandler>();
            services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
            services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
            services.AddScoped<IDealerOrderService, DealerOrderService>();
            return services;
        }
    }
}
