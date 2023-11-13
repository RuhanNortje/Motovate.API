using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ResponseObjects
{
    public class HashDashUpdateLeadResponse : ResponseBase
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
        public bool hadError { get; set; }
    }
}
