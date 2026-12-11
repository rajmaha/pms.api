using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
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
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IBrokerService
    {
        public Task<bool> DeleteBroker(int id, string deleteRemarks);
        public Task<BrokerDto> GetBrokerInfo(int id);
        public Task<IEnumerable<BrokerDto>> GetBrokerInfoAll();
        public Task<BrokerDto> SaveBrokerInfo(BrokerDto brokerInfo);
        public Task<BrokerDto> UpdateBrokerInfo(int id, BrokerDto brokerInfo);
        Task<ModelStateDictionary> ValidateBroker(int? id, string brokerName, string brokerNumber);

        Task<ModelStateDictionary> ValidateBrokeDelete(int id);
        Task<IEnumerable<BrokerDto>> GetBrokerBySearch(string search, int? limit);
    }

    public class BrokerService : IBrokerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUpdateHistoryService<Broker> _updateHistoryService;
        private readonly IApplicationUserService _applicationUserService;
        private readonly IDeleteHistoryService _deleteHistoryService;
        private readonly IAccountHeadService _accountHeadService;
        private readonly IConfiguration _configuration;


        public BrokerService(IUnitOfWork unitOfWork,
            IUpdateHistoryService<Broker> updateHistoryService,
            IAccountHeadService accountHeadService,
            IClientService clientService,
            IConfiguration configuration,
            IDeleteHistoryService deleteHistoryService)
        {
            _unitOfWork = unitOfWork;
            _updateHistoryService = updateHistoryService;
            _deleteHistoryService = deleteHistoryService;
            _accountHeadService = accountHeadService;
            _configuration = configuration;
        }

        //get broker by id....
        public async Task<BrokerDto> GetBrokerInfo(int id)
        {
            var broker = (await _unitOfWork.BrokerRepository.SelectWhereInclude(new string[] { nameof(Broker.Contacts) }, b => b.BrokerId == id && b.IsActive == true)).FirstOrDefault();

            return broker.ToDto();
        }

        //get list of broker at once....

        //TODO: Fix issue of object cycle
        public async Task<IEnumerable<BrokerDto>> GetBrokerInfoAll()
        {
            //  var brokerList = await _unitOfWork.BrokerRepository.GetAllInclude(new string[] { nameof(Broker.Contacts) });
            var brokerList = await _unitOfWork.BrokerRepository.SelectWhereInclude(new string[] { nameof(Broker.Contacts) }, x => x.IsActive == true);

            return brokerList.Select(b => b.ToDto());
        }

        //post broker....
        public async Task<BrokerDto> SaveBrokerInfo(BrokerDto brokerDto)
        {
            var broker = brokerDto.ToEntity();
            broker.IsActive = true;

            var accountHeadDto = new AccountHeadDto();

            accountHeadDto.Name = brokerDto.BrokerName + " (" + brokerDto.BrokerNo + ")";
            accountHeadDto.AccountTypeId = int.Parse(_configuration["AccountTypeId:Broker"]); //static 7
            accountHeadDto.IsSystem = true;
            accountHeadDto.ClientId = null;
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var accounthead = await _accountHeadService.SaveAccountHead(accountHeadDto);
                broker.CreatedDate = DateTime.Now;
                broker.AccountHeadId = accounthead.Id;
                await _unitOfWork.BrokerRepository.Insert(broker);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
            return broker.ToDto();
        }

        //update broker....
        public async Task<BrokerDto> UpdateBrokerInfo(int id, BrokerDto brokerDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var broker = await _unitOfWork.BrokerRepository.GetById(id);
                if (broker == null)
                    return null;

                broker.BrokerName = brokerDto.BrokerName;
                broker.BrokerNo = brokerDto.BrokerNo;
                broker.Address = brokerDto.Address;
                broker.PhoneNumber = brokerDto.PhoneNumber;
                broker.PanNumber = brokerDto.PanNumber;
                broker.Fax = brokerDto.Fax;

                _unitOfWork.BrokerRepository.Update(broker);
                if (brokerDto.Contacts != null)
                {

                    foreach (var contact in brokerDto.Contacts)
                    {
                        contact.BrokerId = brokerDto.BrokerId;
                        if (contact.ContactId == 0)
                            await _unitOfWork.ContactRepository.Insert(contact.ToEntity());
                        else
                            _unitOfWork.ContactRepository.Update(contact.ToEntity());
                    }

                }
                //inserting data to update history
                var OldData = (await _unitOfWork.BrokerRepository.SelectWhereInclude(new[] { nameof(broker.Contacts) }, x => x.BrokerId == id)).SingleOrDefault();

                var NewData = broker;
                await _updateHistoryService.InsertUpdateHistory(EditDeleteHistoryModules.BrokerSetup, id, OldData, NewData, null);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return broker.ToDto();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        //Delete....
        public async Task<bool> DeleteBroker(int id, string deleteRemarks)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var broker = await _unitOfWork.BrokerRepository.GetById(id);
                if (broker is null)
                    return false;

                broker.IsActive = false;

                _unitOfWork.BrokerRepository.Update(broker);
                await _deleteHistoryService.InsertDeleteHistory(EditDeleteHistoryModules.BrokerSetup, id, deleteRemarks);
                await _unitOfWork.SaveAsync();
                await _unitOfWork.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }

        }


        //vadidate check for dublicate broker....
        public async Task<ModelStateDictionary> ValidateBroker(int? id, string brokerName, string brokerNumber)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var broker = (await _unitOfWork.BrokerRepository.SelectWhere(b => b.BrokerId != id && (b.BrokerName == brokerName || b.BrokerNo == brokerNumber) && b.IsActive)).ToList();

            if (broker.Any())
                modelState.AddModelError(nameof(Broker), "Name Or Broker Number already exists. ");
            return modelState;
        }

        public async Task<ModelStateDictionary> ValidateBrokeDelete(int id)
        {
            ModelStateDictionary modelState = new ModelStateDictionary();
            var includes = new[] {
                nameof(Broker.Bills),
                nameof(Broker.BrokerClientCodes),
                nameof(Broker.DealerOrders),
                nameof(Broker.FloorsheetImports),
                nameof(Broker.StockTransactions),
            };
            var brokerList = (await _unitOfWork.BrokerRepository.SelectWhereInclude(includes, x => x.BrokerId == id)).SingleOrDefault();
            if (brokerList.Bills.Count > 0 || brokerList.FloorsheetImports.Count > 0 || brokerList.StockTransactions.Count > 0 || brokerList.BrokerClientCodes.Count > 0 || brokerList.DealerOrders.Count > 0)
            {
                List<string> errorMessage = new List<string>();
                if (brokerList.Bills.Count > 0)
                    errorMessage.Add("Bill");
                if (brokerList.FloorsheetImports.Count > 0)
                    errorMessage.Add("FloorsheetImports");
                if (brokerList.StockTransactions.Count > 0)
                    errorMessage.Add("StockTransactions");
                if (brokerList.BrokerClientCodes.Count > 0)
                   errorMessage.Add("BrokerClientCode");
                if (brokerList.DealerOrders.Count > 0)
                    errorMessage.Add("DealerOrders");
                modelState.AddModelError(nameof(Broker),string.Concat("Cannot Delete Broker! Exist in ",string.Join(",",errorMessage)));
            }
            return modelState;
        }

        public async Task<IEnumerable<BrokerDto>> GetBrokerBySearch(string search, int? limit)
        {
           
            var data = (await _unitOfWork.BrokerRepository.SelectWhere(x => EF.Functions.Like(x.BrokerName, $"%{search}%")
                           || EF.Functions.Like(x.BrokerNo, $"%{search}%")  
                           && x.IsActive
                          ))
                .Take(limit ?? 50);
            return data.Select(c => c.ToDto());
        }
    }
}
