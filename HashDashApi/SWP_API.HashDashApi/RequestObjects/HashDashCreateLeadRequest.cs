using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace SWP_API.HashDashApi.ApiClasses.RequestObjects
{
    [DataContract]
    public class HashDashCreateLeadRequest
    {

        [DataMember]
        public HashDashUpdateLead HashDashUpdateLead { get; set; }

    }
}
