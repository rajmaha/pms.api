using Microsoft.AspNetCore.Mvc;
using PMS.API.PermissionBasedAuthorization;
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
    [ApiController]
    public class IpoController : ControllerBase
    {
        private readonly IAnnouncementService _announcementService;
        private readonly IIpoRightShareService _ipoService;

        public IpoController(IAnnouncementService announcementService, IIpoRightShareService ipoService)
        {
            _announcementService = announcementService;
            _ipoService = ipoService;
        }

        [HttpGet("[action]/{announcementId:int?}")]
        [AuthorizeAction(MenuName.MEROSHARE_APPLICATION_LIST, TaskName.READ)]
        public async Task<ActionResult<PagedObject<IpoRightShareDto>>> ApplicationList([FromQuery] IpoRightShareFilterModelWithApplicationListAndApproval model, int? announcementId) 
            => await _ipoService.GetApplicationList(model, announcementId);

        [HttpGet("[action]/{announcementId:int?}")]
        [AuthorizeAction(MenuName.MEROSHARE_APPLICATION_LIST, TaskName.READ)]
        public async Task<ActionResult<PagedObject<IpoRightShareDto>>> ApprovedApplicationList([FromQuery] IpoRightShareFilterModel model, int? announcementId)
            => await _ipoService.GetApprovedApplicationList(model, announcementId);


        [HttpGet("[action]/{stockSymbol?}")]
        [AuthorizeAction(MenuName.MEROSHARE_APPLICATION_LIST, TaskName.READ)]
        public async Task<IEnumerable<MeroShareApplicationModel>> MeroshareApplicationList(string stockSymbol)
            => await _ipoService.MeroshareApplicationList(stockSymbol);

        [HttpGet("[action]")]
        public async Task<IEnumerable<DepositoryParticipantDto>> GetDepositoryParticipants()
            => await _ipoService.GetDpList();


        [HttpPost("[action]/{announcementId:int}")]
        public async Task<ActionResult<List<IpoRightShareDto>>> Save(int announcementId,
                                                    [FromBody] List<IpoRightShareDto> dtos)
        {
            var announcementDto = await _announcementService.GetAnnouncementById(announcementId);
            if (announcementDto is null || announcementDto.AnnouncementType != AnnouncementType.IPO)
                return NotFound();
            return await _ipoService.Save(announcementDto, dtos);
        }


        [HttpPost("[action]")]
        [AuthorizeAction(MenuName.MEROSHARE_APPLICATION_LIST, TaskName.CREATE)]
        public async Task<ActionResult<int>> Apply(List<int> ipoRightShareIds)
            => ModelState.IsValid
                ? await _ipoService.Apply(ipoRightShareIds)
                : BadRequest();


        [HttpPut("{Id:int}")]
        public async Task<ActionResult> Put(int Id, [FromBody] IpoRightShareDto dto)
            => ModelState.IsValid
                ? Id != dto.Id
                    ? BadRequest()
                    : await _ipoService.Update(dto)
                        ? NoContent()
                        : NotFound()
                : BadRequest(ModelState);


        [HttpDelete("{Id:int}")]
        public async Task<ActionResult> Delete(int Id)
            => await _ipoService.Delete(Id)
                ? Ok()
                : NotFound();
    }
}
