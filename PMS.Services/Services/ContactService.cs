using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Repository;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IContactService
    {
        //Task<bool> DeleteContact(int? id);
        Task<IEnumerable<ContactDto>> GetContactAll();
        Task<ContactDto> GetContactById(int id);
        Task<Contact> PostContact(ContactDto contactDto);
        Task<Contact> UpdateContact(int id, ContactDto contactDto);
    }

    public class ContactService : IContactService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ContactService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //Get by id
        public async Task<ContactDto> GetContactById(int id)
        {
            var contact = await _unitOfWork.ContactRepository.GetById(id);
            if (contact == null)
            {
                return null;
            }
            return contact.ToDto();
        }

        //Get contact all
        //TODO: Fix issue of object cycle
        public async Task<IEnumerable<ContactDto>> GetContactAll()
        {
            var contactList = await _unitOfWork.ContactRepository.GetAll();
            return contactList.Select(c => c.ToDto());
        }

        //Post
        public async Task<Contact> PostContact(ContactDto contactDto)
        {
            var contact = contactDto.ToEntity();
            await _unitOfWork.ContactRepository.Insert(contact);
            await _unitOfWork.SaveAsync();
            return contact;
        }

        //Update
        public async Task<Contact> UpdateContact(int id, ContactDto contactDto)
        {
            var contact = await _unitOfWork.ContactRepository.GetById(id);
            if (contact == null)
                return null;

            contact.ContactPerson = contactDto.ContactPerson;
            contact.Email = contactDto.Email;
            contact.MobileNo = contactDto.MobileNo;

            _unitOfWork.ContactRepository.Update(contact);
            await _unitOfWork.SaveAsync();
            return contact;
        }

        //Delete
        //public async Task<bool> DeleteContact(int? id)
        //{
        //    var contact = await _unitOfWork.ContactRepository.GetById(id);
        //    if (contact is null)
        //        return false;
        //    contact.IsActive = false;
        //    _unitOfWork.ContactRepository.Update(contact);
        //    await _unitOfWork.SaveAsync();
        //    return true;

        //}
    }
}
