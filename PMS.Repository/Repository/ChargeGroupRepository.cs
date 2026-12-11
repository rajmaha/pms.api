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
    public class ChargeGroupRepository : Repository<ChargeGroup>, IChargeGroupRepository
    {
        private readonly PMSContext _context;
        public ChargeGroupRepository(PMSContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<ChargeGroup> ChargeDetails(int groupId)
        {
            var query = _context.ChargeGroup.Include(cg => cg.ChargeRates.Where(cr => cr.IsActive))
                        .Include(cg => cg.ChargeTransactionTypes.Where(ct => ct.IsActive))
                        .Include(cg => cg.ChargeClientTypes.Where(cc => cc.IsActive))
                        .Include(cg => cg.ChargePortfolioProducts.Where(cp => cp.IsActive))
                        .Where(cg=>cg.Id==groupId)
                        .Select(cg => cg);
            return query;
        }
    }
}
