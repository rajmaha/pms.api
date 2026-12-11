using PMS.Entity.DTO;
using PMS.Entity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Mapping
{
    public class BrokerMapping : IBrokerMapping
    {
        public BrokerDto GetBrokerInfoToDTO(Broker broker)
        {
            if (broker is null)
            {
                return null;
            }
            var BrokerInfo = new BrokerDto
            {
                BrokerId = broker.BrokerId,
                BrokerName = broker.BrokerName,
                BrokerNo = broker.BrokerNo,
                AddressId = broker.AddressId??0,

            };
            return BrokerInfo;
        }

        public Broker GetBrokerToModel(BrokerDto brokerDTO)
        {
            if (brokerDTO == null)
                return null;
            var broker = new Broker
            {
                BrokerId = brokerDTO.BrokerId,
                BrokerName = brokerDTO.BrokerName,
                BrokerNo = brokerDTO.BrokerNo,
                AddressId = brokerDTO.AddressId,
            };
            return broker;
        }
    }

    public interface IBrokerMapping
    {
        BrokerDto GetBrokerInfoToDTO(Broker broker);
        Broker GetBrokerToModel(BrokerDto brokerDTO);
    }
}
