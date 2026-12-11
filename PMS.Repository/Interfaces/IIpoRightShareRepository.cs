using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Interfaces
{
    public interface IIpoRightShareRepository : IRepository<IpoRightShare>
    {
        IQueryable<IpoRightShare> GetApprovedListQuery(IpoRightShareFilterModel model, IEnumerable<int> approvalsdata, int? announcementId = null);

        /// <summary>
        /// Query to get IPO/Right Share list
        /// </summary>
        /// <param name="announcementId">Required to query right share list (to check if account has announcement company's stock).
        /// Not required to query IPO list</param>
        /// <returns></returns>

        IQueryable<IpoRightShare> GetWithApplicationListQuery(IpoRightShareFilterModelWithApplicationListAndApproval model,
                                                              (IEnumerable<int>, int roleLevel) approvalsdata,
                                                              int? announcementId = null);
        IQueryable<MeroShareApplicationModel> MeroshareApplicationList(string stockSymbol, IEnumerable<int> approvalsdata);
    }
}
