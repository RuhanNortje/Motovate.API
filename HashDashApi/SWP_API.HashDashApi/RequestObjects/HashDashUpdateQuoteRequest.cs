using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace SWP_API.HashDashApi.ApiClasses.RequestObjects
{
    [DataContract]
    public class HashDashUpdateQuoteRequest
    {

        [DataMember]
        public HashDashUpdateQuote HashDashUpdateQuote { get; set; }

    }
}
