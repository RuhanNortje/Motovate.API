using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace SWP_API.IXApi.APIClasses
{
    public class Vehicles
    {
        [DataMember] public string mmCode { get; set; }
        [DataMember] public List<imageList> imageList { get; set; }
        [DataMember] public string usedVehicleStockID { get; set; }
        [DataMember] public string vehicleStockID { get; set; }
        [DataMember] public string registration { get; set; }
        [DataMember] public string stockCode { get; set; }
        [DataMember] public string vin { get; set; }
        [DataMember] public string department { get; set; }
        [DataMember] public string year { get; set; }
        [DataMember] public string colour { get; set; }
        [DataMember] public string friendlyName { get; set; }
        [DataMember] public string mileage { get; set; }
        [DataMember] public string age { get; set; }
        [DataMember] public string loadDate { get; set; }
        [DataMember] public string loadMethod { get; set; }
        [DataMember] public string price { get; set; }
        [DataMember] public string specialPrice { get; set; }
        [DataMember] public string specialExpired { get; set; }
        [DataMember] public string hasSpecial { get; set; }
        [DataMember] public string comments { get; set; }
        [DataMember] public string extras { get; set; }
        [DataMember] public string youtube { get; set; }
        [DataMember] public string images { get; set; }
        [DataMember] public string primaryImage { get; set; }
        [DataMember] public string dealerName { get; set; }
        [DataMember] public string location { get; set; }
        [DataMember] public string clientID { get; set; }
        [DataMember] public string lastUpdate { get; set; }
        [DataMember] public string lastUpdateMethod { get; set; }
        [DataMember] public string leads { get; set; }
        [DataMember] public string status { get; set; }
        [DataMember] public string isProgram { get; set; }
        [DataMember] public string programName { get; set; }
        [DataMember] public string fsh { get; set; }
        [DataMember] public string commentString { get; set; }
        [DataMember] public string extrasString { get; set; }
        [DataMember] public string fshString { get; set; }
        [DataMember] public string wasPrice { get; set; }
        [DataMember] public int SystemOrdering { get;set; }
        [DataMember] public string engineNo { get; set; }
        [DataMember] public string make { get; set; }
        [DataMember] public string model { get; set; }
        [DataMember] public string description { get; set; }


    }
    public class HashDashIXStock
    {
        [DataMember] public string vehicleStockID { get; set; }
        [DataMember] public string stockCode { get; set; }
    }
}
