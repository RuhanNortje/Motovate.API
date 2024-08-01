using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SWP_API.SAP.APIClasses
{

    public enum ReserveFlag
    {
        R, // Reserve
        U // Unreserve
    }

    [XmlRoot("OTP")]
    public class VehicleDetails
    {
        [DataMember]
        [XmlElement("I_DLR_CODE")]
        public string DealerCode { get; set; }
        [DataMember]
        [XmlElement("I_VIN")]
        public string VIN { get; set; }
        [DataMember]
        [XmlElement("I_RESERVE_FLAG")]
        public ReserveFlag ReserveFlag { get; set; }
    }
}
