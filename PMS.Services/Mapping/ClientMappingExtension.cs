using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Services.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class ClientMappingExtension
    {
        public static ClientSearchDto ToSearchDto(this Client client)
        {
            if (client == null)
                return null;

            return new ClientSearchDto
            {
                ClientId = client.Id,
                ClientAccountNo = client.ClientAccountNo,
                ClientName = (client.Customer == null) ? client.Institution.Name : client.Customer.FullName(),
                ClientType = Enum.GetName(client.ClientType),
                ContactNumber = (client.Customer == null) ? client.Institution.ContactNo : client.Customer.ContactNo,
                DematNumber = (client.Customer == null) ? client.Institution.DematNumber : client.Customer.DematNumber
            };
        }

        public static ClientDto ToDto(this Client client)
        {
            if (client == null)
                return null;

            return new ClientDto
            {
                AccountNo = client.ClientAccountNo,
                ClientType = Enum.GetName(client.ClientType),
                ClientId = client.Id,
                Customer = client.Customer?.ToDto(),
                Institution = client.Institution?.ToDto(),
                FormStatusDto = client.FormStatus?.ToFormStatusDto(),
                CreatedDate = client.CreatedDate,
                Username = client.ApplicationUser?.LoginName,
                IsApproved = client.IsApproved
            };
        }
    }
}
