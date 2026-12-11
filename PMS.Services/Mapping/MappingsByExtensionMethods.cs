using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PMS.Entity.DTO;
using PMS.Entity.DTO.Transaction;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.Entity;
using PMS.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using PMS.Services.Services;
using PMS.Entity.Model;
using PMS.Entity.Infrastructure;
using PMS.Services.Infrastructure;

namespace PMS.Services.Mapping
{
    public static class MappingsByExtensionMethods
    {
        public static PortfolioTransaction ToEntity(this PortfolioTransactionDTO dTO)
            => dTO is null
                ? null
                : new PortfolioTransaction
                {
                    Id = dTO.Id,
                    PortfolioAccountId = dTO.PortfolioAccountId,
                    PortfolioAccount = dTO.PortfolioAccountDTO.ToEntity(),
                    TransactionTypeId = dTO.TransactionTypeId,
                    TransactionType = dTO.TransactionTypeDto.ToEntity(),
                    Remarks = dTO.Remarks,
                    ReferenceNumber = dTO.ReferenceNumber,
                    TransactionNumber = dTO.TransactionNumber,
                    TransactionDate = dTO.TransactionDate,
                    CashTransaction = dTO.CashTransactionDTO.ToEntity(),
                    StockTransaction = dTO.StockTransactionDTO.ToEntity(),
                    IsActive = true,
                    IsEdited=dTO.IsEdited,

                };

        public static PortfolioTransactionDTO ToDTO(this PortfolioTransaction entity)
            => entity is null
                ? null
                : new PortfolioTransactionDTO
                {
                    Id = entity.Id,
                    PortfolioAccountId = entity.PortfolioAccountId,
                    PortfolioAccountDTO = entity.PortfolioAccount.ToDTO(),
                    TransactionTypeId = entity.TransactionTypeId,
                    TransactionTypeDto = entity.TransactionType.ToDTO(),
                    Remarks = entity.Remarks,
                    ReferenceType = entity.ReferenceType,
                    ReferenceNumber = entity.ReferenceNumber,
                    TransactionNumber = entity.TransactionNumber,
                    TransactionDate = entity.TransactionDate,
                    StockTransactionDTO = entity.StockTransaction.ToDTO(),
                    CashTransactionDTO = entity.CashTransaction.ToDTO(),
                    PortfolioTransactionChargesDTOs = entity.PortfolioTransactionCharges.ToList().ConvertAll(x => x.ToDTO()),
                    IsEdited=entity.IsEdited,
                };


        public static PayableDto ToPayableDto(this PortfolioTransaction portfolioTransaction)
            => portfolioTransaction is null
                ? null
                : new PayableDto
                {
                    TransactionDate = portfolioTransaction.TransactionDate,
                    TransactionNumber = portfolioTransaction.TransactionNumber,
                    Quantity = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Quantity : null,

                    Rate = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Rate : null,
                    Amount = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Amount : portfolioTransaction.CashTransaction.Amount,
                    Company = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Company.ToDto() : null,
                    BrokerName = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Broker.BrokerName : null,
                    BrokerNo = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Broker.BrokerNo : null,
                    TransactionType = portfolioTransaction.TransactionType.TransactionName,

                };

        public static ReceivableDto ToReceivableDto(this PortfolioTransaction portfolioTransaction)
            => portfolioTransaction is null
                ? null
                : new ReceivableDto
                {
                    TransactionDate = portfolioTransaction.TransactionDate,
                    TransactionNumber = portfolioTransaction.TransactionNumber,
                    Quantity = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Quantity : null,
                    Rate = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Rate : null,
                    Amount = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Amount : portfolioTransaction.CashTransaction.Amount,
                    Company = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Company.ToDto() : null,
                    BrokerName = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Broker.BrokerName : null,
                    BrokerNo = portfolioTransaction.StockTransaction != null ? portfolioTransaction.StockTransaction.Broker.BrokerNo : null,
                    TransactionType = portfolioTransaction.TransactionType.TransactionName,
                };

