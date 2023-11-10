using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SWP_API.Models
{
    [Serializable]
    [DataContract(Namespace = "SWP_API.Models", Name = "DealerGroupsDto")]
    [KnownType(typeof(DealerGroupsDto))]
    public class DealerGroupsDto
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION 
        ////ECC/ END CUSTOM CODE SECTION 
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int GROUP_ID { get; set; }
        [DataMember]
        public int PARENT_ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public int DEALER_CODE { get; set; }
    }

    public class DealerGroupsDtoMapper 
    { 
        ////BCC/ BEGIN CUSTOM CODE SECTION
        public DEALER_GROUPS MapToModel(DealerGroupsDto dto)
        {
            return new DEALER_GROUPS
            {
                ID = dto.ID,
                GROUP_ID = dto.GROUP_ID,
                PARENT_ID = dto.PARENT_ID,
                DEALER_ID = dto.DEALER_ID
            };
        }

        public DealerGroupsDto MapToDto(DEALER_GROUPS model, int DealerCode = -1)
        {
            return new DealerGroupsDto
            {
                ID = model.ID,
                GROUP_ID = model.GROUP_ID,
                PARENT_ID = model.PARENT_ID,
                DEALER_ID = model.DEALER_ID,
                DEALER_CODE = DealerCode
            };

        }
        ////ECC/ END CUSTOM CODE SECTION 
    }

}
