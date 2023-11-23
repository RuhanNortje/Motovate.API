using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ApiClasses
{
    public class Customer
    {
        [JsonProperty("Customer")]
        [DataMember] public string FullCustomer { get; set; } //FUll name
        [DataMember] public string Email { get; set; }  
        [DataMember] public string Mobile { get; set; } 
        [DataMember] public string IDNumber { get; set; }  
    }
}
