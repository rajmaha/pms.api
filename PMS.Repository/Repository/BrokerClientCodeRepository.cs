using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PMS.Repository.Repository
{
    public class BrokerClientCodeRepository : Repository<BrokerClientCode>, IBrokerClientCodeRepository
    {
        public BrokerClientCodeRepository(PMSContext context)
            : base(context)
        {

        }





        //public void GetClientCodePortfolioAccounts(IEnumerable<string> clientCodes)
        //{
        //    //var clientCodeList = clientCodes.Select(c => context.BrokerClientCode.Include(bc => bc.Customer).Where(bc => bc.ClientCode == c).Select())

        //    var clientCodeList = context.BrokerClientCode.Where(bc => clientCodes.Contains(bc.ClientCode)).Select(bc => new { ClientCode = bc.ClientCode, CustomerId = bc.CustomerId, InstitutionId = bc.InstitutionId }).Distinct();

        //    var clientCodeList = context.BrokerClientCode
        //        .Include(bc => bc.Customer).ThenInclude(c => c.PortfolioAccounts)
        //        .Include(bc => bc.Institution).ThenInclude(i => i.PortfolioAccounts)
        //        .Where(bc => clientCodes.Contains(bc.ClientCode))


        //}


        public async Task<IEnumerable<BrokerClientCode>> GetClientCodePortfolioAccounts(IEnumerable<string> clientCodes)
        {
            var clientCode = await context.BrokerClientCode.Where(b => clientCodes.Contains(b.ClientCode)).Include(b => b.Client).ThenInclude(c => c.Customer)
                .Include(b => b.Client).ThenInclude(c => c.Institution)
                .Include(b => b.Client).ThenInclude(c => c.PortfolioAccounts.Where(c=>c.IsApproved && c.IsActive))
                .Where(b => b.Client.IsActive)
                .ToListAsync();
            
            return clientCode;


        }


    }
}
