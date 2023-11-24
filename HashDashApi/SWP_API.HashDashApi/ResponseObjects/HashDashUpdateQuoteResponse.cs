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
        [DataMember] public string message { get; set; }
        [DataMember] public string ex_message { get; set; }
        [DataMember] public string stacktrace { get; set; }
        [DataMember] public string status { get; set; }
        [DataMember] public data data { get; set; }
    }
    public class data
    {
        [DataMember] public string DealerCode { get; set; }
        [DataMember] public string QuoteNo { get; set; }
        [DataMember] public int LeadID { get; set; }
        [DataMember] public int ClientID { get; set; }
        [DataMember] public int QuoteID { get; set; }
    }
}
