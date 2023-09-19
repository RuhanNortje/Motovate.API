using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models
{

    [Serializable]
    [DataContract(Namespace = "SWP_API.Models", Name = "LookupDto")]
    [KnownType(typeof(LookupDto))]

    public class LookupDto
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public string CATEGORY { get; set; }
        [DataMember]
        public string CODE { get; set; }
        [DataMember]
        public string DESCRIPTION { get; set; }
        [DataMember]
        public Nullable<int> SEQUENCE { get; set; }
        [DataMember]
        public string BRAND { get; set; }
        [DataMember]
        public string PARENT_CATEGORY { get; set; }
        [DataMember]
        public Nullable<int> PARENT_ID { get; set; }
        [DataMember]
        public string LOOKUP_DELETED_YN { get; set; }
        [DataMember]
        public string OLD_LOOKUP_YN { get; set; }
        [DataMember]
        public string ACTIVE_YN { get; set; }
        [DataMember]
        public string DISPLAY_YN { get; set; }

    }

    public static class LookUpDtoMapper
    {

        public static LOOKUP MapToModel(LookupDto dto)
        {
            return new LOOKUP
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                CATEGORY = dto.CATEGORY,
                CODE = dto.CODE,
                DESCRIPTION = dto.DESCRIPTION,
                SEQUENCE = dto.SEQUENCE,
                BRAND = dto.BRAND,
                PARENT_CATEGORY = dto.PARENT_CATEGORY,
                PARENT_ID = dto.PARENT_ID,
                LOOKUP_DELETED_YN = dto.LOOKUP_DELETED_YN,
                OLD_LOOKUP_YN = dto.OLD_LOOKUP_YN,
                ACTIVE_YN = dto.ACTIVE_YN,
                DISPLAY_YN = dto.DISPLAY_YN
            };
        }//--/public LOOKUP MapDtoToModel(LookUpDto dto)


        public static LookupDto MapToDto(LOOKUP model)
        {
            return new LookupDto
            {
                ID = model.ID,
                DEALER_ID = model.DEALER_ID,
                CATEGORY = model.CATEGORY,
                CODE = model.CODE,
                DESCRIPTION = model.DESCRIPTION,
                SEQUENCE = model.SEQUENCE,
                BRAND = model.BRAND,
                PARENT_CATEGORY = model.PARENT_CATEGORY,
                PARENT_ID = model.PARENT_ID,
                LOOKUP_DELETED_YN = model.LOOKUP_DELETED_YN,
                OLD_LOOKUP_YN = model.OLD_LOOKUP_YN,
                ACTIVE_YN = model.ACTIVE_YN,
                DISPLAY_YN = model.DISPLAY_YN
            };
        }

    }
}
