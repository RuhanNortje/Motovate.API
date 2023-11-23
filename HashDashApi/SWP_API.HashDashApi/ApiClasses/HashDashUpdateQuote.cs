using Newtonsoft.Json;
using SWP_API.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ApiClasses.RequestObjects
{
    [DataContract]
    public class HashDashUpdateQuote
    {
        [DataMember]
        public int LeadID { get; set; } //Only if leadID was provided by HashDash
        [DataMember]
        public string ClientID { get; set; }//HashDash ClientID
        [DataMember]
        public string DealerCode { get; set; } //SWP/MOTM dealercode
        [DataMember]
        public string Dealership { get; set; }//dealer name
        [DataMember]
        public Customer Customer { get; set; }
        [DataMember]
        public string QuoteNo { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        public string Series { get; set; }
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public string EngineNo { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public string StockNo { get; set; }
        [DataMember]
        public int Age { get; set; }
        [DataMember]
        public decimal PotentialGP { get; set; }
        [DataMember]
        public string Department { get; set; }

        [DataMember]
        public DateTime LastUpdate { get; set; }

        [DataMember]
        public string SalesExec { get; set; }

        [DataMember]
        public string SalesExecID { get; set; } //Sales Exec ID number
        [DataMember]
        public decimal BasePrice { get; set; }
        [DataMember]
        public decimal Discount { get; set; }
        [DataMember]
        public decimal Extras { get; set; }
        [DataMember]
        public decimal AdministrationFee { get; set; }
        [DataMember]
        public decimal AdministrativeCosts { get; set; }
        [DataMember]
        public decimal PDIFee { get; set; }
        [DataMember]
        public decimal ServiceProviderFee { get; set; }
        [DataMember]
        public decimal OnTheRoadFee { get; set; }
        [DataMember]
        public decimal LicenseAndRegFee { get; set; }
        [DataMember]
        public decimal TotalCost { get; set; }
        [DataMember]
        public DateTime ExpiryDate { get; set; }
        [DataMember]
        public List<VehicleOptions> FactoryOptions { get; set; }
        [DataMember]
        public List<VehicleOptions> DealerOptions { get; set; }
        [DataMember]
        public List<VehicleOptions> VapOptions { get; set; }
        [DataMember]
        public VehicleFinance VehicleFinance { get; set; }
        [DataMember]
        public string QuotePDF { get; set; } //base64 string for PDF
        [DataMember]
        public string ReferralLink { get; set; } //link to swp/motm quote url


    }
}
