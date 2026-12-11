using Microsoft.AspNetCore.Mvc;
using PMS.Repository.Interfaces;
using PMS.Repository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class LedgerDetailsController : Controller
    {
        
        private ILedgerDetailsRepository _ledgerDetailsRepository;
        public LedgerDetailsController(ILedgerDetailsRepository ledgerDetailsRepository)
        {
            _ledgerDetailsRepository = ledgerDetailsRepository;
        }
       
        /*
        //get by id
        [HttpGet]
        [Route("GetByPortfolioId/{id}")]
        public IActionResult GetJournalDetailsByPortfolioId(int id)
        {
            var result = _ledgerDetailsRepository.GetLedgerDetailsByPortFolioId(id);
            if (result.Count>0)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }

        }

        //get by daterange
        [HttpGet]
        [Route("GetByDateRange")]
        public IActionResult GetLedgerDetailsByDateRange(DateTime startDate,DateTime endDate)
        {
            var result = _ledgerDetailsRepository.GetLedgerDetailsByDateRange(startDate,endDate);
            if (result.Count>0)
            {
                return Ok(result);
            }
            else 
            {
                return NotFound();
            }

        }
        */

        //get by daterange
        [HttpGet]
        [Route("{portfolioId}")]
        public IActionResult GetLedgerDetails(int portfolioId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate.ToString()=="1/1/0001 12:00:00 AM" || endDate.ToString() == "1/1/0001 12:00:00 AM")
            {
                return BadRequest();
            }
            var result = _ledgerDetailsRepository.GetLedgerDetails(portfolioId, startDate, endDate);
            if (result.Count > 0)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }

        }
    }
}
