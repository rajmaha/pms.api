using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PMS.Services.Mapping;
using PMS.Services.Interface;
using PMS.Services.Infrastructure;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using PMS.Services.Common;

namespace PMS.Services.Services
{
    public class ClientKycService : IClientKycService
    {
        private readonly IUnitOfWork _unitOfWork;
        private IImageProcessingService _imageProcessingService;
        private IUserService _userService;
        private IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IUpdateHistoryService<Client> _updateHistoryService;
        private readonly IAccountHeadService _accountHeadService;

        public ClientKycService(IUnitOfWork unitOfWork,
            IImageProcessingService imageProcessingService,
            IUserService userService,
            IHttpContextAccessor httpContext,
            IConfiguration configuration,
            UserManager<IdentityUser> userManager,
            IApplicationUserService applicationUserService,
            IUpdateHistoryService<Client> updateHistoryService,
            IAccountHeadService accountHeadService)
        {
            _unitOfWork = unitOfWork;
            _imageProcessingService = imageProcessingService;
            _userService = userService;
            _httpContextAccessor = httpContext;
            _configuration = configuration;
            _userManager = userManager;
            _applicationUserService = applicationUserService;
            _updateHistoryService = updateHistoryService;
            _accountHeadService = accountHeadService;
        }

        public async Task<PersonalInfoDto> GetPersonalInfo(int id)
        {
            string[] includes = new string[]
            {
                nameof(Customer.Nominee),
                nameof(Customer.Guardian)
            };

            var customer = (await _unitOfWork.CustomerRepository.SelectWhereInclude(includes, c => c.CustomerId == id)).FirstOrDefault();

            if (customer == null)
                return null;

            return customer.ToPersonalInfoDto();
        }

        public async Task<PersonalInfoDto> SavePersonalInfo(PersonalInfoDto personalInfo)
        {
            string[] include = { nameof(Customer.Nominee), nameof(Customer.Guardian) };
            var customer = new Customer();
            //var applicationUser = new ApplicationUser();
            string token = string.Empty;

            if (personalInfo.CustomerId == 0 || personalInfo.CustomerId == null)
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    token = await _userService.CreateUser(personalInfo.FullName(), personalInfo.ContactNo, personalInfo.Email, _configuration["PmsSettings:Role.Client"]);

                    var user = await _userManager.FindByNameAsync(personalInfo.ContactNo);

                    //application user required in case bank staff has created the kyc account
                    var applicationUser = await _applicationUserService.GetApplicationUser();
                    
                    //if(applicationUser.RererenceUserId is null || applicationUser.RererenceUserId <= 0)
                    //{
                    //    applicationUser = await _userService.SyncUser(applicationUser);
                    //}
                    
                    //else
                    var clientApplicationUser = await _userService.GetApplicationUser(user.Id);

                    var client = new Client
                    {
                        ClientAccountNo = _configuration["PmsSettings:Client.Institution.Code"],
                        CreatedDate = DateTime.Now,
                        CreatedBy = (applicationUser is null) ? clientApplicationUser.Id : applicationUser.Id,
                        ClientType = ClientType.Individual,
                        ApplicationUserId = clientApplicationUser.Id,
                        StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString())
                    };

                    customer = personalInfo.ToEntity();

                    client.Customer = customer;

                    var clientInfo = await _unitOfWork.ClientRepository.Insert(client);
                    await _unitOfWork.SaveAsync();
                    client.ClientAccountNo = clientInfo.Entity.ClientAccountNo;
                    var accountHead = new AccountHead();
                    accountHead.ClientId = clientInfo.Entity.Id;
                    accountHead.Name = personalInfo.FirstName + " " + personalInfo.MiddleName + " " + personalInfo.LastName + " (" + client.ClientAccountNo + " )";
                    accountHead.AccountTypeId = int.Parse(_configuration["AccountTypeId:Client"]);
                    var accountHeadDto = accountHead.ToDto();
                    await _accountHeadService.SaveAccountHead(accountHeadDto);
                    await _unitOfWork.SaveAsync();

