using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PMS.Entity.Model;
using PMS.Services.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmail(string to, string subject, string msg, Stream formFile=null, string fileName = null);
        Task<bool> SendLoginCredentialsEmail(string to, string username, string password);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IAppSettingsService _appSettingsService;

        public EmailService(IConfiguration configuration, IEmailTemplateService emailTemplateService, IAppSettingsService appSettingsService)
        {
            _configuration = configuration;
            _emailTemplateService = emailTemplateService;
            this._appSettingsService = appSettingsService;
        }

        public async Task<bool> SendEmail(string to, string subject, string msg, Stream attachment = null, string fileName=null)
        {
            try
            {
                var config = await GetSmtpConfiguration();

                using (SmtpClient smtpClient = new SmtpClient())
                {
                    smtpClient.Host = config.SmtpServer;
                    smtpClient.Port = config.Port;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpClient.Credentials = new NetworkCredential(config.UserName, config.Password);
                    smtpClient.EnableSsl = config.IsSsl;

                    MailMessage mailMessage = new MailMessage();
                    mailMessage.From = new MailAddress(config.From);
                    if (attachment != null)
                    {
                        mailMessage.Attachments.Add(new Attachment(attachment, fileName));
                    }
                    mailMessage.Subject = subject;
                    mailMessage.Body = msg;
                    mailMessage.IsBodyHtml = true;

                    if(config.IsTest)
                    {
                        foreach(var cc in config.TestEmailCc.Split(';'))
                        {
                            mailMessage.CC.Add(cc);
                        }
                        mailMessage.To.Add(config.TestEmailTo);
                    }
                    else
                    {
                        mailMessage.To.Add(to);
                    }

                    await smtpClient.SendMailAsync(mailMessage);

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> SendLoginCredentialsEmail(string to, string username, string password)
        {
            string emailTemplate = _configuration["PmsSettings:EmailTemplate.LoginCredentials"];
            var emailModel = await _emailTemplateService.GetEmailTemplateWithSubject(emailTemplate);

            emailModel.Body = emailModel.Body.Replace("[[Username]]", username).Replace("[[Password]]", password);

            return await SendEmail(to, emailModel.Subject, emailModel.Body);
        }

        public async Task<bool> SendKycEmail(string to, string username, string password, Stream attachment, string fileName)
        {
            string emailTemplate = _configuration["PmsSettings:EmailTemplate.KycApproved"];
            var emailModel = await _emailTemplateService.GetEmailTemplateWithSubject(emailTemplate);

            return await SendEmail(to, emailModel.Subject, emailModel.Body, attachment, fileName);
        }

        public async Task<EmailConfiguration> GetSmtpConfiguration()
        {
            var appSettings =await _appSettingsService.GetAppSetting(new Entity.DTO.AppSettingsDto { GroupName = "EMAIL" });
            var config = new EmailConfiguration
            {
                From = appSettings.Where(a => a.Name == "FROM").FirstOrDefault().Value,
                IsSsl = Convert.ToBoolean(appSettings.Where(a => a.Name == "IS_SSL").FirstOrDefault().Value),
                Password = appSettings.Where(a => a.Name == "PASSWORD").FirstOrDefault().Value,
                Port = int.Parse(appSettings.Where(a => a.Name == "PORT").FirstOrDefault().Value),
                SmtpServer = appSettings.Where(a => a.Name == "SMTP_SERVER").FirstOrDefault().Value,
                UserName = appSettings.Where(a => a.Name == "USERNAME").FirstOrDefault().Value,
                IsTest = Convert.ToBoolean(appSettings.Where(a => a.Name == "IS_TEST").FirstOrDefault().Value),
                TestEmailCc = appSettings.Where(a => a.Name == "TEST_EMAIL_CC").FirstOrDefault().Value,
                TestEmailTo = appSettings.Where(a => a.Name == "TEST_EMAIL_TO").FirstOrDefault().Value,
            };

            return config;
        }
    }
}