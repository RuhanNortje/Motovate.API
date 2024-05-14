using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.APIClasses
{
    public class Address
    {
        public string street { get; set; }
        [JsonProperty("postal-code")]
        public string postalCode { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string country { get; set; }
    }

    public class InterestCar
    {
        [JsonProperty("model-code")]
        public string modelCode { get; set; }
        public string carline { get; set; }
    }

    public class Lead
    {
        [JsonProperty("academic-title")]
        public string academicTitle { get; set; }
        [JsonProperty("first-name")]
        public string firstName { get; set; }
        [JsonProperty("last-name")]
        public string lastName { get; set; }
        [JsonProperty("id-number")]
        public string idNumber { get; set; }
        public string email { get; set; }
        public List<Dictionary<string, string>> interest { get; set; }
        public Address address { get; set; }
        public string phone { get; set; }
        public string mobile { get; set; }
        public string dealer { get; set; }
        public string notes { get; set; }
        public string source { get; set; }
        [JsonProperty("interest-cars")]
        public List<InterestCar> interestCars { get; set; }
        public string brand { get; set; }
        [JsonProperty("stock-id")]
        public string stockId { get; set; }
        public string type { get; set; }
        public string vin { get; set; }
        [JsonProperty("vehicle-category")]
        public string vehicleCategory { get; set; }
        [JsonProperty("configuration-code")]
        public string configurationCode { get; set; }
        [JsonProperty("consent-date")]
        public string consentDate { get; set; }
        [JsonProperty("information-comm")]
        public bool informationComm { get; set; }
        [JsonProperty("promotional-comm")]
        public bool promotionalComm { get; set; }
    }
}
