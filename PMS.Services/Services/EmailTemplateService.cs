using PMS.Entity.Entity;
using PMS.Entity.Model;
using PMS.Repository;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public class EmailTemplateService : IEmailTemplateService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmailTemplateService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EmailTemplate> GetEmailTemplate(int id)
        {
            return await _unitOfWork.EmailTemplateRepository.GetById(id);
        }

        public async Task<string> GetEmailTemplate(string templateName)
        {
            var emailTemplate = (await _unitOfWork.EmailTemplateRepository.SelectWhere(e => e.EmailTemplateName == templateName)).FirstOrDefault();
            var generalEmailTemplate = (await _unitOfWork.EmailTemplateRepository.SelectWhere(e => e.EmailTemplateName == "GeneralTemplate")).FirstOrDefault();

            return generalEmailTemplate.EmailTemplateContent.Replace("[[message]]", emailTemplate.EmailTemplateContent);
        }

        public async Task<EmailModel> GetEmailTemplateWithSubject(string templateName)
        {
            var emailTemplate = (await _unitOfWork.EmailTemplateRepository.SelectWhere(e => e.EmailTemplateName == templateName)).FirstOrDefault();
            var generalEmailTemplate = (await _unitOfWork.EmailTemplateRepository.SelectWhere(e => e.EmailTemplateName == "GeneralTemplate")).FirstOrDefault();

            return new EmailModel
            {
                Body = generalEmailTemplate.EmailTemplateContent.Replace("[[message]]", emailTemplate.EmailTemplateContent),
                Subject = emailTemplate.Subject
            };
        }
    }
}
