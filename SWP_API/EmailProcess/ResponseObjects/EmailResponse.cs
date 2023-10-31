using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using System.Xml.Linq;

namespace SWP_API.EmailProcess.ResponseObjects
{
    [DataContract(Namespace = "SWP_API.EmailProcess.ResponseObjects", Name = "EmailResponse")]
    [KnownType(typeof(EmailResponse))]
    [KnownType(typeof(ResponseBase))]
    public class EmailResponse : ResponseBase
    {
        [DataMember]
        public string Subject { get; set; }
        [DataMember]
        public string Body { get; set; }
        [DataMember]
        public List<string> ToRecipients { get; set; }
        [DataMember]
        public List<string> CcRecipients { get; set; }
        [DataMember]
        public List<string> BccRecipients { get; set; }
        [DataMember]
        public List<string> Attachments { get; set; }
        [DataMember]
        public bool ShouldSend { get; set; }
    }
}