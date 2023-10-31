using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.EmailClients.Smtp.APIClasses.RequestObjects
{
    [DataContract]
    public class GetSmtpAppointmentsBetweenTwoDatesRequest : EwsRequestBase
    {
        [DataMember]
        public DateTime StartDate { get; set; }
        [DataMember]
        public DateTime EndDate { get; set; }
    }
}
