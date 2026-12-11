using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Entity.Entity;
using PMS.Entity.Model;
using PMS.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Repository.Repository
{
   public  class AnnouncementRepository : Repository<Announcement>, IAnnouncementRepository
    {
        private readonly PMSContext _context;

        public AnnouncementRepository (PMSContext context)
            :base(context)
        {
            _context = context;
        }

        public IQueryable<AnnouncementFiscalYearModel> SearchIncludeFiscalYearQuery(SearchAnnouncementModel model)
            => from announcementFiscalYearModel in GetAnnouncementsWithFiscalYearQuery()
               where announcementFiscalYearModel.Announcement.IsActive
                     && (!model.CompanyId.HasValue || announcementFiscalYearModel.Announcement.CompanyId == model.CompanyId)
                     && (!model.AnnouncementType.HasValue
                         || announcementFiscalYearModel.Announcement.AnnouncementType == model.AnnouncementType)
                     && (!model.AnnouncedDate.HasValue
                         || announcementFiscalYearModel.Announcement.AnnouncedDate.Date == model.AnnouncedDate.Value.Date)
               orderby announcementFiscalYearModel.Announcement.AnnouncedDate descending
               select new AnnouncementFiscalYearModel
               {
                   Announcement = announcementFiscalYearModel.Announcement,
                   FiscalYear = announcementFiscalYearModel.FiscalYear
               };

        public IQueryable<AnnouncementFiscalYearModel> GetAnnouncementsWithFiscalYearQuery()
            => from announcement in _context.Announcement.Include(x => x.Company)
               from fiscalYear in _context.FiscalYear
               where announcement.StartDate >= fiscalYear.StartDate
                     && announcement.StartDate <= fiscalYear.EndDate
               select new AnnouncementFiscalYearModel
               {
                   Announcement = announcement,
                   FiscalYear = fiscalYear
               };
    }
}
