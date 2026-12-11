using PMS.Data;
using PMS.Entity.Entity;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
    public class DealerOrderRepository : Repository<DealerOrder>, IDealerOrderRepository
    {
        private readonly PMSContext _context;

        public DealerOrderRepository(PMSContext context) : base(context)
        {
            _context = context;
        }

        public List<object> GetBuyCheckList()
        {
            var result = _context.PortfolioAccountCompanies.Select(x => new
            {
                x.PortfolioAccount.PortfolioAccountNumber,
                //ClientCode = x.PortfolioAccount.PortfolioAccountNumber.Substring(0, 3) == "IND"
                                //? x.PortfolioAccount.Customer.BrokerClientCodes.
            });
            return new List<object>();
        }

        public List<object> GetSellCheckList()
        {
            return new List<object>();
        }
    }
}