        public static LegacyBillDto ToBillDto(this ReceivableDto dto)
        {
            if (dto is null) return null;

            return
                new LegacyBillDto
                {
                    BillNumber = $"{dto.TransactionType} ({dto.TransactionNumber})",
                    NetReceivableAmount = dto.Amount,
                    BillDate = dto.TransactionDate.ToString(),
                };
        }

        public static LegacyBillDto ToBillDto(this PayableDto dto)
        {
            if (dto is null) return null;

            return
                new LegacyBillDto
                {
                    BillNumber = $"{dto.TransactionType} ({dto.TransactionNumber})",
                    NetReceivableAmount = dto.Amount,
                    BillDate = dto.TransactionDate.ToString(),
                };
        }

        public static StockTransaction ToEntity(this StockTransactionDTO dTO)
            => dTO is null
                ? null
                : new StockTransaction
                {
                    Id = dTO.Id,
                    Amount = dTO.Amount,
                    BrokerId = dTO.BrokerId,
                    InHand = dTO.InHand,
                    PurchaseRate = dTO.PurchaseRate,
                    Rate = dTO.Rate,
                    Quantity = dTO.Quantity,
                    PortfolioTransactionId = dTO.PortfolioTransactionId,
                    CompanyId = dTO.CompanyId,
                    StockEvaluationDate = dTO.StockEvaluationDate
                };

        public static StockTransactionDTO ToDTO(this StockTransaction entity)
            => entity is null
                ? null
                : new StockTransactionDTO
                {
                    Id = entity.Id,
                    Amount = entity.Amount,
                    BrokerId = entity.BrokerId,
                    InHand = entity.InHand,
                    PurchaseRate = entity.PurchaseRate,
                    Rate = entity.Rate,
                    Quantity = entity.Quantity,
                    PortfolioTransactionId = entity.PortfolioTransactionId,
                    CompanyId = entity.CompanyId,
                    CompanyDto = entity.Company.ToDto(),
                    StockEvaluationDate = entity.StockEvaluationDate
                };

        public static CashTransaction ToEntity(this CashTransactionDto dTO)
            => dTO is null
                ? null
                : new CashTransaction
                {
                    Id = dTO.Id,
                    Amount = dTO.Amount,
                    PortfolioTransactionId = dTO.PortfolioTransactionId
                };

        public static CashTransactionDto ToDTO(this CashTransaction entity)
            => entity is null
                ? null
                : new CashTransactionDto
                {
                    Id = entity.Id,
                    Amount = entity.Amount,
                    PortfolioTransactionId = entity.PortfolioTransactionId
                };

        public static PortfolioTransactionCharge ToEntity(this PortfolioTransactionChargeDTO dTO)
            => dTO is null
                ? null
                : new PortfolioTransactionCharge
                {
                    Id = dTO.Id,
                    ChargeAmount = dTO.ChargeAmount,
                    ChargeRateId = dTO.ChargeRateId,
                    PortfolioTransactionId = dTO.PortfolioTransactionId,
                    ExpirationDate = dTO.ExpirationDate,
                    Rate = dTO.Rate,
                };

        public static PortfolioTransactionChargeDTO ToDTO(this PortfolioTransactionCharge entity)
            => entity is null
                ? null
                : new PortfolioTransactionChargeDTO
                {
                    Id = entity.Id,
                    ChargeAmount = entity.ChargeAmount,
                    ChargeRateId = entity.ChargeRateId,
                    ChargeId = entity.ChargeRate?.Charge?.ChargeId??0,
                    ChargeRateDto = entity.ChargeRate?.ToDto(),
                    PortfolioTransactionId = entity.PortfolioTransactionId,
                    ExpirationDate = entity.ExpirationDate,
                };

        public static TransactionTypeDto ToDTO(this TransactionType entity)
            => entity is null
                ? null
                : new TransactionTypeDto
                {
                    Id = entity.Id,
                    Name = entity.TransactionName,
                    TransactionMethod = entity.TransactionMethod,
                    TransactionNature = entity.TransactionNature
                };

        public static TransactionType ToEntity(this TransactionTypeDto dTO)
            => dTO is null
                ? null
                : new TransactionType
                {
                    Id = dTO.Id,
                    TransactionName = dTO.Name,
                    TransactionMethod = dTO.TransactionMethod,
                    TransactionNature = dTO.TransactionNature
                };

