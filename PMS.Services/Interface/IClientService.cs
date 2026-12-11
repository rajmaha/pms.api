using Microsoft.AspNetCore.Mvc.ModelBinding;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PMS.Services.Interface
{
    public interface IClientService
    {
        Task<List<ClientDto>> ApproveClient(List<int> clientIdList);
        Task<PagedObject<ClientDto>> GetClientList(string name, string accountNo, string email, string mobileNumber, ClientType clientType, int pageSize, int pageNumber, bool? isApproved,int statusId, bool? isRejected);
        Task<IEnumerable<ClientSearchDto>> SearchClient(string name, string accountNo);
        Task<IEnumerable<Client>> UpdateClientStatus(IEnumerable<ClientApprovalDto> approvalDtos);

        Task<ModelStateDictionary> ValidateClientDelete(int id);
        Task<bool> DeleteClient(int clientId, string deleteRemarks);
        Task<ClientDto> GetClientInfo(int id);

        Task<ClientDto> GetClient(int? customerId, int? insitutionId);

        Task<bool> CheckEditPermission(int applicationUserId);
        Task<ClientDto> GetClient(int applicationUserId);
        Task<IEnumerable<ClientSearchDto>> GetClientBySearch(string name, int? limit);
    }
}