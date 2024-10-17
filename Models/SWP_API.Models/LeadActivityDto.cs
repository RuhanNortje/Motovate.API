using System;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using SWP_API.DAL;

namespace SWP_API.Models
{
    [Serializable]
    [DataContract(Namespace = "SWP_API.Models", Name = "LeadActivityDto")]
    [KnownType(typeof(LeadActivityDto))]
    public class LeadActivityDto
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION 
        ////ECC/ END CUSTOM CODE SECTION 
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int LEADS_ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public int CONTACT_NO { get; set; }
        [DataMember]
        public string STATUS { get; set; }
        [DataMember]
        public string REMARK { get; set; }
        [DataMember]
        public System.DateTime DATEADDED { get; set; }
        [DataMember]
        public string SAP_PROCESSED { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATETIMEPROCESS { get; set; }
        [DataMember]
        public string SAPBPID { get; set; }
        [DataMember]
        public Nullable<int> SAPLEADNO { get; set; }
        [DataMember]
        public Nullable<int> IdContact { get; set; }
    }

    public class LeadActivityDtoMapper 
    {

        ////BCC/ BEGIN CUSTOM CODE SECTION 
        public LEAD_ACTIVITY MapToModel(LeadActivityDto dto)
        {

            ////BCC/ BEGIN CUSTOM CODE SECTION 
            return new LEAD_ACTIVITY
            {
                ID = dto.ID,
                LEADS_ID = dto.LEADS_ID,
                DEALER_ID = dto.DEALER_ID,
                CONTACT_NO = dto.CONTACT_NO,
                STATUS = dto.STATUS,
                REMARK = dto.REMARK,
                DATEADDED = dto.DATEADDED,
                SAP_PROCESSED = dto.SAP_PROCESSED,
                DATETIMEPROCESS = dto.DATETIMEPROCESS,
                SAPBPID = dto.SAPBPID,
                SAPLEADNO = dto.SAPLEADNO,
                IdContact = dto.IdContact
            };
            ////ECC/ END CUSTOM CODE SECTION 

        }

        public LeadActivityDto MapToDto(LEAD_ACTIVITY dto)
        {
            return new LeadActivityDto
            {
                ID = dto.ID,
                LEADS_ID = dto.LEADS_ID,
                DEALER_ID = dto.DEALER_ID,
                CONTACT_NO = dto.CONTACT_NO,
                STATUS = dto.STATUS,
                REMARK = dto.REMARK,
                DATEADDED = dto.DATEADDED,
                SAP_PROCESSED = dto.SAP_PROCESSED,
                DATETIMEPROCESS = dto.DATETIMEPROCESS,
                SAPBPID = dto.SAPBPID,
                SAPLEADNO = dto.SAPLEADNO,
                IdContact = dto.IdContact
            };
        }
     

    }
}