        #region AddressDto
        //public static AddressDto ToDTO(this IEnumerable<Address> entity)
        //{
        //    AddressDto addressDto = new AddressDto();
        //    var permanentAddress = entity.Where(a => a.IsPermanentAddress).FirstOrDefault();

        //    if (permanentAddress != null)
        //    {
        //        addressDto.PermanentMunicipality = permanentAddress.Municipality;
        //        addressDto.PermanentWardNo = permanentAddress.WardNo;
        //        addressDto.PermanentTole = permanentAddress.Tole;
        //        addressDto.PermanentHouseNumber = permanentAddress.HouseNumber;
        //        addressDto.PermanentPhoneNumber = permanentAddress.PhoneNumber;
        //        addressDto.PermanentFax = permanentAddress.Fax;
        //        addressDto.PermanentCountryId = permanentAddress.CountryId;
        //        addressDto.PermanentProvinceId = permanentAddress.ProvinceId;
        //        addressDto.PermanentDistrictId = permanentAddress.DistrictId;
        //        addressDto.CustomerId = permanentAddress.CustomerId ?? 0;
        //    }

        //    var currentAddress = entity.Where(a => a.IsCurrentAddress).FirstOrDefault();

        //    if (currentAddress != null)
        //    {
        //        addressDto.CurrentMunicipality = currentAddress.Municipality;
        //        addressDto.CurrentWardNo = currentAddress.WardNo;
        //        addressDto.CurrentTole = currentAddress.Tole;
        //        addressDto.CurrentHouseNumber = currentAddress.HouseNumber;
        //        addressDto.CurrentPhoneNumber = currentAddress.PhoneNumber;
        //        addressDto.CurrentFax = currentAddress.Fax;
        //        addressDto.CurrentCountryId = currentAddress.CountryId;
        //        addressDto.CurrentProvinceId = currentAddress.ProvinceId;
        //        addressDto.CurrentDistrictId = currentAddress.DistrictId;
        //        addressDto.CustomerId = currentAddress.CustomerId ?? 0;
        //        addressDto.IsSameAddress = (permanentAddress.AddressId == currentAddress.AddressId);
        //    }

        //    return addressDto;
        //}
        #endregion

        #region PersonalInfoDto
        public static PersonalInfoDto ToPersonalInfoDto(this Customer entity)
            => entity is null
                ? null
                : new PersonalInfoDto
                {
                    CustomerId = entity.CustomerId,
                    FirstName = entity.FirstName,
                    MiddleName = entity.MiddleName,
                    LastName = entity.LastName,
                    ContactNo = entity.ContactNo,
                    Email = entity.Email,
                    DateOfBirth = entity.DateOfBirth,
                    DateOfBirthBS = entity.DateOfBirthBS,
                    Gender = entity.Gender,
                    Nationality = entity.CountryId,
                    CitizenshipNo = entity.CitizenshipNo,
                    CitizenshipIssuedFrom = entity.CitizenshipIssuedDistrict,
                    CitizenshipDistrict = entity.District?.ToDto(),
                    CitizenshipIssuedDate = entity.CitizenshipIssuedDate,
                    CitizenshipIssuedDateBS = entity.CitizenshipIssuedDateBS,
                    BeneficiaryNo = entity.BeneficiaryNo,
                    PanNo = entity.PanNo,
                    IsMarried = entity.IsMarried,
                    FathersName = entity.FathersName,
                    GrandFatherName = entity.GrandFathersName,
                    MothersName = entity.MothersName,
                    SpouseName = entity.SpouseName,
                    FatherInLawName = entity.FatherInLawName,
                    MotherInLawName = entity.MotherInLawName,
                    SonName = entity.SonName,
                    DaughterName = entity.DaughterName,
                    PassportNo = entity.PassportNo,
                    PassportIssuedDate = entity.PassportIssuedDate,
                    PassportIssuedDistrict = entity.PassportIssuedDistrict,
                    PassportIssuedFromDistrict = entity.PassportDistrict?.ToDto(),
                    PassportExpiryDate = entity.PassportExpiryDate,
                    IsMinorAccount = entity.IsMinorAccount,
                    KeepNominee = entity.KeepNominee,
                    GuardianName = entity.Guardian?.GuardianName,
                    GuardianContact = entity.Guardian?.GuardianMobile,
                    GuardianEmail = entity.Guardian?.GuardianEmail,
                    RelationshipId = entity.Guardian?.RelationshipId,
                    GuardianRelationship = entity.Guardian?.Relationship?.ToDto(),
                    NomineeName = entity.Nominee?.NomineeName,
                    NomineeFatherName = entity.Nominee?.FatherName,
                    NomineeGrandFatherName = entity.Nominee?.GrandfatherName,
                    NomineeRelationId = entity.Nominee?.RelationshipId,
                    NomineeContactNo = entity.Nominee?.ContactNo,
                    NomineeRelationship = entity.Nominee?.Relationship?.ToDto(),
                };
        #endregion

