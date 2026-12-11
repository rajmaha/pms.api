using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PMS.Entity.DTO;
using PMS.Entity.DTO.ClientKycDtos;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Infrastructure;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace PMS.Services.Services
{
    public class ClientService : IClientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IConfiguration _configuration;
        private readonly IRejectedDetailsService _rejectedDetailsService;
        private IHttpContextAccessor _httpContextAccessor;

        public ClientService(IUnitOfWork unitOfWork, IApplicationUserService applicationUserService, IRejectedDetailsService rejectedDetailsService, IDeleteHistoryService deleteHistoryService, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _applicationUserService = applicationUserService;
            _deleteHistoryService = deleteHistoryService;
            _configuration = configuration;
            _rejectedDetailsService = rejectedDetailsService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<ClientSearchDto>> SearchClient(string name, string accountNo)
        {
            var includes = new[] { nameof(Client.Customer), nameof(Client.Institution) };

            var clientList = new List<Client>();

            if (!string.IsNullOrEmpty(accountNo))
            {
                clientList = (await _unitOfWork.ClientRepository.SelectWhereInclude(includes, c => c.ClientAccountNo == accountNo && c.IsActive && c.IsApproved)).ToList();
            }
            else
            {
                clientList = (await _unitOfWork.ClientRepository.SelectWhereInclude(includes,
                    c => c.IsActive
                    && c.IsApproved
                    && (EF.Functions.Like(c.Customer.FirstName, $"%{name}%")
                    || EF.Functions.Like(c.Customer.MiddleName, $"%{name}%")
                    || EF.Functions.Like(c.Customer.LastName, $"%{name}%")
                    || EF.Functions.Like(c.Institution.Name, $"%{name}%"))))
                    .ToList();
            }

            return clientList.Select(c => c.ToSearchDto());
        }

        public async Task<PagedObject<ClientDto>> GetClientList(string name, string accountNo, string email, string mobileNumber, ClientType clientType, int pageSize, int pageNo, bool? isApproved, int StatusId, bool? isRejected)
        {
            var includes = new[] {
                nameof(Client.ApplicationUser),
                nameof(Client.Customer),
                nameof(Client.Institution),
                $"{nameof(Client.Customer)}.{nameof(Customer.Addresses)}",
                $"{nameof(Client.Institution)}.{nameof(Institution.Address)}",
                $"{nameof(Client.Institution)}.{nameof(Institution.Address)}.{nameof(Address.District)}",
                $"{nameof(Client.FormStatus)}",
                 $"{nameof(Client.Customer)}.{nameof(Customer.Addresses)}.{nameof(Address.District)}",
                };

            //var rejectedList = await _rejectedDetailsService.GetRejectedDetails(RejectedModules.ClientKyc);
            var rejectedData = await _rejectedDetailsService.GetRejectedDetailsByModule(RejectedModules.ClientKyc);
            var clientList = await _unitOfWork.ClientRepository.SelectWhereIncludeQuery(includes, c => ((string.IsNullOrEmpty(name) && string.IsNullOrEmpty(mobileNumber) && string.IsNullOrEmpty(email))
                           ||
                           (!string.IsNullOrEmpty(name) && (EF.Functions.Like(c.Customer.FirstName, $"%{name}%")
                           || EF.Functions.Like(c.Customer.MiddleName, $"%{name}%")
                           || EF.Functions.Like(c.Customer.LastName, $"%{name}%")
                           || EF.Functions.Like(c.Institution.Name, $"%{name}%")))
                           ||
                           (!string.IsNullOrEmpty(mobileNumber) && (EF.Functions.Like(c.Customer.ContactNo, $"%{mobileNumber}%")
                           || EF.Functions.Like(c.Institution.ContactNo, $"%{mobileNumber}%")))
                           ||
                           (!string.IsNullOrEmpty(email) && (EF.Functions.Like(c.Customer.Email, $"%{email}%") || EF.Functions.Like(c.Institution.Email, $"%{email}%"))))
                           && (clientType == 0 || c.ClientType == clientType)
                           && (isApproved == null || c.IsApproved == isApproved)
                           && (StatusId == 0 || c.StatusId == StatusId)
                           && (c.IsActive == true)
                           //  && ((isRejected == null) || (isRejected == true ? rejectedList.Contains(c.Id) : !rejectedList.Contains(c.Id)))
                           && ((isRejected == null) || (isRejected == true ? c.StatusId == int.Parse(_configuration["FormStatus:KYC:Rejected"].ToString()) && rejectedData.Select(x => x.IndividualId).Contains(c.Id)
                                : c.StatusId != int.Parse(_configuration["FormStatus:KYC:Rejected"].ToString())))
                          ).PageAsync(pageSize, pageNo);
            var clientDtoList = new PagedObject<ClientDto>(clientList.Contents.ConvertAll(c =>
           {
               var client = c.ToDto();
               client.RejectedRemarks = rejectedData.Where(x => x.IndividualId == c.Id).OrderByDescending(x => x.Id).Select(x => x.Remarks).FirstOrDefault();
               return client;
           }
            ), clientList.TotalPages, clientList.CurrentPage);

            return clientDtoList;

        }

        public async Task<IEnumerable<Client>> UpdateClientStatus(IEnumerable<ClientApprovalDto> approvalDtos)
        {

            var clientIdList = approvalDtos.Select(a => a.ClientId);

            var clientList = await _unitOfWork.ClientRepository.SelectWhere(c => clientIdList.Contains(c.Id));

            foreach (var client in clientList)
            {
                client.StatusId = approvalDtos.Where(a => a.ClientId == client.Id).Select(a => a.StatusId).FirstOrDefault();

                _unitOfWork.ClientRepository.Update(client);
            }

            await _unitOfWork.SaveAsync();

            return clientList;
        }

        public async Task<List<ClientDto>> ApproveClient(List<int> clientIdList)
        {
            try
            {
                List<ClientKycDto> result = new List<ClientKycDto>();
                await _unitOfWork.BeginTransactionAsync();
                var clientList = await _unitOfWork.ClientRepository.SelectWhere(c => clientIdList.Contains(c.Id) && c.IsActive == true);

                foreach (var client in clientList)
                {
                    if (client.StatusId == int.Parse(_configuration["FormStatus:KYC:Incomplete"].ToString()))
                        continue;

                    client.IsApproved = true;
                    client.ApprovedByUser = await _applicationUserService.GetApplicationUser();
                    client.ApprovedDate = DateTime.Now;
                    _unitOfWork.ClientRepository.Update(client);
                }
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return clientList.Select(c => c.ToDto()).ToList();

            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        public async Task<bool> DeleteClient(int clientId, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var client = await _unitOfWork.ClientRepository.GetById(clientId);
                if (client is null)
                    return false;



                client.IsActive = false;
                _unitOfWork.ClientRepository.Update(client);

                var moduleId = client.ClientType == ClientType.Individual ? EditDeleteHistoryModules.ClientKycPersonal : EditDeleteHistoryModules.InstitutionKycPersonal;
                await _deleteHistoryService.InsertDeleteHistory(moduleId, clientId, deleteRemarks);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }

        public async Task<ModelStateDictionary> ValidateClientDelete(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[] { nameof(Client.Bills), nameof(Client.FixedDepositAccounts), nameof(Client.AccountHeads) };
            var clientList = (await _unitOfWork.ClientRepository.SelectWhereInclude(includes, x => x.Id == id)).SingleOrDefault();
            if (clientList.Bills.Count > 0)
                modelState.AddModelError(nameof(Client), "Cannot Delete Client ! Exists in Bills");
            if (clientList.FixedDepositAccounts.Count > 0)
                modelState.AddModelError(nameof(Client), "Cannot Delete Client ! Exists in FixedDepositAccounts");
            if (clientList.AccountHeads.Count > 0)
                modelState.AddModelError(nameof(Client), "Cannot Delete Client ! Exists in AccountHeads");
            return modelState;

        }
        public async Task<ClientDto> GetClientInfo(int id)
        {
            var Client = (await _unitOfWork.ClientRepository.SelectWhereInclude(new string[] { nameof(Customer), nameof(Institution) }, c => c.Id == id)).FirstOrDefault();
            return Client.ToDto();
        }

        public async Task<ClientDto> GetClient(int? customerId, int? insitutionId)
        {
            var includes = new[] {
                nameof(Client.ApplicationUser),
                nameof(Client.Customer),
                nameof(Client.Institution),
                $"{nameof(Client.Customer)}.{nameof(Customer.Addresses)}",
                $"{nameof(Client.Institution)}.{nameof(Institution.Address)}",
                $"{nameof(Client.Institution)}.{nameof(Institution.Address)}.{nameof(Address.District)}",
                $"{nameof(Client.FormStatus)}",
                 $"{nameof(Client.Customer)}.{nameof(Customer.Addresses)}.{nameof(Address.District)}",
                };

            var client = await _unitOfWork.ClientRepository.SelectWhereIncludeQuery(includes, c => (c.Customer == null || c.Customer.CustomerId == customerId) && (c.Institution == null || c.Institution.InstitutionId == insitutionId)).FirstOrDefaultAsync();

            return client.ToDto();
        }


        public async Task<bool> CheckEditPermission(int id)
        {
            if (!_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                return false;

            var applicationUser = await _applicationUserService.GetApplicationUser();
            var client = await GetClient(applicationUser.Id);

            var claims = _applicationUserService.GetClaim(MenuName.CLIENT_MANAGEMENT.ToString());
            if ((client != null
                && ((client.ClientType == ClientType.Individual.ToString() && client.Customer?.PersonalInfo.CustomerId == id)
                    || (client.ClientType == ClientType.Institution.ToString() && client.Institution?.InstitutionId == id)))
                || (claims.Count() > 0
                && claims.Where(c => c.Value == TaskName.UPDATE.ToString() || c.Value == TaskName.CREATE.ToString() || c.Value == TaskName.READ.ToString()).Count() > 0))
                return true;

            return false;
        }

        public async Task<ClientDto> GetClient(int applicationUserId)
        {
            var client = (await _unitOfWork.ClientRepository.SelectWhereInclude(new string[] { nameof(Customer), nameof(Institution), nameof(FormStatus) }, c => c.ApplicationUserId == applicationUserId)).FirstOrDefault();
            return client.ToDto();
        }

        public async Task<IEnumerable<ClientSearchDto>> GetClientBySearch(string name, int? limit)
        {
            var includes = new[] {
                nameof(Client.Customer),
                nameof(Client.Institution)
                };

            var data = (await _unitOfWork.ClientRepository.SelectWhereInclude(includes,c => EF.Functions.Like(c.Customer.FirstName, $"%{name}%")
                          || EF.Functions.Like(c.Customer.MiddleName, $"%{name}%")
                          || EF.Functions.Like(c.Customer.LastName, $"%{name}%")
                          || EF.Functions.Like(c.Institution.Name, $"%{name}%")
                          && c.IsActive
                          ))
                .Take(limit ?? 50);
            return data.Select(c => c.ToSearchDto());
        }
    }
}
