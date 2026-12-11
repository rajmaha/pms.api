
using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class ContactMappingExtension
    {
        public static ContactDto ToDto(this Contact contact)
        {
            if (contact is null)
                return null;

            var contactInfo = new ContactDto
            {
                ContactId = contact.ContactId,
                ContactPerson = contact.ContactPerson,
                MobileNo = contact.MobileNo,
                Email = contact.Email,
                BrokerId = contact.BrokerId
            };
            return contactInfo;
        }

        public static Contact ToEntity(this ContactDto contactDto)
        {
            if (contactDto is null)
                return null;

            var contact = new Contact
            {
                ContactId = contactDto.ContactId,
                ContactPerson = contactDto.ContactPerson,
                MobileNo = contactDto.MobileNo,
                Email = contactDto.Email,
                BrokerId = contactDto.BrokerId,
            };
            return contact;
        }
    }
}
