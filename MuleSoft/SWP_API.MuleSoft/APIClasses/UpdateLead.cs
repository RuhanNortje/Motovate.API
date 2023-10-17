using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.APIClasses
{
    public class UpdateLead
    {
        [DataMember]
        public string id { get; set; }
        [DataMember]
        [JsonProperty("order-id")]
        public string orderid { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public string dealer { get; set; }
        [DataMember]
        [JsonProperty("dealer-comment")]
        public string dealercomment { get; set; }
        [DataMember]
        [JsonProperty("status-reason")]
        public string statusreason { get; set; }
        [DataMember]
        [JsonProperty("contacted-datetime")]
        public DateTime? contacteddatetime { get; set; }
        [DataMember]
        [JsonProperty("allocated-datetime")]
        public DateTime? allocateddatetime { get; set; }
        [DataMember]
        [JsonProperty("lead-number")]
        public string leadnumber { get; set; }
    }
}