        public static TransactionDto ToDto(this PortfolioTransaction entity)
        {
            if (entity is null || (entity.CashTransaction is null && entity.StockTransaction is null))
                return null;

            return new TransactionDto
            {
                Amount = (entity.CashTransaction is null)? (entity.StockTransaction?.Quantity * entity.StockTransaction?.Rate)??0 : entity.CashTransaction?.Amount??0,
                BrokerId = entity.StockTransaction?.BrokerId ?? 0,
                CompanyId = entity.StockTransaction?.CompanyId ?? 0,
                Company = entity.StockTransaction?.Company?.ToDto(),
                Quantity = entity.StockTransaction?.Quantity ?? 0,
                Rate = entity.StockTransaction?.Rate ?? 0,
                ReferenceNumber = entity.ReferenceNumber,
                TransactionNumber = entity.TransactionNumber,
                Remarks = entity.Remarks,
                TransactionDate = entity.TransactionDate,
                TransactionTypeId = entity.TransactionTypeId,
                PortfolioAccountId = entity.PortfolioAccountId,
                Id = entity.Id
            };
        }

        public static PortfolioAccountDTO ToDTO(this PortfolioAccount entity)
            => entity is null
                ? null
                : new PortfolioAccountDTO
                {
                    Id = entity.Id,
                    PortfolioAccountNumber = entity.PortfolioAccountNumber,
                    CommencementDate = entity.CommencementDate,
                    ClientId = entity.ClientId,
                    ClientType = entity.Client?.ClientType??0,
                    ClientName = (entity.Client?.ClientType == ClientType.Individual) ? entity.Client?.Customer?.FullName() : entity.Client?.Institution?.Name,
                    DefaultHurdleRate = entity.DefaultHurdleRate,
                    ExpiryDate = entity.ExpiryDate,
                    HurdleRate = entity.HurdleRate,
                    PortfolioProductId = entity.PortfolioProductId,
                    PortfolioProductName = entity.PortfolioProduct?.ProductName,
                    AvailableAmount = entity.AvailableAmount,
                    InvestmentAmount = entity.InvestmentAmount,
                    StockDepositAmount = entity.StockDepositAmount,
                    InvestmentMonth = entity.InvestmentMonth,
                    Referrer = entity.Referrer,
                    ResourceManagerId = entity.ResourceManagerId,
                    ResourceManagerName = entity.ResourceManager?.FullName,
                    Receivable = entity.Receivable,
                    Payable = entity.Payable,
                    Amc = entity.Amc,
                    ChargeDeductionType = entity.ChargeDeductionType,
                    Transactions = entity.PortfolioTransactions?.Select(pt => pt.ToDto()),
                    PortfolioTransactionCharges = entity.PortfolioTransactions?.Select(t => t.PortfolioTransactionCharges?.Select(c => c.ToDTO())).SelectMany(i => i)
                    //AccountHeadId = entity.AccountHead?.Id??0
                };
        public static PortfolioAccount ToEntity(this PortfolioAccountDTO dTO)
            => dTO is null
                ? null
                : new PortfolioAccount
                {
                    Id = dTO.Id,
                    PortfolioAccountNumber = dTO.PortfolioAccountNumber,
                    CommencementDate = dTO.CommencementDate,
                    ClientId = dTO.ClientId,
                    DefaultHurdleRate = dTO.DefaultHurdleRate,
                    ExpiryDate = dTO.ExpiryDate,
                    HurdleRate = dTO.HurdleRate,
                    PortfolioProductId = dTO.PortfolioProductId,
                    AvailableAmount = dTO.AvailableAmount,
                    InvestmentAmount = dTO.InvestmentAmount,
                    StockDepositAmount = dTO.StockDepositAmount,
                    InvestmentMonth = dTO.InvestmentMonth,
                    Referrer = dTO.Referrer,
                    ResourceManagerId = dTO.ResourceManagerId,
                    ChargeDeductionType = dTO.ChargeDeductionType
                };

