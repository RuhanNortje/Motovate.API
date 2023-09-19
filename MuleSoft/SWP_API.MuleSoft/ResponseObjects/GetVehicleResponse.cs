using Newtonsoft.Json;
using SWP_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.ResponseObjects
{
    public class GetVehicleResponse
    {
        [JsonProperty("Vehicle")]

        public VehicleDetail Vehicle { get; set; }

        [JsonProperty("Timeslots")]

        public TimePeriod_hours[] Timeslots { get; set; }   


        [JsonProperty("message")]

        public string message { get; set; }

        [JsonProperty("success")]
        public bool success { get; set; }


        [JsonProperty("apiName")]   
        public string apiName { get; set; } 



    }
}
