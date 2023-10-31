using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.EmailClients.Smtp.APIClasses.RequestObjects
{
    [Serializable]
    [DataContract]
    public class SmtpRequestBase : RequestBase
    {
        [DataMember] public string LoginName { get; set; }
        [DataMember] public bool EnableSsl { get; set; }
        [DataMember] public string DealerName { get; set; }
    }
}