        public static PortfolioAccountDetailDto ToPortfolioAccountDetailDto(this PortfolioAccount entity)
            => entity != null
                ? new PortfolioAccountDetailDto
                {
                    PortfolioAccount = entity.ToDTO(),
                    PortfolioAccountCompanies = entity.PortfolioAccountCompanies.Select(c => c.ToDto()).ToList()
                }
                : null;

        public static PortfolioAccountCompanyDetailDto ToDto(this PortfolioAccountCompany entity)
            => entity is null
                ? null
                : new PortfolioAccountCompanyDetailDto
                {
                    CompanyId = entity.CompanyId,
                    Company = entity.Company.ToDto(),
                    Quantity = entity.Quantity,
                    WACC = entity.WACC
                };

        public static FloorsheetImportDetailDto ToDto(this FloorsheetImportDetail entity)
            => entity is null
            ? null
            : new FloorsheetImportDetailDto
            {
                Id = entity.Id,
                ClientName = entity.ClientName,
                StockSymbol = entity.StockSymbol,
                TransactionNumber = entity.TransactionNumber,
                DateBS = entity.DateBS,
                ShareType = entity.ShareType,
                Quantity = entity.Quantity,
                Rate = entity.Rate,
                Amount = entity.Amount,
                CommissionAmount = entity.CommissionAmount,
                CoQty = entity.CoQty,
                Status = entity.Status,
                BrokerNumber = entity.BrokerNumber,
                ClientCode = entity.ClientCode,
                FloorsheetImport = entity.FloorsheetImport.ToScalarDto()

            };

        public static FloorsheetImportDetailDto ToDtoForOrderMapping(this FloorsheetImportDetail entity)
            => entity is null
            ? null
            : new FloorsheetImportDetailDto
            {
                Id = entity.Id,
                ClientName = entity.ClientName,
                StockSymbol = entity.StockSymbol,
                TransactionNumber = entity.TransactionNumber,
                DateBS = entity.DateBS,
                ShareType = entity.ShareType,
                Quantity = entity.Quantity,
                Rate = entity.Rate,
                Amount = entity.Amount,
                CommissionAmount = entity.CommissionAmount,
                CoQty = entity.CoQty,
                Status = entity.Status,
                BrokerNumber = entity.BrokerNumber,
                ClientCode = entity.ClientCode,
                FloorsheetImport = entity.FloorsheetImport.ToScalarDto()

            };

        public static FloorsheetImportDto ToDto(this FloorsheetImport entity)
            => entity is null
            ? null
            : new FloorsheetImportDto
            {
                Id = entity.Id,
                StockDirection = entity.StockDirection,
                FloorsheetImportDetailDtos = entity.FloorsheetImportDetails.ConvertAll(x => x.ToDto()),
                BrokerId = entity.BrokerId,
                BrokerDTO = entity.Broker.ToDto()
            };

        public static FloorsheetImportDto ToScalarDto(this FloorsheetImport entity)
            => entity is null
            ? null
            : new FloorsheetImportDto
            {
                Id = entity.Id,
                StockDirection = entity.StockDirection,
                BrokerId = entity.BrokerId,
                BrokerDTO = entity.Broker.ToDto()
            };

