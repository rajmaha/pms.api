using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Infrastructure
{
    public class PortfolioTransactionDescriptionGenerator
    {
        private readonly IUnitOfWork _unitOfWork;

        public PortfolioTransactionDescriptionGenerator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<string> GenerateDescription(JournalEntry entity)
        {
            var transactionType = await _unitOfWork.TransactionTypeRepository.GetById(entity.PortfolioTransaction.TransactionTypeId);
            
            if (transactionType.TransactionMethod == TransactionMethod.Stock)
            {
                entity.PortfolioTransaction.StockTransaction.Company ??= await _unitOfWork.CompanyRepository
                                                                                .GetById(entity.PortfolioTransaction.StockTransaction.CompanyId);
                entity.PortfolioTransaction.StockTransaction.Broker ??= await _unitOfWork.BrokerRepository
                                                                                    .GetById(entity.PortfolioTransaction.StockTransaction.BrokerId);
            }
            
            var secondPerson = transactionType.TransactionMethod == TransactionMethod.Stock
                                ? $"Broker No. {entity.PortfolioTransaction.StockTransaction.Broker.BrokerNo}" : string.Empty;

            var firstPreposition = transactionType.TransactionMethod == TransactionMethod.Cash
                                    ? string.Empty
                                    : entity.JournalVoucherType == TransactionNature.Payable
                                        ? "to"
                                        : entity.JournalVoucherType == TransactionNature.Receivable
                                            ? "from"
                                            : string.Empty;
            var secondPreposition = entity.JournalVoucherType == TransactionNature.Payment || entity.JournalVoucherType == TransactionNature.Receipt
                                    ? "in reference to"
                                    : "for";
            var @object = entity.JournalVoucherType == TransactionNature.Payment || entity.JournalVoucherType == TransactionNature.Receipt
                            ? $"transaction no. {entity.PortfolioTransaction.ReferenceNumber}"
                            : transactionType.TransactionMethod == TransactionMethod.Stock
                                ? $"{entity.PortfolioTransaction.StockTransaction.Company.StockSymbol} " +
                                  $"{entity.PortfolioTransaction.StockTransaction.Quantity} kitta @ {entity.PortfolioTransaction.StockTransaction.Rate}"
                                : $"{transactionType.TransactionName}";
            var remarks = entity.PortfolioTransaction.Remarks;
            var description = $"{entity.JournalVoucherType} {firstPreposition} {secondPerson} {secondPreposition} {@object}.";
            description += string.IsNullOrWhiteSpace(remarks)
                            ? string.Empty
                            : $" [Remarks: {remarks}]";
            return description.Replace("  ", " ").Replace("  ", " ");
        }
    }
}
