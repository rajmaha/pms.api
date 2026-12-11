using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
    public class PortfolioTransactionRepository : Repository<PortfolioTransaction>, IPortfolioTransactionRepository
    {
        private readonly PMSContext _context;

        public PortfolioTransactionRepository(PMSContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<PortfolioTransaction> TotalReceipt(int portfolioAccountId)
        {
            var query = _context.PortfolioTransactions.Include(p => p.TransactionType).Where(x => x.TransactionType.TransactionNature == TransactionNature.Receipt)
                .Include(p => p.TransactionType)
                .Include(p => p.StockTransaction)
                .Include(p => p.CashTransaction).Where(x => x.IsActive && x.PortfolioAccountId == portfolioAccountId)
                 .Select(pt => pt);
            return query;
        }

        public IQueryable<PortfolioTransaction> TotalPayment(int portfolioAccountId)
        {
            var query = _context.PortfolioTransactions.Include(p => p.TransactionType).Where(x => x.TransactionType.TransactionNature == TransactionNature.Payment)
                .Include(p => p.StockTransaction)
                .Include(p => p.CashTransaction).Where(x => x.IsActive && x.PortfolioAccountId == portfolioAccountId)
                 .Select(pt => pt);
            return query;
        }

        public IQueryable<PortfolioAccount> GetInitialData(int Id, int[] initailTransactionType)
        {
            var portfolioAccount = _context.PortfolioAccounts
                  .Include(p => p.PortfolioTransactions.Where(pt => initailTransactionType.Contains(pt.TransactionTypeId) && pt.IsActive && pt.TransactionDate==pt.PortfolioAccount.CommencementDate)).ThenInclude(x => x.CashTransaction)
                  .Include(p => p.PortfolioTransactions.Where(pt => initailTransactionType.Contains(pt.TransactionTypeId) && pt.IsActive && pt.TransactionDate == pt.PortfolioAccount.CommencementDate)).ThenInclude(x => x.StockTransaction).ThenInclude(x => x.Company)
                  .Include(p => p.PortfolioTransactions.Where(pt => initailTransactionType.Contains(pt.TransactionTypeId) && pt.IsActive && pt.TransactionDate == pt.PortfolioAccount.CommencementDate)).ThenInclude(x => x.PortfolioTransactionCharges).ThenInclude(pc => pc.ChargeRate).ThenInclude(cr => cr.Charge)
                  .Include(p => p.Client).ThenInclude(c => c.Customer)
                  .Include(p => p.Client).ThenInclude(c => c.Institution).Where(p => p.IsActive && p.Id == Id).Select(pa => pa);
            return portfolioAccount;
        }
    }
}
