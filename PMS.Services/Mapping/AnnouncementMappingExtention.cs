using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class AnnouncementMappingExtention
    {

        public static AnnouncementDto ToDto (this Announcement announcement)
        {
            if(announcement is null)
            {
                return null;
            }

            return new AnnouncementDto
            {
                Id = announcement.Id,
                BonusPercent = announcement.BonusPercent,
                CashDividendPercent = announcement.CashDividentPercent,
                RightSharePercent = announcement.RightSharePercet,
                AnnouncedDate = announcement.AnnouncedDate,
                AnnouncementType = announcement.AnnouncementType,
                CompanyId = announcement.CompanyId,
                CompanyDto = announcement.Company.ToDto(),
                StartDate = announcement.StartDate,
                EndDate = announcement.EndDate
                
            };
        }


        public static Announcement ToEntity(this AnnouncementDto announcementDto)
        {
            if(announcementDto is null)
            {
                return null;
            }

            return new Announcement
            {
                Id = announcementDto.Id,
                BonusPercent = announcementDto.BonusPercent,
                CashDividentPercent = announcementDto.CashDividendPercent,
                RightSharePercet = announcementDto.RightSharePercent,
                AnnouncedDate = announcementDto.AnnouncedDate,
                AnnouncementType = announcementDto.AnnouncementType,
                CompanyId = announcementDto.CompanyId,
                StartDate = announcementDto.StartDate,
                EndDate = announcementDto.EndDate
            };
        }
    }
}
