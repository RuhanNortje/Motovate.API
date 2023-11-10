using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace SWP_API.IXApi.APIClasses
{
    public class imageList
    {
        [DataMember]
        public string imageID { get; set; }
        [DataMember]
        public string imagePriority { get; set; }
        [DataMember]
        public string date { get; set; }
        [DataMember]
        public string url { get; set; }
    }
}
