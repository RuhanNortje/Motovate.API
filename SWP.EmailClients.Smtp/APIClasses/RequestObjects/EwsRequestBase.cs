using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.EmailClients.Smtp.APIClasses.RequestObjects
{
    [DataContract]
    public class EwsRequestBase : RequestBase
    {
        [DataMember]
        public string LoginName { get; set; }

        [DataMember]
        public string Domain { get; set; }
        [DataMember]
        public string ExchangeServiceUrl { get; set; }
        [DataMember]
        public string DealerName { get; set; }

        public EwsRequestBase()
        {
            RequestBase = this.GetBase();
        }

        [DataMember]
        public RequestBase RequestBase { get; set; }
    }
}