                    await _unitOfWork.CommitAsync();
                }
                catch (Exception ex)
                {

                    if (ex.GetType() != typeof(UserNameOrEmailAlreadyExist))
                        await _unitOfWork.RollbackAsync();
                    else
                        throw new UserNameOrEmailAlreadyExist(ex.Message);
                }
            }

            var responseDto = customer.ToPersonalInfoDto();
            responseDto.SessionToken = token;
            return responseDto;
        }

        public async Task<PersonalInfoDto> UpdatePersonalInfo(int id, PersonalInfoDto personalInfo)
        {
            var includes = new string[]
            {
                nameof(Customer.Client),
                nameof(Customer.Nominee),
                nameof(Customer.Guardian)
            };
            var customer = (await _unitOfWork.CustomerRepository.SelectWhereInclude(includes, c => c.CustomerId == id)).FirstOrDefault();
            if (customer == null)
                return null;


            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //Data for Update History
                var UpdateHistory = new UpdateHistory
                {
                    ModuleId = (int)EditDeleteHistoryModules.ClientKycPersonal,
                    IndividualId = id,
                    ChangedDate = DateTime.Now.ToNepalTime(),
                    OldData = JsonConvert.SerializeObject(customer, Formatting.None, new JsonSerializerSettings()
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    }),
                };

                customer.Client.ChangedDate = DateTime.Now;

                if (customer.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                    customer.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());

                customer.Client.ChangedByUser = await _applicationUserService.GetApplicationUser();
                _unitOfWork.ClientRepository.Update(customer.Client);

                if (customer.Nominee != null && !personalInfo.KeepNominee)
                    _unitOfWork.NomineeRepository.Delete(customer.Nominee);

                if (customer.Guardian != null && !personalInfo.IsMinorAccount)
                    _unitOfWork.GuardianRepository.Delete(customer.Guardian);

                //client.Customer.CustomerId = personalInfo.ClientId ?? 0;
                customer.FirstName = personalInfo.FirstName;
                customer.MiddleName = personalInfo.MiddleName;
                customer.LastName = personalInfo.LastName;
                customer.ContactNo = personalInfo.ContactNo;
                customer.Email = personalInfo.Email.ToLower();
                customer.DateOfBirth = personalInfo.DateOfBirth.Value;
                customer.DateOfBirthBS = personalInfo.DateOfBirthBS;
                customer.Gender = personalInfo.Gender;
                customer.CountryId = personalInfo.Nationality;
                customer.CitizenshipNo = personalInfo.CitizenshipNo;
                customer.CitizenshipIssuedDistrict = personalInfo.CitizenshipIssuedFrom;
                customer.CitizenshipIssuedDate = personalInfo.CitizenshipIssuedDate.Value;
                customer.CitizenshipIssuedDateBS = personalInfo.CitizenshipIssuedDateBS;
                customer.BeneficiaryNo = personalInfo.BeneficiaryNo;
                customer.PanNo = personalInfo.PanNo;
                customer.FathersName = personalInfo.FathersName;
                customer.MothersName = personalInfo.MothersName;
                customer.GrandFathersName = personalInfo.GrandFatherName;
                customer.IsMarried = personalInfo.IsMarried;
                customer.SpouseName = personalInfo.SpouseName;
                customer.FatherInLawName = personalInfo.FatherInLawName;
                customer.MotherInLawName = personalInfo.MotherInLawName;
                customer.SonName = personalInfo.SonName;
                customer.DaughterName = personalInfo.DaughterName;
                customer.PassportNo = personalInfo.PassportNo;
                customer.PassportIssuedDistrict = personalInfo.PassportIssuedDistrict;
                customer.PassportIssuedDate = personalInfo.PassportIssuedDate;
                customer.PassportExpiryDate = personalInfo.PassportExpiryDate;
                customer.IsMinorAccount = personalInfo.IsMinorAccount;
                customer.KeepNominee = personalInfo.KeepNominee;

                if (personalInfo.IsMinorAccount)
                {
                    if (customer.Guardian == null)
                    {
                        customer.Guardian = new Guardian
                        {
                            GuardianName = personalInfo.GuardianName,
                            RelationshipId = personalInfo.RelationshipId,
                            GuardianEmail = personalInfo.GuardianEmail.ToLower(),
                            GuardianMobile = personalInfo.GuardianContact
                        };

                        await _unitOfWork.GuardianRepository.Insert(customer.Guardian);
                    }
                    else
                    {
                        customer.Guardian.GuardianName = personalInfo.GuardianName;
                        customer.Guardian.RelationshipId = personalInfo.RelationshipId;
                        customer.Guardian.GuardianEmail = personalInfo.GuardianEmail.ToLower();
                        customer.Guardian.GuardianMobile = personalInfo.GuardianContact;

                        _unitOfWork.GuardianRepository.Update(customer.Guardian);
                    }
                }

                if (personalInfo.KeepNominee)
                {
                    if (customer.Nominee == null)
                    {
                        customer.Nominee = new Nominee
                        {
                            NomineeName = personalInfo.NomineeName,
                            FatherName = personalInfo.NomineeFatherName,
                            GrandfatherName = personalInfo.NomineeGrandFatherName,
                            RelationshipId = personalInfo.NomineeRelationId,
                            ContactNo = personalInfo.NomineeContactNo,
                        };
                        await _unitOfWork.NomineeRepository.Insert(customer.Nominee);
                    }
                    else
                    {
                        customer.Nominee.NomineeName = personalInfo.NomineeName;
                        customer.Nominee.FatherName = personalInfo.NomineeFatherName;
                        customer.Nominee.GrandfatherName = personalInfo.NomineeGrandFatherName;
                        customer.Nominee.RelationshipId = personalInfo.NomineeRelationId;
                        customer.Nominee.ContactNo = personalInfo.NomineeContactNo;

                        _unitOfWork.NomineeRepository.Update(customer.Nominee);
                    }
                }

                _unitOfWork.CustomerRepository.Update(customer);
                //insert data to updatehistory table;
                UpdateHistory.NewData = JsonConvert.SerializeObject(customer, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        });
                UpdateHistory.ChangedBy = customer.Client.ChangedByUser.Id;
                await _unitOfWork.UpdateHistoryRepository.Insert(UpdateHistory);
                //

                await _unitOfWork.SaveAsync();

                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                if (_unitOfWork.CurrentTransaction is not null)
                    await _unitOfWork.RollbackAsync();
                throw ex;
            }

            return customer.ToPersonalInfoDto();
        }

        public async Task<IEnumerable<PersonalInfoDto>> GetPersonalInfo()
        {
            var customerList = await _unitOfWork.CustomerRepository.GetAll();

            return customerList.Select(c => c.ToPersonalInfoDto());
        }

        public async Task<AbroadCustomerDetailDto> GetAbroadCustomerDetail(int id)
        {
            var customer = (await _unitOfWork.CustomerRepository.SelectWhereInclude(new string[] { nameof(Customer.AbroadCustomerDetail) }, c => c.CustomerId == id)).FirstOrDefault();

            if (customer == null)
                return null;

            if (customer.AbroadCustomerDetail == null)
            {
                return new AbroadCustomerDetailDto { IsOutsideNepal = customer.IsOutsideNepal, CustomerId = customer.CustomerId };
            }
            else
            {
                var abroadDetailDto = customer.AbroadCustomerDetail.ToDto(customer.IsOutsideNepal);
                abroadDetailDto.IsOutsideNepal = customer.IsOutsideNepal;
                return abroadDetailDto;
            }
        }

        public async Task<AbroadCustomerDetailDto> SaveAbroadCustomerDetail(AbroadCustomerDetailDto abroadCustomerDetailDto)
        {
            var customer = (await _unitOfWork.CustomerRepository.SelectWhere(c => c.CustomerId == abroadCustomerDetailDto.CustomerId)).FirstOrDefault();

            if (customer == null)
                return null;

            customer.IsOutsideNepal = abroadCustomerDetailDto.IsOutsideNepal;

            if (abroadCustomerDetailDto.IsOutsideNepal)
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    _unitOfWork.CustomerRepository.Update(customer);

                    var abroadDetail = abroadCustomerDetailDto.ToEntity();
                    abroadDetail.CreatedDate = DateTime.Now;

                    await _unitOfWork.AbroadCustomerDetailRepository.Insert(abroadDetail);
                    await _unitOfWork.SaveAsync();
                    await _unitOfWork.CommitAsync();

                    var newAbroadDetailDto = abroadDetail.ToDto(customer.IsOutsideNepal);
                    newAbroadDetailDto.IsOutsideNepal = customer.IsOutsideNepal;

                    return newAbroadDetailDto;
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackAsync();
                }
            }
            else
            {
                _unitOfWork.CustomerRepository.Update(customer);
                await _unitOfWork.SaveAsync();

                return new AbroadCustomerDetailDto { IsOutsideNepal = customer.IsOutsideNepal, CustomerId = customer.CustomerId };
            }

            return null;
        }

        public async Task<AbroadCustomerDetailDto> UpdateAbroadCustomerDetail(int id, AbroadCustomerDetailDto abroadCustomerDetailDto)
        {

            var customer = (await _unitOfWork.CustomerRepository.SelectWhereIncludeWithTracking(new string[] { nameof(Customer.AbroadCustomerDetail), nameof(Customer.Client) }, c => c.CustomerId == abroadCustomerDetailDto.CustomerId)).FirstOrDefault();
            if (customer == null)
                return null;
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                customer.IsOutsideNepal = abroadCustomerDetailDto.IsOutsideNepal;
                if (customer.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                    customer.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());
                _unitOfWork.CustomerRepository.Update(customer);

                if (customer.IsOutsideNepal)
                {
                    if (customer.AbroadCustomerDetail == null)
                    {
                        customer.AbroadCustomerDetail = new AbroadCustomerDetail();
                        customer.AbroadCustomerDetail = abroadCustomerDetailDto.ToEntity();

                        await _unitOfWork.AbroadCustomerDetailRepository.Insert(customer.AbroadCustomerDetail);
                    }
                    else
                    {
                        //data for inserting updatehistory table
                        var user = await _applicationUserService.GetApplicationUser();
                        var updateHistory = new UpdateHistory
                        {
                            ModuleId = (int)EditDeleteHistoryModules.ClientKycAbroad,
                            OldData = JsonConvert.SerializeObject(customer.AbroadCustomerDetail, Formatting.None, new JsonSerializerSettings()
                            {
                                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                            }),
                            IndividualId = customer.AbroadCustomerDetail.AbroadCustomerDetailId,
                            ChangedBy = user.Id,
                            ChangedDate = DateTime.Now,
                        };

                        abroadCustomerDetailDto.AbroadCustomerDetailId = customer.AbroadCustomerDetail.AbroadCustomerDetailId;
                        customer.AbroadCustomerDetail = abroadCustomerDetailDto.ToEntity();
                        _unitOfWork.AbroadCustomerDetailRepository.Update(customer.AbroadCustomerDetail);

                        updateHistory.NewData = JsonConvert.SerializeObject(customer.AbroadCustomerDetail, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }); //new data changes so
                        await _unitOfWork.UpdateHistoryRepository.Insert(updateHistory);

                    }
                }
                else
                {
                    if (customer.AbroadCustomerDetail is not null)
                        _unitOfWork.AbroadCustomerDetailRepository.Delete(customer.AbroadCustomerDetail);
                }


                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                return null;
            }

            var responseDto = customer.AbroadCustomerDetail.ToDto(customer.IsOutsideNepal);
            if (responseDto == null)
                responseDto = new AbroadCustomerDetailDto();

            responseDto.IsOutsideNepal = customer.IsOutsideNepal;
            responseDto.CustomerId = customer.CustomerId;

            return responseDto;
        }

        public async Task<ClientKycAddressDto> GetCustomerAddress(int customerId)
        {
            var address = await _unitOfWork.AddressRepository.SelectWhere(a => a.CustomerId == customerId);

            if (address.Count() == 0)
                return null;

            return address.ToDto();
        }
        public async Task<ClientKycAddressDto> SaveCustomerAddress(ClientKycAddressDto addressDto)
        {
            var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { "Addresses" }, c => c.CustomerId == addressDto.CustomerId).FirstOrDefaultAsync();

            if (customer is null)
                return null;

            var addresses = addressDto.ToEntity();

            if (addresses.Count() > 0)
                return null;

            foreach (var address in addresses)
            {
                address.CreatedDate = DateTime.Now;
                customer.Addresses.Add(address);
            }
            _unitOfWork.CustomerRepository.Update(customer);

            await _unitOfWork.SaveAsync();

            return addresses.ToDto();
        }

        public async Task<ClientKycAddressDto> UpdateCustomerAddress(int customerId, ClientKycAddressDto addressDto)
        {
            var customerAddress = (await _unitOfWork.AddressRepository.SelectWhere(a => a.CustomerId == customerId)).ToList();
            if (customerAddress == null || customerAddress.Count == 0)
            {
                var addresses = addressDto.ToEntity();

                if (addresses.Count() == 0)
                    return null;

                foreach (var address in addresses)
                {
                    address.CreatedDate = DateTime.Now;
                    await _unitOfWork.AddressRepository.Insert(address);
                }
                await _unitOfWork.SaveAsync();

                return addresses.ToDto();
            }
            else
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();

                    //data for inserting updatehistory table
                    var user = await _applicationUserService.GetApplicationUser();
                    var updateHistory = new UpdateHistory
                    {
                        ModuleId = (int)EditDeleteHistoryModules.ClientKycAddress,
                        OldData = JsonConvert.SerializeObject(customerAddress, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        ChangedBy = user.Id,
                        ChangedDate = DateTime.Now,
                    };


                    var permanentAddress = customerAddress.Where(a => a.IsPermanentAddress).FirstOrDefault();
                    var currentAddress = customerAddress.Where(a => a.IsCurrentAddress).FirstOrDefault();

                    if (permanentAddress is not null)
                    {
                        permanentAddress.CountryId = addressDto.PermanentCountryId;
                        permanentAddress.ProvinceId = addressDto.PermanentProvinceId;
                        permanentAddress.DistrictId = addressDto.PermanentDistrictId;
                        permanentAddress.Municipality = addressDto.PermanentMunicipality;
                        permanentAddress.WardNo = addressDto.PermanentWardNo;
                        permanentAddress.Tole = addressDto.PermanentTole;
                        permanentAddress.PhoneNumber = addressDto.PermanentPhoneNumber;
                        permanentAddress.HouseNumber = addressDto.PermanentHouseNumber;
                        permanentAddress.Fax = addressDto.PermanentFax;
                        permanentAddress.IsCurrentAddress = addressDto.IsSameAddress;
                        permanentAddress.IsPermanentAddress = true;
                        permanentAddress.CreatedDate = DateTime.Now;
                        permanentAddress.CustomerId = addressDto.CustomerId;
                        permanentAddress.IsCurrentAddress = addressDto.IsSameAddress;
                        _unitOfWork.AddressRepository.Update(permanentAddress);

                        //data for update history table
                        updateHistory.IndividualId = permanentAddress.AddressId;
                        updateHistory.NewData = JsonConvert.SerializeObject(permanentAddress, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    }

                    if (addressDto.IsSameAddress && currentAddress != null && currentAddress.AddressId != permanentAddress.AddressId)
                    {
                        _unitOfWork.AddressRepository.Delete(currentAddress);
                    }

                    if (!addressDto.IsSameAddress)
                    {
                        if (currentAddress.AddressId == permanentAddress.AddressId)
                        {
                            currentAddress = addressDto.ToEntity().Where(a => a.IsCurrentAddress).FirstOrDefault();
                            await _unitOfWork.AddressRepository.Insert(currentAddress);
                        }
                        else
                        {
                            currentAddress.CountryId = addressDto.CurrentCountryId;
                            currentAddress.ProvinceId = addressDto.CurrentProvinceId;
                            currentAddress.DistrictId = addressDto.CurrentDistrictId;
                            currentAddress.Municipality = addressDto.CurrentMunicipality;
                            currentAddress.WardNo = addressDto.CurrentWardNo;
                            currentAddress.Tole = addressDto.CurrentTole;
                            currentAddress.PhoneNumber = addressDto.CurrentPhoneNumber;
                            currentAddress.HouseNumber = addressDto.CurrentHouseNumber;
                            currentAddress.Fax = addressDto.CurrentFax;
                            currentAddress.IsCurrentAddress = true;
                            currentAddress.IsPermanentAddress = false;
                            currentAddress.CreatedDate = DateTime.Now;
                            currentAddress.CustomerId = addressDto.CustomerId;

                            _unitOfWork.AddressRepository.Update(currentAddress);

                            //data for update history table
                            updateHistory.IndividualId = currentAddress.AddressId;
                            updateHistory.NewData = JsonConvert.SerializeObject(currentAddress, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                        }
                    }

                    //updating status
                    var customer = (await _unitOfWork.CustomerRepository.SelectWhereInclude(new string[] { nameof(Client) }, a => a.CustomerId == customerId)).SingleOrDefault();
                    if (customer.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                    {
                        customer.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());
                        _unitOfWork.ClientRepository.Update(customer.Client);
                    }

                    await _unitOfWork.UpdateHistoryRepository.Insert(updateHistory);
                    await _unitOfWork.SaveAsync();
                    await _unitOfWork.CommitAsync();

                    return (new List<Address> { permanentAddress, currentAddress }).ToDto();

                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackAsync();
                    throw;
                }
            }
            return null;
        }

        public async Task<BankAccountDto> GetCustomerBankAccount(int id)
        {
            var customer = (await _unitOfWork.CustomerRepository.SelectWhereInclude(new string[] { nameof(BankAccount) }, c => c.CustomerId == id)).FirstOrDefault();

            if (customer == null)
                return null;

            return customer.BankAccount.ToDto();
        }

        public async Task<BankAccountDto> SaveCustomerBankAccount(BankAccountDto bankAccountDto)
        {
            var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { nameof(BankAccount) }, c => c.CustomerId == bankAccountDto.CustomerId).FirstOrDefaultAsync();

            if (customer == null)
                return null;

            if (customer.BankAccount == null)
            {
                var bankAccount = bankAccountDto.ToEntity();

                bankAccount.CreatedDate = DateTime.Now;
                customer.BankAccount = bankAccount;

                _unitOfWork.CustomerRepository.Update(customer);
                await _unitOfWork.SaveAsync();

                return bankAccount.ToDto();
            }
            else
            {
                return null;
            }
        }

        public async Task<BankAccountDto> UpdateCustomerBankAccount(int customerId, BankAccountDto bankAccountDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { nameof(BankAccount), nameof(Client) }, c => c.CustomerId == bankAccountDto.CustomerId).FirstOrDefaultAsync();

                if (customer == null)
                    return null;

                if (customer.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                {
                    customer.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());
                    _unitOfWork.ClientRepository.Update(customer.Client);
                }

                if (customer.BankAccount == null)
                {
                    var bankAccount = bankAccountDto.ToEntity();

                    bankAccount.CreatedDate = DateTime.Now;
                    customer.BankAccount = bankAccount;
                    await _unitOfWork.BankAccountRepository.Insert(customer.BankAccount);
                    await _unitOfWork.SaveAsync();
                    await _unitOfWork.CommitAsync();

                    return bankAccount.ToDto();
                }
                else
                {
                    //data for inserting updatehistory table
                    var user = await _applicationUserService.GetApplicationUser();
                    var updateHistory = new UpdateHistory
                    {
                        ModuleId = (int)EditDeleteHistoryModules.ClientKycBankAccount,
                        IndividualId = customer.BankAccount.BankAccountId,
                        OldData = JsonConvert.SerializeObject(customer.BankAccount, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        ChangedBy = user.Id,
                        ChangedDate = DateTime.Now,
                    };


                    customer.BankAccount.AccountType = bankAccountDto.AccountType;
                    customer.BankAccount.AccountNo = bankAccountDto.AccountNo;
                    customer.BankAccount.BankId = bankAccountDto.BankId;
                    customer.BankAccount.BankBranchId = bankAccountDto.BankBranchId;
                    _unitOfWork.BankAccountRepository.Update(customer.BankAccount);

                    updateHistory.NewData = JsonConvert.SerializeObject(customer.BankAccount, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    await _unitOfWork.UpdateHistoryRepository.Insert(updateHistory);
                    await _unitOfWork.SaveAsync();
                    await _unitOfWork.CommitAsync();
                    return customer.BankAccount.ToDto();
                }

            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<OccupationDto> GetCustomerOccupation(int customerId)
        {
            var occupation = await _unitOfWork.OccupationRepository.SelectWhereQuery(o => o.CustomerId == customerId).FirstOrDefaultAsync();
            return occupation.ToDto();
        }

        public async Task<OccupationDto> SaveOccupation(OccupationDto occupationDto)
        {
            var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { "Occupation" }, c => c.CustomerId == occupationDto.CustomerId).FirstOrDefaultAsync();

            if (customer == null)
                return null;

            if (customer.Occupation == null)
            {
                var occupation = occupationDto.ToEntity();

                occupation.CreatedDate = DateTime.Now;
                customer.Occupation = occupation;
            }
            else
            {
                customer.Occupation.OccupationTypeId = occupationDto.OccupationTypeId;
                customer.Occupation.BusinessTypeId = occupationDto.BusinessTypeId;
                customer.Occupation.OrganisationName = occupationDto.OrganisationName;
                customer.Occupation.Address = occupationDto.Address;
                customer.Occupation.OccupationDesignationId = occupationDto.OccupationDesignationId;
                customer.Occupation.EmployeeID = occupationDto.EmployeeID;
                customer.Occupation.AnnualIncomeId = occupationDto.AnnualIncomeId;
                customer.Occupation.InvestmentCompanyInvolved = occupationDto.InvestmentCompanyInvolved;
                customer.Occupation.InvestmentCompanyName = occupationDto.InvestmentCompanyName;
                customer.Occupation.InvestmentCompanyDesignationId = (occupationDto.InvestmentCompanyDesignationId == 0) ? (int?)null : occupationDto.InvestmentCompanyDesignationId;
            }

            _unitOfWork.CustomerRepository.Update(customer);
            await _unitOfWork.SaveAsync();

            return customer.Occupation.ToDto();
        }


        public async Task<OccupationDto> UpdateOccupation(int customerId, OccupationDto occupationDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { nameof(Occupation), nameof(Client) }, c => c.CustomerId == occupationDto.CustomerId).FirstOrDefaultAsync();

                if (customer == null)
                    return null;

                if (customer.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                {
                    customer.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());
                    _unitOfWork.ClientRepository.Update(customer.Client);
                }

                if (customer.Occupation == null)
                {
                    var occupation = occupationDto.ToEntity();

                    occupation.CreatedDate = DateTime.Now;
                    customer.Occupation = occupation;
                    await _unitOfWork.OccupationRepository.Insert(occupation);
                }
                else
                {
                    //data for inserting updatehistory table
                    var user = await _applicationUserService.GetApplicationUser();
                    var updateHistory = new UpdateHistory
                    {
                        ModuleId = (int)EditDeleteHistoryModules.ClientKycOccupation,
                        IndividualId = customer.Occupation.OccupationId,
                        OldData = JsonConvert.SerializeObject(customer.Occupation, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        ChangedBy = user.Id,
                        ChangedDate = DateTime.Now,

                    };

                    customer.Occupation.OccupationTypeId = occupationDto.OccupationTypeId;
                    customer.Occupation.BusinessTypeId = occupationDto.BusinessTypeId;
                    customer.Occupation.OrganisationName = occupationDto.OrganisationName;
                    customer.Occupation.Address = occupationDto.Address;
                    customer.Occupation.OccupationDesignationId = occupationDto.OccupationDesignationId;
                    customer.Occupation.EmployeeID = occupationDto.EmployeeID;
                    customer.Occupation.AnnualIncomeId = occupationDto.AnnualIncomeId;
                    customer.Occupation.InvestmentCompanyInvolved = occupationDto.InvestmentCompanyInvolved;
                    customer.Occupation.InvestmentCompanyName = occupationDto.InvestmentCompanyName;
                    customer.Occupation.InvestmentCompanyDesignationId = (occupationDto.InvestmentCompanyDesignationId == 0) ? (int?)null : occupationDto.InvestmentCompanyDesignationId;

                    _unitOfWork.OccupationRepository.Update(customer.Occupation);

                    updateHistory.NewData = JsonConvert.SerializeObject(customer.Occupation, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    await _unitOfWork.UpdateHistoryRepository.Insert(updateHistory);
                }

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();

                return customer.Occupation.ToDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<Customer> GetCustomer(int id)
        {
            var customer = await _unitOfWork.CustomerRepository.GetById(id);
            _unitOfWork.CustomerRepository.Detach(customer);
            return customer;
        }

        public async Task<UserDocumentResponseDto> SaveUserDocument(UserDocumentDto userDocumentDto)
        {
            var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { "UserDocument" }, c => c.CustomerId == userDocumentDto.CustomerId).FirstOrDefaultAsync();

            if (customer == null)
                return null;

            var userDocumentResponseDto = await UploadUserDocument(customer.CustomerId, userDocumentDto);

            customer.UserDocument = new UserDocument
            {
                CustomerId = customer.CustomerId,
                ProfileImage = userDocumentResponseDto.ProfileImageFile,
                UserSelfieImage = userDocumentResponseDto.UserSelfieImageFile,
                CitizenshipFrontImage = userDocumentResponseDto.CitizenshipFrontImageFile,
                CitizenshipBackImage = userDocumentResponseDto.CitizenshipBackImageFile,
                ProofOfResidenceImage = userDocumentResponseDto.ProofOfResidenceImageFile,
                GuardianPhoto = userDocumentResponseDto.GuardianPhotoFile,
                GuardianCitizenshipFront = userDocumentResponseDto.GuardianCitizenshipFrontFile,
                GuardianCitizenshipBack = userDocumentResponseDto.GuardianCitizenshipBackFile,
                BirthRegistration = userDocumentResponseDto.BirthRegistrationFile,
                SignatureImage = userDocumentResponseDto.SignatureImageFile,
                NomineeProfileImage = userDocumentResponseDto.NomineeProfileImageFile,
                NomineeCitizenshipFrontImage = userDocumentResponseDto.NomineeCitizenshipFrontFile,
                NomineeCitizenshipBackImage = userDocumentResponseDto.NomineeCitizenshipBackFile,
                NomineeSignatureImage = userDocumentResponseDto.NomineeSignatureFile,
                CreatedDate = DateTime.Now,
                IsActive = true
            };



            await _unitOfWork.UserDocumentRepository.Insert(customer.UserDocument);
            await _unitOfWork.SaveAsync();

            return customer.ToUserDocumentResponseDto();
        }


        public async Task<UserDocumentResponseDto> UpdateUserDocument(int customerId, UserDocumentDto userDocumentDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { nameof(UserDocument), nameof(Client) }, c => c.CustomerId == userDocumentDto.CustomerId).FirstOrDefaultAsync();

                if (customer == null)
                    return null;

                if (customer.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                {
                    customer.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());
                    _unitOfWork.ClientRepository.Update(customer.Client);
                }

                if (customer.UserDocument == null)
                {
                    var userDocumentResponseDto = await UploadUserDocument(customer.CustomerId, userDocumentDto);

                    customer.UserDocument = new UserDocument
                    {
                        CustomerId = customer.CustomerId,
                        ProfileImage = userDocumentResponseDto.ProfileImageFile,
                        UserSelfieImage = userDocumentResponseDto.UserSelfieImageFile,
                        CitizenshipFrontImage = userDocumentResponseDto.CitizenshipFrontImageFile,
                        CitizenshipBackImage = userDocumentResponseDto.CitizenshipBackImageFile,
                        ProofOfResidenceImage = userDocumentResponseDto.ProofOfResidenceImageFile,
                        GuardianPhoto = userDocumentResponseDto.GuardianPhotoFile,
                        GuardianCitizenshipFront = userDocumentResponseDto.GuardianCitizenshipFrontFile,
                        GuardianCitizenshipBack = userDocumentResponseDto.GuardianCitizenshipBackFile,
                        BirthRegistration = userDocumentResponseDto.BirthRegistrationFile,
                        SignatureImage = userDocumentResponseDto.SignatureImageFile,
                        NomineeProfileImage = userDocumentResponseDto.NomineeProfileImageFile,
                        NomineeCitizenshipFrontImage = userDocumentResponseDto.NomineeCitizenshipFrontFile,
                        NomineeCitizenshipBackImage = userDocumentResponseDto.NomineeCitizenshipBackFile,
                        NomineeSignatureImage = userDocumentResponseDto.NomineeSignatureFile,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    await _unitOfWork.UserDocumentRepository.Insert(customer.UserDocument);
                }
                else
                {

                    //data for inserting updatehistory table
                    var user = await _applicationUserService.GetApplicationUser();
                    var updateHistory = new UpdateHistory
                    {
                        ModuleId = (int)EditDeleteHistoryModules.ClientKycDocument,
                        IndividualId = customer.UserDocument.UserDocumentId,
                        OldData = JsonConvert.SerializeObject(customer.UserDocument, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                        ChangedBy = user.Id,
                        ChangedDate = DateTime.Now,
                    };

                    var userDocumentResponseDto = await UploadUserDocument(customerId, userDocumentDto);
                    customer.UserDocument.ProfileImage = string.IsNullOrEmpty(userDocumentResponseDto.ProfileImageFile) ? customer.UserDocument.ProfileImage : userDocumentResponseDto.ProfileImageFile;
                    customer.UserDocument.UserSelfieImage = string.IsNullOrEmpty(userDocumentResponseDto.UserSelfieImageFile) ? customer.UserDocument.UserSelfieImage : userDocumentResponseDto.UserSelfieImageFile;
                    customer.UserDocument.CitizenshipFrontImage = string.IsNullOrEmpty(userDocumentResponseDto.CitizenshipFrontImageFile) ? customer.UserDocument.CitizenshipFrontImage : userDocumentResponseDto.CitizenshipFrontImageFile;
                    customer.UserDocument.CitizenshipBackImage = string.IsNullOrEmpty(userDocumentResponseDto.CitizenshipBackImageFile) ? customer.UserDocument.CitizenshipBackImage : userDocumentResponseDto.CitizenshipBackImageFile;
                    customer.UserDocument.ProofOfResidenceImage = string.IsNullOrEmpty(userDocumentResponseDto.ProofOfResidenceImageFile) ? customer.UserDocument.ProofOfResidenceImage : userDocumentResponseDto.ProofOfResidenceImageFile;
                    customer.UserDocument.GuardianPhoto = string.IsNullOrEmpty(userDocumentResponseDto.GuardianPhotoFile) ? customer.UserDocument.GuardianPhoto : userDocumentResponseDto.GuardianPhotoFile;
                    customer.UserDocument.GuardianCitizenshipFront = string.IsNullOrEmpty(userDocumentResponseDto.GuardianCitizenshipFrontFile) ? customer.UserDocument.GuardianCitizenshipFront : userDocumentResponseDto.GuardianCitizenshipFrontFile;
                    customer.UserDocument.GuardianCitizenshipBack = string.IsNullOrEmpty(userDocumentResponseDto.GuardianCitizenshipBackFile) ? customer.UserDocument.GuardianCitizenshipBack : userDocumentResponseDto.GuardianCitizenshipBackFile;
                    customer.UserDocument.BirthRegistration = string.IsNullOrEmpty(userDocumentResponseDto.BirthRegistrationFile) ? customer.UserDocument.BirthRegistration : userDocumentResponseDto.BirthRegistrationFile;
                    customer.UserDocument.SignatureImage = string.IsNullOrEmpty(userDocumentResponseDto.SignatureImageFile) ? customer.UserDocument.SignatureImage : userDocumentResponseDto.SignatureImageFile;
                    customer.UserDocument.NomineeProfileImage = string.IsNullOrEmpty(userDocumentResponseDto.NomineeProfileImageFile) ? customer.UserDocument.NomineeProfileImage : userDocumentResponseDto.NomineeProfileImageFile;
                    customer.UserDocument.NomineeCitizenshipFrontImage = string.IsNullOrEmpty(userDocumentResponseDto.NomineeCitizenshipFrontFile) ? customer.UserDocument.NomineeCitizenshipFrontImage : userDocumentResponseDto.NomineeCitizenshipFrontFile;
                    customer.UserDocument.NomineeCitizenshipBackImage = string.IsNullOrEmpty(userDocumentResponseDto.NomineeCitizenshipBackFile) ? customer.UserDocument.NomineeCitizenshipBackImage : userDocumentResponseDto.NomineeCitizenshipBackFile;
                    customer.UserDocument.NomineeSignatureImage = string.IsNullOrEmpty(userDocumentResponseDto.NomineeSignatureFile) ? customer.UserDocument.NomineeSignatureImage : userDocumentResponseDto.NomineeSignatureFile;

                    _unitOfWork.UserDocumentRepository.Update(customer.UserDocument);

                    updateHistory.NewData = JsonConvert.SerializeObject(customer.UserDocument, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    await _unitOfWork.UpdateHistoryRepository.Insert(updateHistory);
                }


                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();

                return customer.ToUserDocumentResponseDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<UserDocumentResponseDto> UploadUserDocument(int customerId, UserDocumentDto userDocumentDto)
        {
            var profileImage = await _imageProcessingService.UploadImage(userDocumentDto.ProfileImage, "pp" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var selfieImage = await _imageProcessingService.UploadImage(userDocumentDto.UserSelfieImage, "sp" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var citizenshipFrontImage = await _imageProcessingService.UploadImage(userDocumentDto.CitizenshipFrontImage, "cf" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var citzenshipBackImage = await _imageProcessingService.UploadImage(userDocumentDto.CitizenshipBackImage, "cb" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var proofOfResidenceImage = await _imageProcessingService.UploadImage(userDocumentDto.ProofOfResidenceImage, "pr" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var guardianPhoto = await _imageProcessingService.UploadImage(userDocumentDto.GuardianPhoto, "gf" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var guardianCitizenshipFront = await _imageProcessingService.UploadImage(userDocumentDto.GuardianCitizenshipFront, "gf" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var guardianCitizenshipBack = await _imageProcessingService.UploadImage(userDocumentDto.GuardianCitizenshipBack, "gb" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var birthRegistrationImage = await _imageProcessingService.UploadImage(userDocumentDto.BirthRegistration, "cf" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var signatureImage = await _imageProcessingService.UploadImage(userDocumentDto.SignatureImage, "sg" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var nomineeProfileImage = await _imageProcessingService.UploadImage(userDocumentDto.NomineeProfile, "np" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var nomineeCitizenshipFrontImage = await _imageProcessingService.UploadImage(userDocumentDto.NomineeCitizenshipFront, "nc" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var nomineeCitizenshipBackImage = await _imageProcessingService.UploadImage(userDocumentDto.NomineeCitizenshipBack, "nb" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());
            var nomineeSignatureImage = await _imageProcessingService.UploadImage(userDocumentDto.NomineeSignature, "ns" + DateTime.Now.ToFileTime().ToString() + "." + customerId.ToString());

            return new UserDocumentResponseDto
            {
                ProfileImageFile = profileImage,
                UserSelfieImageFile = selfieImage,
                CitizenshipFrontImageFile = citizenshipFrontImage,
                CitizenshipBackImageFile = citzenshipBackImage,
                ProofOfResidenceImageFile = proofOfResidenceImage,
                GuardianPhotoFile = guardianPhoto,
                GuardianCitizenshipFrontFile = guardianCitizenshipFront,
                GuardianCitizenshipBackFile = guardianCitizenshipBack,
                BirthRegistrationFile = birthRegistrationImage,
                SignatureImageFile = signatureImage,
                NomineeProfileImageFile = nomineeProfileImage,
                NomineeCitizenshipFrontFile = nomineeCitizenshipFrontImage,
                NomineeCitizenshipBackFile = nomineeCitizenshipBackImage,
                NomineeSignatureFile = nomineeSignatureImage
            };
        }

        public async Task<UserDocumentResponseDto> GetCustomerDocument(int id)
        {
            var customer = await _unitOfWork.CustomerRepository.SelectWhereIncludeQuery(new string[] { nameof(Customer.UserDocument) }, c => c.CustomerId == id).FirstOrDefaultAsync();

            return customer.ToUserDocumentResponseDto();
        }

        public async Task<ConfirmDto> GetConfirmDto(int customerId)
        {
            var customer = await _unitOfWork.CustomerRepository.GetById(customerId);

            if (customer is null)
                return null;

            return customer.ToConfirmDto();
        }

        public async Task<ConfirmDto> UpdateConfirmDto(int customerId, ConfirmDto confirmDto)
        {
            var customer = await _unitOfWork.CustomerRepository.GetById(customerId);

            if (customer is null)
                return null;

            customer.ApplicantName = confirmDto.ApplicantName;
            customer.ReferredBy = confirmDto.ReferredBy;
            customer.CompanyBranchId = confirmDto.CompanyBranchId;
            customer.SubmittedDate = DateTime.Now;
            _unitOfWork.CustomerRepository.Update(customer);
            await _unitOfWork.SaveAsync();

            var client = (await _unitOfWork.ClientRepository.SelectWhere(c => c.Customer.CustomerId == customerId)).FirstOrDefault();
            client.IsValidated = true;

            client.StatusId = int.Parse(_configuration["FormStatus:KYC:Complete"].ToString());

            _unitOfWork.ClientRepository.Update(client);
            await _unitOfWork.SaveAsync();


            return customer.ToConfirmDto();
        }


        public async Task<ClientKycDto> GetClientKyc(int id)
        {
            var includes = new string[]
            {
                nameof(Customer.District),
                nameof(Customer.PassportDistrict),
                nameof(Customer.AbroadCustomerDetail),
                $"{nameof(Customer.AbroadCustomerDetail)}.{nameof(AbroadCustomerDetail.Relationship)}",
                nameof(Customer.Occupation),
                $"{nameof(Customer.Occupation)}.{nameof(Occupation.OccupationType)}",
                $"{nameof(Customer.Occupation)}.{nameof(Occupation.BusinessType)}",
                $"{nameof(Customer.Occupation)}.{nameof(Occupation.AnnualIncome)}",
                $"{nameof(Customer.Occupation)}.{nameof(Occupation.InvestmentCompanyDesignation)}",
                $"{nameof(Customer.Occupation)}.{nameof(Occupation.OccupationDesignation)}",
                nameof(Customer.BankAccount),
                $"{nameof(Customer.BankAccount)}.{nameof(BankAccount.Bank)}",
                $"{nameof(Customer.BankAccount)}.{nameof(BankAccount.BankBranch)}",
                nameof(Customer.Addresses),
                $"{nameof(Customer.Addresses)}.{nameof(Address.District)}",
                $"{nameof(Customer.Addresses)}.{nameof(Address.Country)}",
                $"{nameof(Customer.Addresses)}.{nameof(Address.Province)}",
                nameof(Customer.UserDocument),
                nameof(Customer.Nominee),
                $"{nameof(Customer.Nominee)}.{nameof(Nominee.Relationship)}",
                nameof(Customer.Guardian),
                $"{nameof(Customer.Guardian)}.{nameof(Guardian.Relationship)}",
                nameof(Customer.CompanyBranch)
            };

            var clientKyc = (await _unitOfWork.CustomerRepository.SelectWhereInclude(includes, c => c.CustomerId == id)).FirstOrDefault();

            return clientKyc.ToDto();
        }
        public async Task<ModelStateDictionary> ValidateClientKyc(int userId)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new string[]
            {
                nameof(Customer.AbroadCustomerDetail),
                nameof(Customer.Occupation),
                nameof(Customer.BankAccount),
                nameof(Customer.Addresses),
                nameof(Customer.UserDocument),
                nameof(Customer.Nominee),
                nameof(Customer.Guardian)
            };

            var user = (await _unitOfWork.CustomerRepository.SelectWhereInclude(includes, u => u.CustomerId == userId)).FirstOrDefault();

            if (user is null)
                modelState.AddModelError(nameof(User), "User in invalid.");

            if (user.KeepNominee && user.Nominee is null)
                modelState.AddModelError(nameof(user.Nominee), "Invalid Nominee Detail");

            if (user.IsMinorAccount && user.Guardian is null)
                modelState.AddModelError(nameof(user.Guardian), "Guardian Detail is required.");

            if (user.IsOutsideNepal && user.AbroadCustomerDetail is null)
                modelState.AddModelError(nameof(user.AbroadCustomerDetail), "Abroad customer detail is required.");

            if (user.BankAccount is null)
                modelState.AddModelError(nameof(BankAccount), "Bank account detail is required.");

            if (user.Occupation is null)
                modelState.AddModelError(nameof(user.Occupation), "Occupation Detail is required.");

            if (user.Addresses is null || user.Addresses.Count == 0)
                modelState.AddModelError(nameof(user.Addresses), "Address detail is required.");
            
            var applicationUser = await _applicationUserService.GetApplicationUser();
            var userDetail = await _userService.GetUserById(applicationUser.UserId);

            if (userDetail.RoleName == _configuration["PmsSettings:Role.Client"] && user.UserDocument is null)
                    modelState.AddModelError(nameof(user.UserDocument), "User document is required.");

            return modelState;
        }

        public async Task<ClientKycDto> GetClientKycByUser(string id)
        {
            try
            {
                var includes = new string[]
              {
               nameof(Customer.Client),
               nameof(Customer.AbroadCustomerDetail),
               nameof(Customer.Occupation),
               nameof(Customer.BankAccount),
               nameof(Customer.Addresses),
               nameof(Customer.UserDocument)
              };
                var clientKyc = (await _unitOfWork.CustomerRepository.SelectWhereInclude(includes, c => c.Client.ApplicationUser.UserId == id)).FirstOrDefault();
                return clientKyc.ToDto();
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        public async Task<ModelStateDictionary> ValidateClientContactLogin(PersonalInfoDto personalInfo)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var user = await _userManager.FindByNameAsync(personalInfo.ContactNo);
            if (user != null) //check if user already exists only
            {
                //// if contact number already exists  & UserAuthenticationcheck not authentied not logged in not then alreadyexists
                //if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                //{
                //    var applicationUser = await _applicationUserService.GetApplicationUser();
                //    if (applicationUser.LoginName != personalInfo.ContactNo)
                //    {
                //        modelState.AddModelError(nameof(Customer), $"Login with the {personalInfo.ContactNo} registered valid LoginName!");
                //    }
                //}
                //else
                //{
                modelState.AddModelError(nameof(Customer.ContactNo), "Already Exists! Use Another Contact Number Or Please Login!");
                //}
            }
            return modelState;
        }

        public ModelStateDictionary ValidateOccupation(OccupationDto dto)
        {
            var modelstate = new ModelStateDictionary();

            if (!_configuration["PmsSettings:OccupationType"].Split(',').Contains(dto.OccupationTypeId.ToString()))
            {
                if (dto.BusinessTypeId <= 0 || dto.BusinessTypeId == null)
                    modelstate.AddModelError(nameof(Occupation.BusinessTypeId), $"{nameof(Occupation.BusinessTypeId)} is required.");

                if (dto.OccupationDesignationId <= 0 || dto.OccupationDesignationId == null)
                    modelstate.AddModelError(nameof(Occupation.BusinessTypeId), $"{nameof(Occupation.OccupationDesignationId)} is required.");

                if (string.IsNullOrEmpty(dto.OrganisationName))
                    modelstate.AddModelError(nameof(Occupation.OrganisationName), $"{nameof(Occupation.OrganisationName)} is required.");

                if (string.IsNullOrEmpty(dto.Address))
                    modelstate.AddModelError(nameof(Occupation.Address), $"{nameof(Occupation.Address)} is required.");
            }

            return modelstate;
        }

        public async Task<ModelStateDictionary> ValidateClientEmail(PersonalInfoDto personalInfoDto)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var Email = (await _unitOfWork.CustomerRepository.SelectWhere(u => u.Email.ToLower() == personalInfoDto.Email.ToLower())).FirstOrDefault();
            if (Email is not null)
                modelState.AddModelError(nameof(Customer.Email), "Email Already Exists");
            return modelState;
        }
    }
}
