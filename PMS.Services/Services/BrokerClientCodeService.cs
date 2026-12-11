using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Interface;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IBrokerClientCodeService
    {
        Task<bool> deleteBrokerClientCode(int id, string deleteRemarks);
        //Task<IEnumerable<BrokerClientCodeDto>> GetBrokerClientCode();
        Task<BrokerClientCodeDto> GetBrokerClientCodeById(int? id);
        Task<UserClientCodeDto> SaveBrokerClientCode(UserClientCodeDto dto);
        Task<IEnumerable<BrokerClientCodeDto>> SearchBrokerClientCode(int? brokerId, int? customerId, string clientCode);
        Task<IEnumerable<PortfolioMappingDto>> GetClientDetailFromClientCode(IEnumerable<string> clientCodeList);

        /// <summary>
        /// Method to check if all client codes are mapped with clients.
        /// </summary>
        /// <param name="clientCodeList">List of client code</param>
        /// <returns>ModelStateDictionary containing list of client codes not mapped to clients seperated by new line character</returns>
        Task<ModelStateDictionary> CheckClientCodes(IEnumerable<string> clientCodeList);
        Task<BrokerClientCodeDto> UpdateBrokerClientCode(int id, BrokerClientCodeDto dto);

        /// <summary>
        /// Validate broker client code
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>ModelStateDictionary containing error details</returns>
        Task<ModelStateDictionary> ValidateBrokerClientCode(UserClientCodeDto dto);
    }

    public class BrokerClientCodeService : IBrokerClientCodeService
    {
        private IUnitOfWork _unitOfWork;
        private IUpdateHistoryService<BrokerClientCode> _updateHistoryService;
        private IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;

        public BrokerClientCodeService(IUnitOfWork unitOfWork, IUpdateHistoryService<BrokerClientCode> updateHistoryService, IApplicationUserService applicationUserService, IDeleteHistoryService deleteHistoryService)
        {
            _unitOfWork = unitOfWork;
            _updateHistoryService = updateHistoryService;
            _applicationUserService = applicationUserService;
            _deleteHistoryService = deleteHistoryService;
        }

        //get
        public async Task<IEnumerable<BrokerClientCodeDto>> GetBrokerClientCode(int clientId, int brokerId, string clientCode)
        {
            var includes = new string[]
            {
                nameof(BrokerClientCode.Client),
                $"{nameof(BrokerClientCode.Client)}.{nameof(Client.Customer)}",
                $"{nameof(BrokerClientCode.Client)}.{nameof(Client.Institution)}",
                nameof(BrokerClientCode.Broker)
            };
            var brokerClientCodeList = await _unitOfWork.BrokerClientCodeRepository.SelectWhereInclude(includes,
                b => (clientId == 0 || b.Client.Id== clientId)
                    && (brokerId == 0 || b.Broker.BrokerId == brokerId)
                    && (string.IsNullOrEmpty(clientCode) || b.ClientCode == clientCode));
            return brokerClientCodeList.Select(bcc => bcc.ToDto());
        }

        //get by id
        public async Task<BrokerClientCodeDto> GetBrokerClientCodeById(int? id)
        {
            var includes = new string[]
            {
                nameof(BrokerClientCode.Client),
                $"{nameof(BrokerClientCode.Client)}.{nameof(Client.Customer)}",
                $"{nameof(BrokerClientCode.Client)}.{nameof(Client.Institution)}",
                nameof(BrokerClientCode.Broker)
            };

            var brokerClientCode = (await _unitOfWork.BrokerClientCodeRepository.SelectWhereInclude(includes, bcc => bcc.Id == id && bcc.IsActive == true)).FirstOrDefault();
            if (brokerClientCode == null)
            {
                return null;
            }
            return brokerClientCode.ToDto();
        }

        //post
        public async Task<UserClientCodeDto> SaveBrokerClientCode(UserClientCodeDto dto)
        {
            var includes = new string[] { nameof(Client.Customer), nameof(Client.Institution) };

            var client = (await _unitOfWork.ClientRepository.SelectWhereInclude(includes, c => c.Id == dto.ClientId)).FirstOrDefault();

            if (client == null)
                return null;

            var clientCodes = dto.BrokerClientCodes.ToList().ConvertAll(b => b.ToEntity());
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                foreach (var clientCode in clientCodes)
                {
                    clientCode.ClientId = client.Id;
                    clientCode.CreatedDate = DateTime.Now;
                    clientCode.CreatedBy = (await _applicationUserService.GetApplicationUser()).Id;
                    if (clientCode.Id == 0)
                        await _unitOfWork.BrokerClientCodeRepository.Insert(clientCode);
                    else
                        _unitOfWork.BrokerClientCodeRepository.Update(clientCode);
                }

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();

                clientCodes = await _unitOfWork.BrokerClientCodeRepository.Get(include: b => b.Include(b => b.Client).ThenInclude(b => b.Customer)
                .Include(b => b.Client).ThenInclude(b => b.Institution)
                .Include(b => b.Broker),
                predicate: b => b.ClientId == dto.ClientId && b.IsActive).ToListAsync();

                return clientCodes.ToDto(client.Id);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        //delete
        public async Task<bool> deleteBrokerClientCode(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var brokerClientCode = await _unitOfWork.BrokerClientCodeRepository.GetById(id);
                if (brokerClientCode is null)
                    return false;
                brokerClientCode.IsActive = false;
                _unitOfWork.BrokerClientCodeRepository.Update(brokerClientCode);

                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.ClientnBrokerMappingSetup, id, deleteRemarks);

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return true;

            }
            catch (Exception)
            {

                throw;
            }

        }

        //filter
        public async Task<IEnumerable<BrokerClientCodeDto>> SearchBrokerClientCode(int? brokerId, int? clientId, string clientCode)
        {
            var includes = new string[]
            {
                nameof(BrokerClientCode.Client),
                $"{nameof(BrokerClientCode.Client)}.{nameof(Client.Customer)}",
                $"{nameof(BrokerClientCode.Client)}.{nameof(Client.Institution)}",
                nameof(BrokerClientCode.Broker)
            };

            var brokerclientCodeList = (await _unitOfWork.BrokerClientCodeRepository.SelectWhereInclude(includes,
                b => (brokerId == null || b.BrokerId == brokerId) && (clientId == null || b.ClientId == clientId) && (string.IsNullOrEmpty(clientCode) || b.ClientCode == clientCode) && b.IsActive == true)).ToList();
            return brokerclientCodeList.Select(brokerClientCode => brokerClientCode.ToDto());
        }

        public async Task<IEnumerable<PortfolioMappingDto>> GetClientDetailFromClientCode(IEnumerable<string> clientCodeList)
        {
            
            clientCodeList = clientCodeList.Distinct();

            var clientData = (await _unitOfWork.BrokerClientCodeRepository.GetClientCodePortfolioAccounts(clientCodeList));

            return clientData.Select(c => c.ToPortfolioMappingDto()).Distinct();
        }

        public async Task<ModelStateDictionary> CheckClientCodes(IEnumerable<string> clientCodeList)
        {
            var modelstate = new ModelStateDictionary();
            var brokerClientCodes = (await _unitOfWork.BrokerClientCodeRepository.SelectWhere(b => clientCodeList.Contains(b.ClientCode))).Select(b => b.ClientCode).ToList();
            var unmappedClientCodes = clientCodeList.ToList().Where(c => !brokerClientCodes.Contains(c));



            if (unmappedClientCodes.Count() > 0)
            {
                modelstate.AddModelError("Error", "Client not mapped for some client codes.");
                modelstate.AddModelError("ClientCodes", $"{string.Join(Environment.NewLine, unmappedClientCodes)}");
            }

            return modelstate;

        }
        public async Task<BrokerClientCodeDto> UpdateBrokerClientCode(int id, BrokerClientCodeDto dto)
        {
            try
            {
                var brokerclientcode = await _unitOfWork.BrokerClientCodeRepository.GetById(id);
                await _unitOfWork.BeginTransactionAsync();
                var OldData = brokerclientcode;
                if (brokerclientcode is null)
                    return null;
                brokerclientcode.ClientId = dto.ClientId;
                brokerclientcode.ClientCode = dto.ClientCode;
                brokerclientcode.BrokerId = dto.BrokerId;
                brokerclientcode.ChangedBy = (await _applicationUserService.GetApplicationUser()).Id;
                brokerclientcode.ChangedDate = DateTime.Now;
                _unitOfWork.BrokerClientCodeRepository.Update(brokerclientcode);

                var NewData = brokerclientcode;
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.ClientnBrokerMappingSetup, id, OldData, NewData, null);

                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();

                return await GetBrokerClientCodeById(id);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<ModelStateDictionary> ValidateBrokerClientCode(UserClientCodeDto dto)
        {
            var inputClientCodes = dto.BrokerClientCodes.Select(b => b.ClientCode);
            var inputBrokers = dto.BrokerClientCodes.Select(b => b.BrokerId);

            var clientCodes = await _unitOfWork.BrokerClientCodeRepository.Get(include: b => b.Include(b => b.Broker),
                predicate: b => b.ClientId == dto.ClientId && b.IsActive).ToListAsync();

            var duplicates = clientCodes.Where(c => inputClientCodes.Contains(c.ClientCode) || inputBrokers.Contains(c.BrokerId));

            var modelState = new ModelStateDictionary();

            if(duplicates.Count() > 0)
            {
                modelState.AddModelError("Error", "Duplicate client code or client code already entered for selected broker");
                modelState.AddModelError("Data", string.Join(',',duplicates.Select(d => $"{d.Broker.BrokerName}({d.ClientCode})")));
            }

            return modelState;
        }
    }
}
