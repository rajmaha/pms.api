using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entity.DTO
{
    //public class BrokerClientCodeDto
    //{
    //    public int Id { get; set; }
    //    public int? CustomerId { get; set; }
    //    public string CustomerName { get; set; }
    //    public int? InstitutionId { get; set; }
    //    public string InstitutionName { get; set; }
    //    public string ClientCode { get; set; }
    //    public int BrokerId { get; set; }
    //    public string BrokerName { get; set; }
    //    public bool IsActive { get; set; }
    //}

    public class BrokerClientCodeDto
    {
        public int Id { get; set; }
        public int BrokerId { get; set; }
        public string ClientCode { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string BrokerName { get; set; }
    }

    /// <summary>
    /// Object containing client id and broker client code list used in BrokerClientCode api
    /// </summary>
    public class UserClientCodeDto
    {
        public int ClientId { get; set; }
        public ICollection<BrokerClientCodeDto> BrokerClientCodes { get; set; }
    }

    public class BrokerClientCodeDetailhDto
    {
        public int Id { get; set; }
        public ClientSearchDto Client { get; set; }
        public BrokerDto Broker { get; set; }
        public string ClientCode { get; set; }
    }
}
