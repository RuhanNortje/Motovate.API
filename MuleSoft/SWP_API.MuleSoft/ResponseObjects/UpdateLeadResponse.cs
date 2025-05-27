using Newtonsoft.Json;
using SWP_API.MuleSoft.APIClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.ResponseObjects
{
    public class UpdateLeadResponse
    {
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public string apiName { get; set; }
        [DataMember]
        public string version { get; set; }
        [DataMember]
        public string correlationId { get; set; }
        [DataMember]
        public DateTime timestamp { get; set; }
        [DataMember]
        public errorDetails[] errorDetails { get; set; }
        [DataMember]
        public string FriendlyErrorMessage{ get; set; }
        [DataMember]
        public bool hadError { get; set; }
        [DataMember]
        [JsonIgnore]
        public bool SFSuccess { get; set; }
        [DataMember]
        [JsonIgnore]
        public bool HashDashSuccess { get; set; }

    }
}
