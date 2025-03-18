using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ResponseObjects
{
    public class HashDashCreateLeadResponse : ResponseBase
    {

        [DataMember]
        public string message { get; set; }
        [DataMember]
        public DateTime date_submitted { get; set; }
        [DataMember]
        public string leadid { get; set; }

        [DataMember]    
        public string clientid { get; set; }
        [DataMember]
        public string lead_ref { get; set; }
        [DataMember]
        public int id_swpApi_Log{ get; set; }
    }
}
