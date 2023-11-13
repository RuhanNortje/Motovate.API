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
    public class HashDashUpdateLead
    {
        [DataMember]
        [JsonIgnore]
        public int ID { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Integration_Company { get; set; }
        [DataMember]
        [JsonRequired]
        public int SWP_DealerCode { get; set; }
        [DataMember]
        [JsonRequired]
        public int SWP_DealerID { get; set; }
        [DataMember]
        [JsonRequired]
        public TitleEnums TITLE { get; set; }
        [DataMember]
        [JsonRequired]
        public string FIRST_NAME { get; set; }
        [DataMember]
        [JsonRequired]
        public string LAST_NAME { get; set; }
        [DataMember]
        [JsonRequired]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        [JsonRequired]
        public string LEAD_CategoryDescription { get; set; }
        [DataMember]
        [JsonRequired]
        public string LEAD_NUMBER { get; set; }
        [DataMember]
        [JsonRequired]
        public string HD_ID { get; set; }
        [DataMember]
        [JsonRequired]
        public string SWP_UserID { get; set; }
        [DataMember]
        [JsonRequired]
        public string HD_UserID { get; set; }
        [DataMember]
        public string ID_Number { get; set; }
        [DataMember]
        public string MobileNr { get; set; }

        [DataMember]
        public string WorkTelNr { get; set; }

        [DataMember]
        public string HomeTelNr { get; set; }

        [DataMember]
        public string Brand { get; set; }
        [DataMember]
        public string Series_Code { get; set; }
        [DataMember]
        public string Series { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        public string Model_Code { get; set; }
        [DataMember]
        public string VINNr { get; set; }
        [DataMember]
        public string Lead_Text { get; set; }
        [DataMember]
        public string Lead_Description { get; set; }
        [DataMember]
        public LeadStatusEnum Lead_Status_Enum { get; set; }
        [DataMember]
        public DateTime? Date_Allocated { get; set; }
        [DataMember]
        public DateTime? Date_Contacted { get; set; }
        [DataMember]
        public DateTime? Date_Cancelled { get; set; }
        [DataMember]
        public string Cancel_Reason { get; set; }

    }
}
