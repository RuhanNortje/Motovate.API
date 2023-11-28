using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models
{
    public class VehicleDetail
    {
        public int Vehicle_ID { get; set; }
        [JsonIgnore]
        public int DealerID { get; set; } 

        public string REGISTRATION { get; set; }    
        public string MAKE { get; set; }
        public string MODEL { get; set; }
        public string SERIES { get; set; }  
        public string dealer_name { get; set; }
        public string dealer_province { get; set; }
        public string dealer_city { get; set; } 
        public int modelId { get; set; }

    }

    public class VehicleBrand
    {
        public string brand { get; set; }
        public string model { get; set; }
    }
   
}
