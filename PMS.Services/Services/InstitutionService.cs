using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PMS.Entity.DTO;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.DTO.InstitutionDtos;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Common;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.Services.Services
{

    public class InstitutionService : IInstitutionService
    {
        private IUnitOfWork _unitOfWork;
        private IUserService _userService;
        private IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IAccountHeadService _accountHeadService;
        private readonly IUpdateHistoryService<Institution> _updateHistoryServiceIPersonal;
        private readonly IUpdateHistoryService<Address> _updateHistoryServiceIAddress;

        public InstitutionService(IUnitOfWork unitOfWork,
            IUserService userService,
            IHttpContextAccessor httpContext,
            IConfiguration configuration,
            UserManager<IdentityUser> userManager,
            IApplicationUserService applicationUserService,
            IAccountHeadService accountHeadService,
            IUpdateHistoryService<Institution> updateHistoryServiceIPersonal,
            IUpdateHistoryService<Address> updateHistoryServiceIAddress)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
            _httpContextAccessor = httpContext;
            _configuration = configuration;
            _userManager = userManager;
            _applicationUserService = applicationUserService;
            _accountHeadService = accountHeadService;
            _updateHistoryServiceIPersonal = updateHistoryServiceIPersonal;
            _updateHistoryServiceIAddress = updateHistoryServiceIAddress;
        }

        public async Task<InstitutionDto> GetInstitution(int id)
        {
            var institution = (await _unitOfWork.InstitutionRepository.SelectWhereInclude(new string[] { nameof(Institution.Address),
                $"{nameof(Institution.Address)}.{nameof(Address.District)}",
                $"{nameof(Institution.Address)}.{nameof(Address.Province)}",
                nameof(Institution.CompanyBranch)}, i => i.InstitutionId == id)).FirstOrDefault();

            return institution.ToDto();
        }

        public async Task<InstitutionDto> SaveInstitution(InstitutionDto institutionDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                string token = token = await _userService.CreateUser(institutionDto.InstitutionName, institutionDto.ContactNo, institutionDto.Email, _configuration["PmsSettings:Role.Client"]);

                var user = await _userManager.FindByNameAsync(institutionDto.ContactNo);

                var applicationUser = await _applicationUserService.GetApplicationUser();
                var clientApplicationUser = await _userService.GetApplicationUser(user.Id);

                var client = new Client
                {
                    CreatedDate = DateTime.Now,
                    CreatedBy = (applicationUser is null) ? clientApplicationUser.Id : applicationUser.Id,
                    ClientType = ClientType.Institution,
                    ApplicationUserId = clientApplicationUser.Id,
                    StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString())
                };

                await _unitOfWork.ClientRepository.Insert(client);
                await _unitOfWork.SaveAsync();

                var institution = institutionDto.ToEntity();

                institution.Client = client;
                await _unitOfWork.InstitutionRepository.Insert(institution);
                await _unitOfWork.SaveAsync();

                var accountHead = new AccountHeadDto();
                accountHead.Name = institution.Name + " (" + client.ClientAccountNo + ")";
                accountHead.AccountTypeId = 6;//Toto
                accountHead.ClientId = client.Id;
                await _accountHeadService.SaveAccountHead(accountHead);

                await _unitOfWork.CommitAsync();

                var institutionDTO = institution.ToDto();
                institutionDTO.SessionToken = token;
                return institutionDTO;
            }
            catch (Exception ex)
            {
                if (ex.GetType() != typeof(UserNameOrEmailAlreadyExist))
                    await _unitOfWork.RollbackAsync();
                throw new UserNameOrEmailAlreadyExist(ex.Message);
            }
        }

        public async Task<InstitutionDto> UpdateInstitution(int id, InstitutionDto institutionDto)
        {
            try
            {
                var includes = new string[]
            {
                nameof(Institution.Client),
            };
                await _unitOfWork.BeginTransactionAsync();

                var institution = (await _unitOfWork.InstitutionRepository.SelectWhereIncludeWithTracking(includes, x => x.InstitutionId == id)).SingleOrDefault();

                if (institution == null)
                    return null;

                var OldData = institution;
                institution.Name = institutionDto.InstitutionName;
                institution.ContactPerson = institutionDto.ContactPerson;
                institution.Email = institutionDto.Email;
                institution.InstitutionId = institutionDto.InstitutionId;
                institution.LegalStatusId = institutionDto.LegalStatusId;
                institution.Nationality = institutionDto.Nationality;
                institution.PanNo = institutionDto.PanNo;
                institution.PlaceOfRegistration = institutionDto.PlaceOfRegistration;
                institution.PrimaryBusinessActivity = institutionDto.PrimaryBusinessActivity;
                institution.RegisteringAuthority = institutionDto.RegisteringAuthority;
                institution.RegistrationDate = institutionDto.RegistrationDate;
                institution.RegistrationNo = institutionDto.RegistrationNo;
                institution.ContactNo = institutionDto.ContactNo;
                institution.DematNumber = institutionDto.DematNumber;

                if (institution.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                    institution.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());

                _unitOfWork.InstitutionRepository.Update(institution);

                var NewData = institution;
                await _updateHistoryServiceIPersonal.InsertUpdateHistory(EditDeleteHistoryModules.InstitutionKycPersonal, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();

                return institution.ToDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<InstitutionAddressDto> GetInstitutionAddress(int id)
        {
            var address = (await _unitOfWork.AddressRepository.SelectWhere(i => i.InstitutionId == id)).FirstOrDefault();

            return address.ToInstitutionAddressDto();
        }

        public async Task<InstitutionAddressDto> SaveInstitutionAddress(InstitutionAddressDto addressDto)
        {
            var institution = await _unitOfWork.InstitutionRepository.SelectWhereInclude(new string[] { nameof(Institution.Address) }, i => i.InstitutionId == addressDto.InstitutionId);

            if (institution == null)
                return null;

            var address = addressDto.ToEntity();
            address.CreatedDate = DateTime.Now;

            await _unitOfWork.AddressRepository.Insert(address);
            await _unitOfWork.SaveAsync();

            return address.ToInstitutionAddressDto();
        }

        public async Task<InstitutionAddressDto> UpdateInstitutionAddress(int id, InstitutionAddressDto addressDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var institution = (await _unitOfWork.InstitutionRepository.SelectWhereInclude(new string[] { nameof(Institution.Address), nameof(Institution.Client) }, i => i.InstitutionId == addressDto.InstitutionId)).FirstOrDefault();


                if (institution == null)
                    return null;

                if (institution.Client.StatusId != int.Parse(_configuration["FormStatus:KYC:Complete"].ToString()))
                {
                    institution.Client.StatusId = institution.Client.StatusId = int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString());
                    _unitOfWork.ClientRepository.Update(institution.Client);
                }

                if (institution.Address == null)
                {
                    var newAddress = addressDto.ToEntity();
                    newAddress.CreatedDate = DateTime.Now;

                    await _unitOfWork.AddressRepository.Insert(newAddress);
                    institution.Address = newAddress;
                }
                else
                {
                    //data for update History
                    var IndividualId = institution.Address.AddressId;
                    var OldData = institution.Address;//old data for update history

                    institution.Address.Municipality = addressDto.Municipality;
                    institution.Address.WardNo = addressDto.WardNo;
                    institution.Address.Tole = addressDto.Tole;
                    institution.Address.HouseNumber = addressDto.HouseNumber;
                    institution.Address.PhoneNumber = addressDto.PhoneNumber;
                    institution.Address.Fax = addressDto.Fax;
                    institution.Address.CountryId = addressDto.CountryId;
                    institution.Address.ProvinceId = addressDto.ProvinceId;
                    institution.Address.DistrictId = addressDto.DistrictId;
                    institution.Address.InstitutionId = addressDto.InstitutionId;

                    _unitOfWork.AddressRepository.Update(institution.Address);

                    var NewData = institution.Address;//new data for updatehistory

                    await _updateHistoryServiceIAddress.InsertUpdateHistory(EditDeleteHistoryModules.InsititutionKycAddress, id, OldData, NewData, null);

                    //await _unitOfWork.UpdateHistoryRepository.Insert(updateHistory);

                }

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();

                return institution.Address.ToInstitutionAddressDto();
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<InstitutionDto> UpdateConfirmData(int id, InstitutionConfirmDto confirmDto)
        {
            var institution = await _unitOfWork.InstitutionRepository.GetById(id);

            if (institution is null)
                return null;

            institution.CompanyBranchId = confirmDto.CompanyBranchId;
            institution.ApplicantName = confirmDto.ApplicantName;
            institution.ReferredBy = confirmDto.ReferredBy;
            institution.SubmittedDate = DateTime.Now;
            /*            institution.IsValidated = true;
            */
            _unitOfWork.InstitutionRepository.Update(institution);
            await _unitOfWork.SaveAsync();

            var clientFromCustomer = (await _unitOfWork.ClientRepository.SelectWhere(c => c.Institution.InstitutionId == id)).FirstOrDefault();
            clientFromCustomer.IsValidated = true;
            clientFromCustomer.StatusId = int.Parse(_configuration["FormStatus:KYC:Complete"].ToString());
            _unitOfWork.ClientRepository.Update(clientFromCustomer);
            await _unitOfWork.SaveAsync();


            return institution.ToDto();
        }

        public async Task<InstitutionConfirmDto> GetConfirmData(int id)
        {
            var institution = await _unitOfWork.InstitutionRepository.GetById(id);

            if (institution is null)
                return null;

            return institution.ToConfirmDto();
        }

        public async Task<InstitutionDetailDto> GetInstitutionDetail(int id)
        {
            var institution = (await _unitOfWork.InstitutionRepository.SelectWhereInclude(new string[] { nameof(Institution.Address), nameof(Institution.Client), nameof(Institution.LegalStatus), nameof(Institution.Country) }, i => i.InstitutionId == id)).FirstOrDefault();

            if (institution is null)
                return null;

            return institution.ToDetailDto();
        }

        public async Task<ModelStateDictionary> ValidateInstitution(int id)
        {

            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new string[]
            {
                nameof(Institution.Address)
            };

            var institution = (await _unitOfWork.InstitutionRepository.SelectWhereInclude(includes, u => u.InstitutionId == id)).FirstOrDefault();

            if (institution is null)
            {
                modelState.AddModelError(nameof(Institution), "Institution detail is invalid.");
            }

            if (institution.Address is null)
            {
                modelState.AddModelError(nameof(Address), "Institution Address is required.");
            }

            return modelState;
        }

        public async Task<ModelStateDictionary> ValidateInstitutionContactLogin(InstitutionDto institutionDto)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var user = await _userManager.FindByNameAsync(institutionDto.ContactNo);
            if (user != null)//check if user already exists only
            {
                modelState.AddModelError(nameof(Customer.ContactNo), "Already Exists! Use Another Contact Number Or Please Login!");
            }
            return modelState;
        }

        public async Task<ModelStateDictionary> ValidateInstitutionEmail(InstitutionDto institutionDto)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var Email = (await _unitOfWork.InstitutionRepository.SelectWhere(u => u.Email.ToLower() == institutionDto.Email.ToLower())).FirstOrDefault();
            if (Email is not null)
                modelState.AddModelError(nameof(Institution.Email), "Email Already Exists");
            return modelState;

        }
    }
}