        public static async Task<PortfolioAccountDetailDto> IncludeMarketValueCalculationsAsync(this PortfolioAccountDetailDto dto)
        {
            if (dto is null)
                return null;
            var marketPrices = new JObject();
            using (var client = new HttpClient())
            {
                var authParameters = Convert.ToBase64String(Encoding.ASCII.GetBytes("pod@mibe123:pod@mibe"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authParameters);
                var requestUrl = "http://acl.merolagani.com/api/Market/TodaysSharprice?pageNumber=1&AutoSuggestCompany=&MarketDateFilter=&userAuth.ipAddress=192.168.2.203&userAuth.imeiAddress=0f308eb0f739fc9e&userAuth.token=abb17345-1f2e-420e-9db4-a8d9e66f4c29&userAuth.tokenUserId=0";
                var response = await client.GetAsync(requestUrl);
                if (response.IsSuccessStatusCode)
                {
                    marketPrices = JObject.Parse(await response.Content.ReadAsStringAsync());
                    foreach (var portfolioAccountCompanyDto in dto.PortfolioAccountCompanies)
                    {
                        var ltp = from price in marketPrices["dataCollection"]
                                  where price["Symbol"].Value<string>() == portfolioAccountCompanyDto.Company.StockSymbol
                                  select price["LastTradePrice"].Value<decimal>();

                        var date = from price in marketPrices["dataCollection"]
                                   where price["Symbol"].Value<string>() == portfolioAccountCompanyDto.Company.StockSymbol
                                   select price["Date"].Value<DateTime>();
                        try
                        {
                            portfolioAccountCompanyDto.MarketPrice = ltp?.First() ?? 0M;
                            portfolioAccountCompanyDto.MarketDate = date?.First().ToString() ?? string.Empty;
                        }
                        catch
                        {
                            portfolioAccountCompanyDto.MarketPrice = 0M;
                        }
                        portfolioAccountCompanyDto.Amount = portfolioAccountCompanyDto.MarketPrice * portfolioAccountCompanyDto.Quantity;
                    }
                }
                return dto;
            }
        }

        public static JournalEntryDto ToDto(this JournalEntry entity)
            => entity is null
                ? null
                : new JournalEntryDto
                {
                    Id = entity.Id,
                    TransactionDate = entity.PortfolioTransaction.TransactionDate,
                    ReferencePortfolioTransactionId = entity.ReferencePortfolioTransactionId,
                    Debit = entity.Debit,
                    Credit = entity.Credit
                };

        public static ApprovalsDto ToDto(this Approvals entity)
          => entity is null
              ? null
              : new ApprovalsDto
              {
                  Id = entity.Id
              };

        public static Approvals ToEntity(this ApprovalsDto dTO)
           => dTO is null
               ? null
               : new Approvals
               {
                   Id = dTO.Id,
               };


        public static ApprovalModuleSetting ToEntity(this ApprovalModuleSettingDto dTO)
          => dTO is null
              ? null
              : new ApprovalModuleSetting
              {
                  Id = dTO.Id,
                  ModuleCode = dTO.ModuleCode,
              };

        public static BillPaymentDto ToDTO(this BillPayment entity)
        {
            if (entity == null)
            {
                return null;
            }
            var BillPaymentDto = new BillPaymentDto
            {
                Id = entity.Id,
                Date = entity.Date,
                Amount = entity.Amount,
                PaymentMethod = entity.PaymentMethod,
                BillId = entity.BillId,
                CashReceiptNo = entity.CashReceiptNo,
                PaidBy = entity.PaidBy,
                BankAccountNo = entity.BankAccountNo,
                BankId = entity.BankId,
                BillDto = entity.Bill.ToDTO(),
                ChequeDate = entity.ChequeDate,
                ChequeNo = entity.ChequeNo
            };

            return BillPaymentDto;
        }
        public static BillPayment ToEntity(this BillPaymentDto dTO)
        {
            var BillPayment = new BillPayment
            {
                Id = dTO.Id,
                Date = dTO.Date,
                Amount = dTO.Amount,
                PaymentMethod = dTO.PaymentMethod,
                BillId = dTO.BillId,
                CashReceiptNo = dTO.CashReceiptNo,
                PaidBy = dTO.PaidBy,
                ReceiptNo = dTO.ReceiptNo,
                CreateJournal = dTO.CreateJournal,
            };
            if (dTO.PaymentMethod == PaymentMethod.Cheque)
            {
                BillPayment.ChequeNo = dTO.ChequeNo;
                BillPayment.BankAccountNo = dTO.BankAccountNo;
                BillPayment.BankId = dTO.BankId;
                BillPayment.ChequeDate = dTO.ChequeDate;
            }
            if (dTO.PaymentMethod == PaymentMethod.OnlinePayment)
            {
                BillPayment.PaidBy = dTO.PaidBy;
            }
            return BillPayment;

        }
        public static BillDto ToDTO(this Bill entity)
           => entity is null
               ? null
               : new BillDto
               {
                   Id = entity.Id,
                   BillNumber = entity.BillNumber,
                   TotalAmount = entity.TotalAmount,
                   NetAmount = entity.NetAmount,
                   DpAmount = entity.DpAmount,
                   TotalQuantity = entity.TotalQuantity,
                   SeboCommissionAmount = entity.SeboCommissionAmount,
                   BrokerCommissionAmount = entity.BrokerCommissionAmount,
                   CGTAmount = entity.CGTAmount,
                   StockDirection = entity.StockDirection,
                   BillStatus = entity.BillStatus,
                   PortfolioAccount = entity.PortfolioAccount.ToDTO(),
                   Broker = entity.Broker.ToDto(),
                   BillDate = entity.BillDate
               };


        public static BillingDto ToDto(this BillingModel entity)
            => entity is null
                ? null
                : new BillingDto
                {
                    BrokerId = entity.BrokerId,
                    BrokerDto = entity.Broker.ToDto(),
                    PortfolioAccountId = entity.PortfolioAccountId,
                    PortfolioAccountDto = entity.PortfolioAccount.ToDTO(),
                    StockDirection = entity.StockDirection,
                    TransactionDate = entity.TransactionDate
                };

        public static IpoRightShareDto ToDto(this IpoRightShare entity)
            => entity is null
                ? null
                : new IpoRightShareDto
                {
                    Id = entity.Id,
                    PortfolioAccountId = entity.PortfolioAccountId,
                    PortfolioAccountDTO = entity.PortfolioAccount.ToDTO(),
                    AppliedQuantity = entity.AppliedQuantity,
                    Rate = entity.Rate,
                    IsApplied = entity.IsApplied,
                    CreatedDate = entity.CreatedDate ?? DateTime.MinValue,
                    HasMeroshareCredentials = entity.HasMeroShareCredentials,
                    CompanyDto = entity.Announcement?.Company.ToDto(),
                    AnnouncementDto = entity.Announcement.ToDto()
                };

        public static MeroShareDetailDto ToDto(this MeroShareDetail entity)
            => entity is null
                ? null
                : new MeroShareDetailDto
                {
                    Id = entity.Id,
                    ClientId = entity.ClientId,
                    ClientDto = entity.Client.ToSearchDto(),
                    CasbaRegistrationNumber = entity.CasbaRegistrationNumber,
                    DepositoryParticipantId = entity.DepositoryParticipantId,
                    DepositoryParticipantDto = entity.DepositoryParticipant.ToDto(),
                    Password = entity.Password,
                    TransactionPin = entity.TransactionPin
                };

        public static MeroShareDetail ToEntity(this MeroShareDetailDto dto)
            => dto is null
                ? null
                : new MeroShareDetail
                {
                    Id = dto.Id,
                    ClientId = dto.ClientId,
                    Password = dto.Password,
                    TransactionPin = dto.TransactionPin,
                    CasbaRegistrationNumber = dto.CasbaRegistrationNumber,
                    DepositoryParticipantId = dto.DepositoryParticipantId
                };

        public static DepositoryParticipantDto ToDto(this DepositoryParticipant entity)
            => entity is null
                ? null
                : new DepositoryParticipantDto
                {
                    Id = entity.Id,
                    Code = entity.Code,
                    MeroshareDpId = entity.MeroshareDpId,
                    Name = entity.Name
                };

        public static AnnouncementDto ToAnnouncementDto(this AnnouncementFiscalYearModel model)
        {
            if (model is null)
                return null;
            var dto = model.Announcement.ToDto();
            dto.FiscalYearDto = model.FiscalYear.ToDto();
            return dto;
        }


        public static HoldAmountDto ToHoldDto(this IpoRightShareDto ipoRightShareDto)
            => ipoRightShareDto is null
                ? null
                : new HoldAmountDto
                {
                    Amount = ipoRightShareDto.Rate * ipoRightShareDto.AppliedQuantity,
                    TransactionDate = ipoRightShareDto.CreatedDate,
                    Rate = ipoRightShareDto.Rate,
                    Quantity = ipoRightShareDto.AppliedQuantity,
                    AnnouncementType = Enum.GetName(ipoRightShareDto.AnnouncementDto.AnnouncementType),
                    CompanyDto = ipoRightShareDto.CompanyDto
                };

        //public static PortfolioAccountDTO ToDTO(this PortfolioAccount entity, BrokerClientCode brokerClientCode)
        //    => entity is null
        //        ? null
        //        : new PortfolioAccountDTO
        //        {
        //            Id = entity.Id,
        //            PortfolioAccountNumber = entity.PortfolioAccountNumber,
        //            CommencementDate = entity.CommencementDate,
        //            ClientId = entity.ClientId,
        //            CustomerName = string.Join(' ',
        //                                   brokerClientCode.Customer?.FirstName,
        //                                   brokerClientCode.Customer?.MiddleName,
        //                                   brokerClientCode.Customer?.LastName).Replace("  ", " ").Trim(),
        //            InstitutionId = entity.InstitutionId,
        //            InstitutionName = brokerClientCode.Institution?.Name,
        //            DefaultHurdleRate = entity.DefaultHurdleRate,
        //            ExpiryDate = entity.ExpiryDate,
        //            HurdleRate = entity.HurdleRate,
        //            PortfolioProductId = entity.PortfolioProductId,
        //            PortfolioProductName = entity.PortfolioProduct?.ProductName,
        //            AvailableAmount = entity.AvailableAmount,
        //            InvestmentAmount = entity.InvestmentAmount,
        //            StockDepositAmount = entity.StockDepositAmount,
        //            InvestmentMonth = entity.InvestmentMonth,
        //            Referrer = entity.Referrer,
        //            ResourceManagerId = entity.ResourceManagerId,
        //            ResourceManagerName = entity.ResourceManager?.FullName,
        //            Receivable = entity.Receivable,
        //            Payable = entity.Payable,
        //            Amc = entity.Amc,
        //            //AccountHeadId = entity.AccountHead?.Id??0
        //        };

        public static AppSettingsDto ToDto(this AppSettings appSetting)
            => appSetting is null ? null :
            new AppSettingsDto
            {
                Name = appSetting.Name,
                Value = appSetting.Value,
                GroupName = appSetting.GroupName
            };

        public static AppSettings ToEntity(this AppSettingsDto appSettingDto)
           => appSettingDto is null ? null :
           new AppSettings
           {
               Name = appSettingDto.Name,
               Value = appSettingDto.Value,
               GroupName = appSettingDto.GroupName
           };

        public static ExpiredChargeReport ToExpiredReport(this PortfolioAccount portfolioAccount)
           => portfolioAccount is null ? null :
           new ExpiredChargeReport
           {
               ClientId = portfolioAccount.ClientId,
               ClientName = (portfolioAccount.Client?.ClientType == ClientType.Individual) ? portfolioAccount.Client.Customer.FullName() : portfolioAccount.Client.Institution.Name,
               ProductId = portfolioAccount.PortfolioProductId,
               ProductName = portfolioAccount.PortfolioProduct.ProductName,
               ExpirationDate = portfolioAccount.ExpiryDate,
               RemainingDays = (portfolioAccount.ExpiryDate - DateTime.Now).Days < 0 ? 0 : (portfolioAccount.ExpiryDate - DateTime.Now).Days
           };
    }
}
