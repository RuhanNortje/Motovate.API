using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft;
using Newtonsoft.Json;

namespace SWP_API.NMIApi.ApiClasses
{
    public class NMILead
    {
        public enum LeadTypeEnum
        {
            NEW = 0,
            USED = 1
        }

        [DataMember]
        [JsonProperty("leadType")]
        public int leadTypeEnum { get; set; }
        [DataMember]
        public int dealershipID { get; set; }
        [DataMember]
        public string source { get; set; }
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public NMICustomer customer {  get; set; }
        [DataMember]
        public NMIVehicle vehicle { get; set; }

    }
}
