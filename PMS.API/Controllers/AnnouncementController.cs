using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Infrastructure;
using PMS.Entity.Model;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class AnnouncementController : Controller
    {
        private IAnnouncementService _announcementService;

        public AnnouncementController(IAnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }

        //get....
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetAnnouncement()
        {

            var annoucement = await _announcementService.GetAnnouncementAll();
            if (annoucement == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(annoucement);
            }


        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetAnnouncementById(int id)
        {
            var announcement = await _announcementService.GetAnnouncementById(id);
            if(announcement == null)
            {
                return NotFound();
            }
            return Ok(announcement);
        }

        //search....
        [HttpGet]
        [Route("Search")]
        public async Task<PagedObject<AnnouncementDto>> SearchAnnouncement(SearchAnnouncementModel model)
            => await _announcementService.SearchAnnouncement(model);


        //post....
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> SaveAnnouncement([FromBody] AnnouncementDto announcementDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var announcement = await _announcementService.SaveAnnouncement(announcementDto);
            return Ok(announcement);
        }

        //update....
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateAnnouncement(int id, [FromBody] AnnouncementDto announcementDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var announcement = await _announcementService.UpdateAnnouncement(id, announcementDto);
            return Ok(announcement);
        }

        //delete
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteAnnouncement(int id)
        {
            var announcement = await _announcementService.DeleteAnnouncement(id);
            return Ok(announcement);
        }
    }
}
