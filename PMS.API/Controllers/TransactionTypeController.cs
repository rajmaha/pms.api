using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]
    public class TransactionTypeController : Controller
    {
        private ITransactionTypeService _transactionTypeService;
        public TransactionTypeController(ITransactionTypeService transactionTypeService)
        {
            _transactionTypeService = transactionTypeService;
        }

        [HttpGet]
        [Route("{id?}")]
        public async Task<IActionResult> GetTransactionType(int? id)
        {
            if (id == null)
                return Ok(await _transactionTypeService.GetTransationTypes());

            var transactionType = await _transactionTypeService.GetTransationType(id ?? 0);

            if (transactionType == null)
                return NotFound();

            return Ok(transactionType);
        }


        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostTransactionType([FromBody] TransactionTypeDto transactionTypeDto)
        {
            if (transactionTypeDto.Id > 0)
                return BadRequest("Invalid Request");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var modelState = await _transactionTypeService.ValidateTransaction(transactionTypeDto);
            ModelState.Merge(modelState);

            if (modelState.IsValid)
            {

                var transactionType = await _transactionTypeService.SaveTransationType(transactionTypeDto);
                if (transactionType == null)
                    return BadRequest();
                else return Ok(transactionType);
            }

            else
            {
                return BadRequest(ModelState);

            }


        }


        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> PutTransactionType(int id, [FromBody] TransactionTypeDto transactionTypeDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var modelState = await _transactionTypeService.ValidateTransaction(transactionTypeDto);
            ModelState.Merge(modelState);

            if (modelState.IsValid)
            {

                var transactionType = await _transactionTypeService.UpdateTransationType(id, transactionTypeDto);
                if (transactionType == null)
                    return BadRequest();
                else return Ok(transactionType);
            }

            else
            {
                return BadRequest(ModelState);

            }



        }
        [HttpGet]
        [Route("UnApprovedList")]
        public async Task<IActionResult> ListUnApprovedTransactionTpye()
        {
            var result = await _transactionTypeService.GetUnApprovedTransactionType();
            return Ok(result);
        }

        [HttpPatch]
        [Route("UpdateUnApproved")]
        public async Task<IActionResult> UnApprovedTransactionTpye([FromBody] List<TransactionTypeUpDto> id)
        {
            var result = await _transactionTypeService.UpdateUnApprovedTransactionType(id);
            return Ok(result);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteTransactionTpye(int id,string deleteRemarks)
        {
            var result = await _transactionTypeService.DeleteTransactionType(id,deleteRemarks);
            return Ok(result);
        }

    }
}
