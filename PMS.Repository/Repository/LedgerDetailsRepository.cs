using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
    public class LedgerDetailsRepository : ILedgerDetailsRepository
    {
        public LedgerDetailsRepository(PMSContext context)
        {
            Context = context;
        }

        public PMSContext Context { get; }

        public List<LedgerDetailDto> GetLedgerDetails(int portfolioId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var result = (from a in Context.JournalEntry
                              join b in Context.PortfolioTransactions on
                               a.PortfolioTransactionId equals b.Id
                              join c in Context.PortfolioAccounts on b.PortfolioAccountId
                              equals c.Id
                              where c.Id==portfolioId && (b.TransactionDate.Date >= startDate.Date && b.TransactionDate.Date <= endDate.Date)
                             
                              select new
                              {
                                  DateAD = b.TransactionDate,
                                  TransNo = b.TransactionNumber,
                                  Particulars = a.Particulars,
                                  RefNo = b.ReferenceNumber,
                                  Dr = a.Debit,
                                  Cr = a.Credit,
                                  Balance = 0

                              }) ;

                return result.AsEnumerable().Select(((r, i) => new LedgerDetailDto
                {
                    SN = i + 1,
                    DateAD = r.DateAD.ToString("yyyy-MM-dd"),
                    TransNo = r.TransNo,
                    Particulars = r.Particulars,
                    RefNo = r.RefNo,
                    Dr = r.Dr,
                    Cr = r.Cr,
                    Balance = r.Balance
                })).ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public List<LedgerDetailDto> GetLedgerDetailsByDateRange(DateTime startDate, DateTime endDate)
        {
            try
            {
                var result = (from a in Context.JournalEntry
                              join b in Context.PortfolioTransactions on
                               a.PortfolioTransactionId equals b.Id
                              join c in Context.PortfolioAccounts on b.PortfolioAccountId
                              equals c.Id
                              where b.TransactionDate.Date>= startDate.Date && b.TransactionDate.Date <= endDate.Date
                              select new
                              {
                                  DateAD = b.TransactionDate,
                                  TransNo = b.TransactionNumber,
                                  Particulars = a.Particulars,
                                  RefNo = b.ReferenceNumber,
                                  Dr = a.Debit,
                                  Cr = a.Credit,
                                  Balance = 0

                              });

                return result.AsEnumerable().Select(((r, i) => new LedgerDetailDto
                {
                    SN = i + 1,
                    DateAD = r.DateAD.ToString("yyyy-MM-dd"),
                    TransNo = r.TransNo,
                    Particulars = r.Particulars,
                    RefNo = r.RefNo,
                    Dr = r.Dr,
                    Cr = r.Cr,
                    Balance = r.Balance
                })).ToList();
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }


        public List<LedgerDetailDto> GetLedgerDetailsByPortFolioId(int portfolioId)
        {
            try
            {
                
                    var result = (from a in Context.JournalEntry
                                  join b in Context.PortfolioTransactions on
                                   a.PortfolioTransactionId equals b.Id
                                  join c in Context.PortfolioAccounts on b.PortfolioAccountId
                                  equals c.Id
                                  where c.Id == portfolioId
                                  select new
                                  {

                                      DateAD = b.TransactionDate,
                                      TransNo = b.TransactionNumber,
                                      Particulars = a.Particulars,
                                      RefNo = b.ReferenceNumber,
                                      Dr = a.Debit,
                                      Cr = a.Credit,
                                      Balance = 0,
                                  });

                    return result.AsEnumerable().Select(((r, i) => new LedgerDetailDto
                    {
                        SN = i + 1,
                        DateAD = r.DateAD.ToString("yyyy-MM-dd"),
                        TransNo = r.TransNo,
                        Particulars = r.Particulars,
                        RefNo = r.RefNo,
                        Dr = r.Dr,
                        Cr = r.Cr,
                        Balance = r.Balance
                    })).ToList(); 

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
    }
}
