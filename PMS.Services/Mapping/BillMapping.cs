using Microsoft.Extensions.Configuration;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Services.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public class BillMapping
    {
        private readonly IConfiguration Configuration;
        public BillMapping(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public LegacyBillDto BillDto(Bill entity, bool IncludeTransactionDtos = false)
        {
            var remainingAmount = entity.NetAmount - entity.BillPayments.Where(x => x.IsActive).Sum(x => x.Amount);
            return new LegacyBillDto
            {
                Id = entity.Id,
                AccountCode = entity.PortfolioAccount.PortfolioAccountNumber,
                BillDate = $"{entity.BillDate}",
                BillNumber = entity.BillNumber,
                BuySell = entity.StockDirection == StockDirection.Buy
                                           ? "Purchased"
                                           : "Sales",
                CGT = entity.CGTAmount,
                DpAmount = entity.DpAmount,
                CommissionAmount = entity.BrokerCommissionAmount,
                SeboCommission = entity.SeboCommissionAmount,
                ShareAmount = entity.TotalAmount,
                ShareQty = entity.TotalQuantity,
                NetPayableAmount = entity.StockDirection == StockDirection.Buy
                                                   ? entity.NetAmount
                                                   : 0M,
                NetReceivableAmount = entity.StockDirection == StockDirection.Sell
                                                       ? entity.NetAmount
                                                       : 0M,
                RemainingAmount = remainingAmount > 0 ? remainingAmount : 0,
                Name = entity.PortfolioAccount.Client?.FullName(),
                Phone = (entity.PortfolioAccount.Client?.ClientType == ClientType.Individual) ? entity.PortfolioAccount.Client?.Customer?.ContactNo : entity.PortfolioAccount.Client?.Institution?.ContactNo,
                BrokerId = entity.BrokerId ?? 0,
                BrokerDto = entity.Broker?.ToDto(),
                ClientCode = entity.Broker?.BrokerClientCodes.FirstOrDefault()?.ClientCode,
                ClearanceDate = entity.CreatedDate.HasValue
                                           ? $"{entity.CreatedDate.Value}"
                                           : "",
                AmountInWords = entity.NetAmount.GenerateAmountInWords(),
                BillTransactionDtos = IncludeTransactionDtos
                                                       ? entity.PortfolioTransactions.ToList()?.ConvertAll(x =>
                                                       {
                                                           var CommissionAmount = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:MinimumBrokerCommission"])
                                                                                                                         || x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:BrokerCommission"]))
                                                                                                               .Sum(x => x.ChargeAmount);
                                                           var SeboCommission = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:SeboCommission"]))
                                                                                                             .Sum(y => y.ChargeAmount);
                                                           var dpCommission = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:DpCommission"]))
                                                                                                             .Sum(y => y.ChargeAmount);
                                                           var CGT = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:CGT"])).Sum(y => y.ChargeAmount);
                                                           var effectiveAmount = (entity.StockDirection == StockDirection.Sell)
                                                                                   ? x.StockTransaction.Amount - CommissionAmount - SeboCommission - dpCommission - CGT
                                                                                   : x.StockTransaction.Amount + CommissionAmount + SeboCommission + dpCommission;

                                                           return new BillTransactionDto
                                                           {
                                                               TransactionNo = x.TransactionNumber,
                                                               CompanyName = x.StockTransaction.Company.Name,
                                                               Qty = (int)x.StockTransaction.Quantity,
                                                               Rate = x.StockTransaction.Rate,
                                                               Amount = x.StockTransaction.Amount,
                                                               CommissionRate = x.PortfolioTransactionCharges.Where(x => x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:MinimumBrokerCommission"])
                                                                                                                 || x.ChargeRate.ChargeId == int.Parse(Configuration["ChargeIds:BrokerCommission"]))
                                                                                                             .FirstOrDefault()?.ChargeRate?.Rate ?? 0M,
                                                               CommissionAmount = CommissionAmount,
                                                               DpAmount = dpCommission,
                                                               SeboCommission = SeboCommission,
                                                               CGT = CGT,
                                                               EffectiveRate = effectiveAmount / x.StockTransaction.Quantity,

                                                               Total = effectiveAmount
                                                           };
                                                       })
                                                       : null
            };

            
        }
    }
}
