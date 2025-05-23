using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using Newtonsoft;
using Newtonsoft.Json;

namespace SWP_API.NMIApi.ApiClasses
{
    [JsonObject("customer")]
    public class NMICustomer
    {
        [DataMember]
        public string firstName { get; set; }
        [DataMember]
        public string lastName { get; set; }
        [DataMember]
        public string email { get; set; }
        [DataMember]
        public string contactNumber { get; set; }
      

    }
}
