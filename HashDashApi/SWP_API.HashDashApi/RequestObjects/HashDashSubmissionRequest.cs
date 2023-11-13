using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace SWP_API.HashDashApi.ApiClasses.RequestObjects
{
    [DataContract]
    public class HashDashSubmissionRequest 
    {
     
        [IgnoreDataMember]
        [JsonIgnore]
        public string APIKey { get; set; }

        [DataMember]
        public HashDashSubmission HashDashSubmission { get; set; }

    }
}
