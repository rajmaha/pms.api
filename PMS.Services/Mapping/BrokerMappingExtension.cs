using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public static class BrokerMappingExtension
    {
        public static BrokerDto ToDto(this Broker broker)
        {
            if (broker is null)
            {
                return null;
            }

            return new BrokerDto
            {
                BrokerId = broker.BrokerId,
                BrokerName = broker.BrokerName,
                BrokerNo = broker.BrokerNo,
                Address = broker.Address,
                PhoneNumber = broker.PhoneNumber,
                PanNumber = broker.PanNumber,
                Fax = broker.Fax,
                //Address = broker.Address.ToDto(),
                Contacts = broker.Contacts?.Select(c => c.ToDto())
            };
        }

        public static Broker ToEntity(this BrokerDto brokerDto)
        {
            if (brokerDto == null)
                return null;
            var broker = new Broker
            {
                BrokerId = brokerDto.BrokerId??0,
                BrokerName = brokerDto.BrokerName,
                BrokerNo = brokerDto.BrokerNo,
                Address = brokerDto.Address,
                PhoneNumber = brokerDto.PhoneNumber,
                PanNumber = brokerDto.PanNumber,
                Fax = brokerDto.Fax,
                //Address = brokerDto.Address.ToEntity(),
                Contacts = brokerDto.Contacts?.Select(c => c.ToEntity()).ToList()
            };
            return broker;
        }
    }
}
