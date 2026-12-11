using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Services.Common;
using PMS.Services.Services;
using System.Net;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]  
    public class SectorController : Controller
    {
        private ISectorService _SectorService;

        public SectorController(ISectorService sectorService)
        {
            _SectorService = sectorService;
        }

        //get by id....
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetSectorById (int id)
        {
            var sector = await _SectorService.GetSector(id);
            if(sector == null)
            {
                return NotFound();
            }
            return Ok(sector);
        }

        //get all
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetSectorAll()
        {
            var sector = await  _SectorService.GetSectorAll();
            return Ok(sector);
        }

        //get all
        [HttpGet]
        [Route("Company/{id}")]
        public async Task<IActionResult> GetSectorCompany(int id)
        {
            var sector = await _SectorService.GetSectorCompanyList(id);
            return Ok(sector);
        }

        //post
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostSector([FromBody] SectorDto sectorDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sector = await _SectorService.PostSector(sectorDto);
            return Ok(sector);
        }

        //update
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateSector(int id, [FromBody] SectorDto sectorDto)
        {
            if (id != sectorDto.SectorId)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sector = await _SectorService.UpdateSector(id, sectorDto);

            return  Ok(sector);
        }
    }
}
