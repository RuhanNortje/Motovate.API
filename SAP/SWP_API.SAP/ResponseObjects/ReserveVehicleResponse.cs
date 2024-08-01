using SWP_API.SAP.APIClasses;
using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SWP_API.SAP.ResponseObjects
{
    [XmlRoot("OTP")]
    public class ReserveVehicleResponse : ResponseBase
    {
        [DataMember]
        [XmlElement("O_MESS")]
        public string Message { get; set; }
    }

    
}
