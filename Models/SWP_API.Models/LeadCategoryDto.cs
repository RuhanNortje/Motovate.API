using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "LeadCategoryDto")]

    [KnownType(typeof(LeadCategoryDto))]
    public class LeadCategoryDto
    {

        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public string DESCRIPTION { get; set; }
        [DataMember]
        public string SCRIPT_PATHNAME { get; set; }
        [DataMember]
        public string ESCALATION_1 { get; set; }
        [DataMember]
        public string ESCALATION_2 { get; set; }
        [DataMember]
        public string ESCALATION_3 { get; set; }
        [DataMember]
        public string DELETED_YN { get; set; }
        [DataMember]
        public byte[] SCRIPT_TEMPLATE { get; set; }
        [DataMember]
        public DateTime? EXPIRY_DATE { get; set; }
    }

    public static class LeadCategoryDtoMapper
    {
        public static LEAD_CATEGORIES MapDtoToModel(LeadCategoryDto dto)
        {
            return new LEAD_CATEGORIES
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                DESCRIPTION = dto.DESCRIPTION,
                SCRIPT_PATHNAME = dto.SCRIPT_PATHNAME,
                ESCALATION_1 = dto.ESCALATION_1,
                ESCALATION_2 = dto.ESCALATION_2,
                ESCALATION_3 = dto.ESCALATION_3,
                DELETED_YN = dto.DELETED_YN,
                SCRIPT_TEMPLATE = dto.SCRIPT_TEMPLATE,
                EXPIRY_DATE = dto.EXPIRY_DATE
            };

        }

        public static LeadCategoryDto MapModelToDto(LEAD_CATEGORIES model)
        {
            return new LeadCategoryDto
            {
                ID = model.ID,
                DEALER_ID = model.DEALER_ID,
                DESCRIPTION = model.DESCRIPTION,
                SCRIPT_PATHNAME = model.SCRIPT_PATHNAME,
                ESCALATION_1 = model.ESCALATION_1,
                ESCALATION_2 = model.ESCALATION_2,
                ESCALATION_3 = model.ESCALATION_3,
                DELETED_YN = model.DELETED_YN,
                SCRIPT_TEMPLATE = model.SCRIPT_TEMPLATE,
                EXPIRY_DATE = model.EXPIRY_DATE
            };

        }
    }
   
}
