using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;
using SWP_API.Shared.Enums;
using static SWP_API.Models.LeadsDto;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "APIExtractionDto")]

    [KnownType(typeof(APIExtractionDto))]
    public class APIExtractionDto
    {
        #region(DataMember & Enums)
        [DataMember]

        public int DEALER_CODE { get; set; }

        [DataMember]

        public string DEALER_NAME { get; set; }

        [DataMember]

        public string SALES_EXEC { get; set; }

        [DataMember]
        [JsonProperty("TITLE")]
        public string TITLE { get; set; }

        [DataMember]
        [JsonProperty("NAME")]
        public string NAME { get; set; }

        [DataMember]
        [JsonProperty("SURNAME")]
        public string SURNAME { get; set; }

        [DataMember]
        [JsonProperty("MOBILE")]
        public string MOBILE { get; set; }

        [DataMember]
        [JsonProperty("EMAIL")]
        public string EMAIL { get; set; }

        [DataMember]

        public string ID_NUMBER { get; set; }

        [DataMember]
        [JsonProperty("ADDRESS1")]
        public string ADDRESS1 { get; set; }

        [DataMember]
        [JsonProperty("ADDRESS2")]
        public string ADDRESS2 { get; set; }

        [DataMember]
        [JsonProperty("SUBURB")]
        public string SUBURB { get; set; }

        [DataMember]
        [JsonProperty("CITY")]
        public string CITY { get; set; }

        [DataMember]

        public string POSTAL_CODE { get; set; }

        [DataMember]

        public DateTime? CONTACT_ADDED { get; set; }

        [DataMember]

        public DateTime? CONTACT_UPDATED { get; set; }

        [DataMember]
 
        public string COMPANY_NAME { get; set; }

        [DataMember]

        public string COMPANY_ADDRESS1 { get; set; }

        [DataMember]

        public string COMPANY_ADDRESS2 { get; set; }

        [DataMember]

        public string COMPANY_SUBURB { get; set; }

        [DataMember]

        public string COMPANY_CITY { get; set; }

        [DataMember]

        public string COMPANY_POSTAL_CODE { get; set; }

        [DataMember]
        [JsonProperty("BRAND")]
        public string BRAND { get; set; }

        [DataMember]
        [JsonProperty("SERIES")]
        public string SERIES { get; set; }

        [DataMember]
        [JsonProperty("ORDER_TYPE")]
        public string ORDER_TYPE { get; set; }

        [DataMember]
        [JsonProperty("QUOTE NO")]
        public int QUOTE_NO { get; set; }

        [DataMember]
        [JsonProperty("VIN")]
        public string VIN { get; set; }

        [DataMember]
        [JsonProperty("COLOUR")]
        public string COLOUR { get; set; }

        [DataMember]

        public DateTime QUOTE_CREATED { get; set; }

        [DataMember]

        public DateTime? OTP_PRINTED { get; set; }

        [DataMember]

        public DateTime? SENT_TO_FNI { get; set; }

        [DataMember]

        public DateTime? OTP_SIGNED { get; set; }

        [DataMember]

        public DateTime? DELIVERY_DATE { get; set; }

        [DataMember]

        public DateTime? CANCELLATION_DATE { get; set; }

        [DataMember]

        public string QUOTE_STATUS { get; set; }

        #endregion

    }

    #region(Custom Classes)

    public class AllowedDealerExtraction
    {
        public int IntegrationClientID { get; set; }
        public List<int> allowedDealerIds { get; set; }
    }

    #region(Responses)
    public class ExtractionResponse
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        [JsonProperty("Data")]
        public List<APIExtractionDto> Data { get; set; }

    }

    #endregion
    #region(Requests)
    public class ExtractionRequest
    {
        [DataMember]
        public DateTime FromDate { get; set; }
        [DataMember]
 
        public DateTime ToDate { get; set; }
        [DataMember]

        public string DealerIdsCommaSep { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Integration_Company { get;set; }


    }

    #endregion
    #endregion
}
