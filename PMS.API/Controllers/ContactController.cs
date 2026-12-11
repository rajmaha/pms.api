using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.API.Controllers
{
    [Route("api/[controller]")]

    public class ContactController : Controller
    {
        private IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpGet]
        [Route("{id?}")]
        public async Task<IActionResult> GetContactAll(int? id)
        {
            if (id == null)
            {
                var contactList = _contactService.GetContactAll();
                
                return Ok(contactList);
            }
            else
            {
                var contact = await _contactService.GetContactById(id??0);

                return Ok(contact);
            }
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> PostContact([FromBody] ContactDto contactDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var contact = await _contactService.PostContact(contactDto);
            return Ok(contact);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateContacts(int id, [FromBody] ContactDto contactDto)
        {
            if (id != contactDto.ContactId)
                return BadRequest();

            var contact = await _contactService.UpdateContact(id, contactDto);

            return Ok(contact);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteContact(int? id)
        {
            return Ok();

            //var contact = await _contactService.DeleteContact(id);
            //if (id <= 0)
            //{
            //    return NotFound("Please Enter Id");
            //}
            //return Ok(contact);
        }
    }
}
