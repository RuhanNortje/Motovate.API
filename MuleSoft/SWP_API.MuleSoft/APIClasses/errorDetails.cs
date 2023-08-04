using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.APIClasses
{
    public class errorDetails
    {
        [DataMember]
        public int code { get; set; }
        [DataMember]
        public string reason { get; set; }
        [DataMember]
        public string message { get; set; }

    }
}
