using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using Newtonsoft;
using Newtonsoft.Json;

namespace SWP_API.NMIApi.ApiClasses
{
    [JsonObject("vehicle")]
    public class NMIVehicle
    {
        [DataMember]
        public int vehicleID { get; set; }
        [DataMember]
        public string vehicleMake { get; set; }
        [DataMember]
        public string vehicleModel { get; set; }
        [DataMember]
        public string vehicleYear { get; set; }
        [DataMember]
        public string stockBookNumber { get; set; }

    }
}
