using SWP_API.SAP.APIClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SWP_API.SAP.RequestObjects
{
    public class ReserveVehicleRequest
    {
        [DataMember]
        public VehicleDetails VehicleDetails { get; set; }
        [DataMember]
        public int DealerID { get; set; }
    }

    
}
