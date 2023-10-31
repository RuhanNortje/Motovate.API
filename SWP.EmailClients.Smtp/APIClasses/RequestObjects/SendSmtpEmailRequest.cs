using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.EmailClients.Smtp.APIClasses.RequestObjects
{
    [DataContract]
    public class SendSmtpEmailRequest : SmtpRequestBase
    {
        public SendSmtpEmailRequest()
        {
            RequestBase = this.GetBase();
        }

        [DataMember]
        public RequestBase RequestBase { get; set; }
        [DataMember]
        public string Subject { get; set; }
        [DataMember]
        public string Body { get; set; }
        [DataMember]
        public List<string> ToRecipients { get; set; } = new List<string>();
        [DataMember]
        public List<string> CcRecipients { get; set; } = new List<string>();
        [DataMember]
        public List<string> BccRecipients { get; set; } = new List<string>();
        //todo: what about more than one attachment?
        [DataMember]
        public bool HasAttachment { get; set; }
        //[DataMember]
        //public string DocumentName { get; set; }
        [DataMember]
        public List<string> Attachments { get; set; }
        [DataMember]
        public bool ShouldSend { get; set; }
        [DataMember]
        public bool SendReadReceipt { get; set; }
        [DataMember]
        public bool RequiresAuthentication { get; set; }
    }
}
