using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public interface IContactMapping
    {
        ContactDto GetContactdto(Contact contact);
        Contact GetContactModel(ContactDto contactDto);
    }

    public class ContactMapping : IContactMapping
    {
        public ContactDto GetContactdto(Contact contact)
        {
            if (contact is null)
                return null;

            var contactInfo = new ContactDto
            {
                PersonName = contact.PersonName,
                MobileNo = contact.MobileNo,
                EmailId = contact.EmailId,
                IsActive = contact.IsActive,
                CreatedDate = contact.CreatedDate,
                CreatedBy = contact.CreatedBy,
                BrokerId = contact.BrokerId,
            };
            return contactInfo;
        }

        public Contact GetContactModel(ContactDto contactDto)
        {
            if (contactDto is null)
                return null;

            var contact = new Contact
            {
                PersonName = contactDto.PersonName,
                MobileNo = contactDto.MobileNo,
                EmailId = contactDto.EmailId,
                IsActive = contactDto.IsActive,
                CreatedDate = contactDto.CreatedDate,
                CreatedBy = contactDto.CreatedBy,
                BrokerId = contactDto.BrokerId,
            };
            return contact;
        }

    }
}
