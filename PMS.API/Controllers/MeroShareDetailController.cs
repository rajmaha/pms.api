using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Model;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class MeroShareDetailController : ControllerBase
    {
        private readonly IMeroShareDetailService _meroShareDetailService;

        public MeroShareDetailController(IMeroShareDetailService meroShareDetailService)
        {
            _meroShareDetailService = meroShareDetailService;
        }

        [HttpGet]
        public async Task<PagedObject<MeroShareDetailDto>> Get([FromQuery] MeroShareDetailFilterModel model) 
            => await _meroShareDetailService.Filter(model);


        [HttpGet("{Id:int}")]
        public async Task<ActionResult<MeroShareDetailDto>> Get(int Id)
            => await _meroShareDetailService.GetById(Id)
               ?? (ActionResult<MeroShareDetailDto>)NotFound();


        [HttpPost]
        public async Task<ActionResult<MeroShareDetailDto>> Post([FromBody] MeroShareDetailDto dto)
            => ModelState.IsValid
                ? await _meroShareDetailService.Insert(dto)
                : BadRequest(ModelState);


        [HttpPut("{Id:int}")]
        public async Task<ActionResult> Put(int Id, [FromBody] MeroShareDetailDto dto)
        => ModelState.IsValid
            ? Id != dto.Id
                ? BadRequest()
                : await _meroShareDetailService.Update(dto)
                    ? NoContent()
                    : NotFound()
                : BadRequest(ModelState);


        [HttpDelete("{Id:int}")]
        public async Task<ActionResult> Delete(int Id)
            => await _meroShareDetailService.Delete(Id)
                ? Ok()
                : NotFound();
    }
}
