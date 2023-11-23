using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ApiClasses.ResponseObjects
{
    [DataContract]
    public class HashDashUpdateQuoteResponse : ResponseBase
    {
        [DataMember] public bool success { get; set; }
        [DataMember] public string message { get; set; }
        [DataMember] public string ex_message { get; set; }
        [DataMember] public string stacktrace { get; set; }
}
}
