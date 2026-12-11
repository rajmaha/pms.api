using PMS.Entity.DTO;
using PMS.Entity.Entity;
using PMS.Entity.Infrastructure;
using PMS.Services.Infrastructure;
using PMS.Services.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class BrokerClientCodeMappingExtension
    {
        public static BrokerClientCode ToEntity(this BrokerClientCodeDto dto)
        {
            if (dto == null)
                return null;

            return new BrokerClientCode
            {
                BrokerId = dto.BrokerId,
                ClientCode = dto.ClientCode,
                Id = dto.Id,
                ClientId = dto.ClientId,
            };
        }

        public static BrokerClientCodeDto ToDto(this BrokerClientCode entity)
        {
            if (entity == null)
                return null;

            return new BrokerClientCodeDto
            {
                BrokerId = entity.BrokerId,
                ClientCode = entity.ClientCode,
                Id = entity.Id,
                ClientId = entity.ClientId,
                ClientName = (entity.Client?.ClientType == ClientType.Individual) ? entity.Client?.Customer.FullName() : entity.Client?.Institution.Name,
                BrokerName = entity.Broker?.BrokerName 
            };
        }

        public static UserClientCodeDto ToDto(this IEnumerable<BrokerClientCode> entity, int clientId)
        {
            if (entity == null)
                return null;

            return new UserClientCodeDto
            {
                ClientId = clientId,
                BrokerClientCodes = entity.Select(e => e.ToDto()).ToList()
            };
        }

        public static PortfolioMappingDto ToPortfolioMappingDto(this BrokerClientCode brokerClientCode)
        {
            return new PortfolioMappingDto
            {
                ClientCode = brokerClientCode.ClientCode,
                PortfolioAccounts = brokerClientCode.Client.PortfolioAccounts.Select(p => p.ToDTO())
            };
        }
    }
}
