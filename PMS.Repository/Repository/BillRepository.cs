using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
    public class BillRepository : Repository<Bill>, IBillRepository
    {
        private readonly PMSContext _context;

        public BillRepository(PMSContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<BillingModel> GetBillingListQuery(BillingListFilterModel model)
        {
                var queryLHS = from stockTransaction in _context.StockTransactions
                        join transaction in _context.PortfolioTransactions
                        on stockTransaction.PortfolioTransactionId equals transaction.Id
                        where (!model.IsBillGenerated.HasValue
                                  || (!model.IsBillGenerated.Value && !transaction.BillId.HasValue)
                                  || (model.IsBillGenerated.Value && transaction.BillId.HasValue))
                              && stockTransaction.Broker.BrokerClientCodes.Any(x => x.ClientId == transaction.PortfolioAccount.ClientId)
                              && (!model.From.HasValue || transaction.TransactionDate.Date >= model.From.Value.Date)
                              && (!model.To.HasValue || transaction.TransactionDate.Date <= model.To.Value.Date)
                              && (transaction.TransactionType.TransactionNature == (TransactionNature)StockDirection.Buy
                                  || transaction.TransactionType.TransactionNature == (TransactionNature)StockDirection.Sell)
                              && transaction.StockTransaction.BrokerId.HasValue
                              && (!model.BrokerId.HasValue || transaction.StockTransaction.Broker.BrokerId == model.BrokerId)
                              && (!model.PortfolioAccountId.HasValue || transaction.PortfolioAccount.Id == model.PortfolioAccountId)
                              && (!model.StockDirection.HasValue || transaction.TransactionType.TransactionNature == (TransactionNature)model.StockDirection)

                              && transaction.IsActive
                        group transaction by new
                        {
                            transaction.TransactionDate,
                            BrokerId = transaction.StockTransaction.BrokerId.Value,
                            transaction.PortfolioAccountId,
                            transaction.TransactionType.TransactionNature,
                        } into grp
                        select new BillingModel
                        {
                            TransactionDate = grp.Key.TransactionDate,
                            BrokerId = grp.Key.BrokerId,
                            StockDirection = (StockDirection)grp.Key.TransactionNature,
                            PortfolioAccountId = grp.Key.PortfolioAccountId
                        };

            var query = from entity in queryLHS
                        join broker in _context.Broker
                        on entity.BrokerId equals broker.BrokerId
                        join portfolioAccount in _context.PortfolioAccounts.Include(x => x.Client).ThenInclude(c => c.Customer).Include(x => x.Client).ThenInclude(x => x.Institution)
                        on entity.PortfolioAccountId equals portfolioAccount.Id
                        select new BillingModel
                        {
                            TransactionDate = entity.TransactionDate,
                            BrokerId = entity.BrokerId,
                            Broker = broker,
                            PortfolioAccountId = entity.PortfolioAccountId,
                            PortfolioAccount = portfolioAccount,
                            StockDirection = entity.StockDirection
                        };
            return query;
            
        }
    }
}
