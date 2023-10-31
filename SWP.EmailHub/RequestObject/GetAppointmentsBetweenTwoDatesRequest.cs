using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.EmailHub.RequestObject
{
    [DataContract]
    public class GetAppointmentsBetweenTwoDatesRequest : RequestBase
    {
        public GetAppointmentsBetweenTwoDatesRequest()
        {
            RequestBase = base.GetBase();
        }

        [DataMember]
        public RequestBase RequestBase { get; set; }
        [DataMember]
        public DateTime StartDate { get; set; }
        [DataMember]
        public DateTime EndDate { get; set; }
    }
}
