using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PMS.Entity.DTO;
using PMS.Entity.DTO.APIResultDto;
using PMS.Entity.Entity;
using PMS.Entity.EntityConfiguration;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using PMS.Services.Mapping;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace PMS.Services.Services
{
    public interface IVoucherService
    {
        Task<Voucher> UpdateVoucher(int id, VoucherDto voucherDto);
        Task<bool> DeleteVoucher(int id);
        Task<VoucherResult> PostJVApi(VoucherApiDto voucherDto);
        Task<IEnumerable<VoucherDetailsDto>> GetJournalVoucher(int accountHeadId);
        Task<VoucherDto> SetVoucherData(VoucherDto voucherDto, VoucherTransactionDto voucherTransactionDto);
    }
    public class VoucherService : IVoucherService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFiscalYearService _fiscalYearService;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly IAccountHeadService _accountHeadService;

        public VoucherService(IUnitOfWork unitOfWork, IFiscalYearService fiscalYearService, HttpClient httpClient, IConfiguration configuration, IAccountHeadService accountHeadService)
        {
            _unitOfWork = unitOfWork;
            _fiscalYearService = fiscalYearService;
            _httpClient = httpClient;
            _configuration = configuration;
            _accountHeadService = accountHeadService;

        }

        public async Task<Voucher> UpdateVoucher(int id, VoucherDto voucherDto)
        {
            var voucher = await _unitOfWork.VoucherRepository.GetById(id);
            if (voucher == null)
                return null;
            voucher.Amount = voucherDto.Amount;
            voucher.JournalVoucherType = voucherDto.JournalVoucherType;
            voucher.Remarks = voucherDto.Remarks;
            _unitOfWork.VoucherRepository.Update(voucher);
            await _unitOfWork.SaveAsync();
            return voucher;
        }

        public async Task<bool> DeleteVoucher(int id)
        {
            var voucher = await _unitOfWork.VoucherRepository.GetById(id);
            if (voucher == null)
                return false;
            voucher.IsActive = false;
            _unitOfWork.VoucherRepository.Update(voucher);
            await _unitOfWork.SaveAsync();
            return true;
        }

        public async Task<VoucherResult> PostJVApi(VoucherApiDto voucherDto)
        {
            var json = JsonConvert.SerializeObject(voucherDto);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            string url = _configuration["Accounting.Api:JournalVoucherUrl"];
            var responseMessage = await _httpClient.PostAsync(url, data);
            var result = await responseMessage.Content.ReadAsStringAsync();
            var jsonResult = JsonConvert.DeserializeObject<VoucherResult>(result);
            return jsonResult;
        }

        public async Task<IEnumerable<VoucherDetailsDto>> GetJournalVoucher(int accountHeadId)
        {
            var voucherDetails = await _unitOfWork.VoucherDetailsRepository.SelectWhere(v => v.AccountHeadId == accountHeadId);

            return voucherDetails.Select(v => v.ToDto());
        }


        public async Task<VoucherDto> SetVoucherData(VoucherDto voucherDto, VoucherTransactionDto voucherTransactionDto)
        {
            int? clientId = voucherTransactionDto.PortfolioAccountDTO.ClientId;
            var ClientAccountHead = (await _unitOfWork.AccountHeadRepository.SelectWhere(ah => ah.PortfolioAccountId == null && ah.ClientId == clientId)).FirstOrDefault();
            var PortfolioAccountHead = (await _unitOfWork.AccountHeadRepository.SelectWhere(ah => ah.PortfolioAccountId == voucherTransactionDto.PortfolioAccountDTO.Id)).FirstOrDefault();
            //voucherDto.TransactionDate = DateTime.Now;
            voucherDto.IsActive = true;
            var stockdirection = (StockDirection)voucherDto.JournalVoucherType;
            voucherDto.VoucherDetails = new List<VoucherDetailsDto>();
            string customerName = voucherTransactionDto.PortfolioAccountDTO.ClientName;


            int? AccountHeadFromId = 0;
            int? AccountHeadToId = 0;
            string narration = "";
            if (voucherTransactionDto.TransactionMethod == TransactionMethod.Stock)
            {
                if (stockdirection == StockDirection.Buy)
                {
                    if (voucherTransactionDto.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:StockDeposit"]))
                    {
                        AccountHeadFromId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                        AccountHeadToId = ClientAccountHead.Id;
                        narration = $@"Payable of Amount {voucherDto.Amount} from {customerName} ({ voucherTransactionDto.PortfolioAccountDTO.PortfolioAccountNumber}) as Stock Deposit";
                        if (voucherTransactionDto.CompanyName != null)
                        {
                            narration += $@" ({ voucherTransactionDto.StockSymbol} { voucherTransactionDto.Quantity} kitta @{ voucherTransactionDto.Rate})";
                        }
                    }
                    else
                    {
                        AccountHeadFromId = PortfolioAccountHead.Id;
                        AccountHeadToId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                        narration = $@"Payable { customerName} ({ voucherTransactionDto.PortfolioAccountDTO.PortfolioAccountNumber}) for stock purchase to broker { voucherTransactionDto.BrokerDto.BrokerName} ({ voucherTransactionDto.BrokerDto.BrokerNo}) of amount { voucherDto.Amount}";
                        if (voucherTransactionDto.CompanyName != null)
                        {
                            narration += $@" ({ voucherTransactionDto.StockSymbol} { voucherTransactionDto.Quantity} kitta @{ voucherTransactionDto.Rate})";
                        }
                    }
                }
                else if (stockdirection == StockDirection.Sell)
                {
                    AccountHeadFromId = voucherTransactionDto.BrokerDto.AccountHeadId;
                    AccountHeadToId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                    narration = $@"Payable {voucherTransactionDto.BrokerDto.BrokerName} ({voucherTransactionDto.BrokerDto.BrokerNo}) for stock sell to {customerName} ({voucherTransactionDto.PortfolioAccountDTO.PortfolioAccountNumber}) of amount {voucherDto.Amount} ({voucherTransactionDto.StockSymbol} {voucherTransactionDto.Quantity} kitta @{voucherTransactionDto.Rate})";
                }
                else if (voucherDto.JournalVoucherType == TransactionNature.Payment)
                {
                    AccountHeadFromId = int.Parse(_configuration["AccountHead:NabilInvestment"]); ;
                    AccountHeadToId = voucherTransactionDto.BrokerDto.AccountHeadId;
                    narration = $@"Payment of amount { voucherDto.Amount} of bill No { voucherDto.ReferenceNo} from { customerName} ({voucherTransactionDto.PortfolioAccountDTO.PortfolioAccountNumber}) to {voucherTransactionDto.BrokerDto.BrokerName} ({voucherTransactionDto.BrokerDto.BrokerNo})";
                    if(voucherTransactionDto.BillNo != null)
                        narration += $" of bill No { voucherTransactionDto.BillNo}";

                }
                else if (voucherDto.JournalVoucherType == TransactionNature.Receipt)
                {
                    AccountHeadFromId = int.Parse(_configuration["AccountHead:NabilInvestment"]); ;
                    AccountHeadToId = PortfolioAccountHead.Id;
                    narration = $@"Receipt of amount { voucherDto.Amount} to { customerName} ({ voucherTransactionDto.PortfolioAccountDTO.PortfolioAccountNumber})  from { voucherTransactionDto.BrokerDto.BrokerName} ({ voucherTransactionDto.BrokerDto.BrokerNo})";

                    if (voucherTransactionDto.BillNo != null)
                        narration += $" of bill No { voucherTransactionDto.BillNo}";
                }

            }

            else if (voucherTransactionDto.TransactionMethod == TransactionMethod.Cash)
            {
                if (voucherDto.JournalVoucherType == TransactionNature.Payable)
                {

                    if (voucherTransactionDto.TransactionTypeId == int.Parse(_configuration["TransactionTypeIds:InitialDeposit"]))
                    {
                        AccountHeadFromId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                        AccountHeadToId = ClientAccountHead.Id;
                        narration = $@"Payable of Amount {voucherDto.Amount} from {customerName} as Investment Amount";
                    }
                    else
                    {
                        AccountHeadFromId = PortfolioAccountHead.Id;
                        AccountHeadToId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                        narration = $@"Payable { customerName} ({ voucherTransactionDto.PortfolioAccountDTO.PortfolioAccountNumber}) for stock purchase to broker { voucherTransactionDto.BrokerDto.BrokerName} ({ voucherTransactionDto.BrokerDto.BrokerNo}) of amount { voucherDto.Amount}";
                        if (voucherTransactionDto.CompanyName != null)
                        {
                            narration += $@" ({ voucherTransactionDto.StockSymbol} { voucherTransactionDto.Quantity} kitta @{ voucherTransactionDto.Rate})";
                        }
                    }
                }
                //else if (voucherDto.JournalVoucherType == TransactionNature.Receivable)
                //{
                //    AccountHeadFromId = dynamicVoucherDto.BrokerDto.AccountHeadId;
                //    AccountHeadToId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
                //}
                else if (voucherDto.JournalVoucherType == TransactionNature.Payment)
                {
                    AccountHeadFromId = PortfolioAccountHead.Id;
                    AccountHeadToId = voucherTransactionDto.BrokerDto.AccountHeadId;
                    narration = $"Payment of amount { voucherDto.Amount} to { voucherTransactionDto.BrokerDto.BrokerName} ({ voucherTransactionDto.BrokerDto.BrokerNo}) from {customerName} ({voucherTransactionDto.PortfolioAccountDTO.PortfolioAccountNumber})";
                }
                else if (voucherDto.JournalVoucherType == TransactionNature.Receipt)
                {
                    AccountHeadFromId = voucherTransactionDto.BrokerDto.AccountHeadId;
                    AccountHeadToId = PortfolioAccountHead.Id;
                    narration = $"Receipt of amount {voucherDto.Amount} from {voucherTransactionDto.BrokerDto.BrokerName} ({voucherTransactionDto.BrokerDto.BrokerNo})";
                }

            }

            if (AccountHeadFromId is null || AccountHeadFromId == 0)
            {
                AccountHeadFromId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
            }
            if (AccountHeadToId is null || AccountHeadToId == 0)
            {
                AccountHeadToId = int.Parse(_configuration["AccountHead:NabilInvestment"]);
            }

            if (!string.IsNullOrEmpty(voucherTransactionDto.ChequeNo))
            {

                narration += $" from Bank {voucherTransactionDto.BankName} through cheque {voucherTransactionDto.ChequeNo}";
            }
            else if (!string.IsNullOrEmpty(voucherTransactionDto.ReceiptNo))
                narration += $" through Receipt No {voucherTransactionDto.ReceiptNo}";
            else if (!string.IsNullOrEmpty(voucherTransactionDto.PaidBy))
            {
                narration += $" by {voucherTransactionDto.PaidBy}";
            }


            var accountHeadFromInfo = await _accountHeadService.GetAccountHeadById(AccountHeadFromId ?? 0);
            var accountHeadToInfo = await _accountHeadService.GetAccountHeadById(AccountHeadToId ?? 0);

            var voucherDetailDto = new VoucherDetailsDto();
            voucherDetailDto.Narration = narration;
            voucherDetailDto.FloorSheetImportId = null;
            voucherDetailDto.BillNo = "";
            voucherDetailDto.IsActive = true;

            // For Dr
            voucherDetailDto.AccountHeadId = AccountHeadFromId ?? 0;
            voucherDetailDto.DrAmount = voucherDto.Amount;
            voucherDetailDto.CrAmount = 0;
            voucherDetailDto.AccountCode = accountHeadFromInfo.AccountCode;
            voucherDetailDto.AccountName = accountHeadFromInfo.Name;
            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());


            // For Cr
            voucherDetailDto.AccountHeadId = AccountHeadToId ?? 0;
            voucherDetailDto.DrAmount = 0;
            voucherDetailDto.CrAmount = voucherDto.Amount;
            voucherDetailDto.AccountCode = accountHeadToInfo.AccountCode;
            voucherDetailDto.AccountName = accountHeadToInfo.Name;
            voucherDetailDto.ClientId = accountHeadToInfo.ClientId;
            voucherDto.VoucherDetails.Add(voucherDetailDto.ToNewObject());
            //await _voucherDetailService.CreateVoucher(voucherDto);

            return voucherDto;
        }
    }
}
