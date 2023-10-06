using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SWP_API.Models
{
    [Serializable]
    [DataContract(Namespace = "SWP_API.Models", Name = "ParameterDto")]
    [KnownType(typeof(ParameterDto))]
    public class ParameterDto
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION 
        ////ECC/ END CUSTOM CODE SECTION 
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public string USER_ID { get; set; }
        [DataMember]
        public string CATEGORY { get; set; }
        [DataMember]
        public string CODE { get; set; }
        [DataMember]
        public string DESCRIPTION { get; set; }
        [DataMember]
        public string PARAM_VALUE { get; set; }
        [DataMember]
        public string PARAM_TYPE { get; set; }
        [DataMember]
        public string MANDATORY_YN { get; set; }
        [DataMember]
        public string SYSTEM_LEVEL_YN { get; set; }
        [DataMember]
        public string DEALER_LEVEL_YN { get; set; }
        [DataMember]
        public string USER_LEVEL_YN { get; set; }
        [DataMember]
        public string FORM_CATEGORY { get; set; }
        [DataMember]
        public int SEQUENCE { get; set; }
        [DataMember]
        public Nullable<int> PARENT_ID { get; set; }
    }

    public static class ParameterDtoMapper 
    {
        public static PARAMS_PRO MapFromDto(ParameterDto dto)
        {
            using (var dealerRepo = new Repository<PARAMS_PRO>())
            {
                return new PARAMS_PRO
                {
                    ID = dto.ID,
                    DEALER_ID = dto.DEALER_ID,
                    USER_ID = dto.USER_ID,
                    CATEGORY = dto.CATEGORY,
                    CODE = dto.CODE,
                    DESCRIPTION = dto.DESCRIPTION,
                    PARAM_VALUE = dto.PARAM_VALUE,
                    PARAM_TYPE = dto.PARAM_TYPE,
                    MANDATORY_YN = dto.MANDATORY_YN,
                    SYSTEM_LEVEL_YN = dto.SYSTEM_LEVEL_YN,
                    DEALER_LEVEL_YN = dto.DEALER_LEVEL_YN,
                    USER_LEVEL_YN = dto.USER_LEVEL_YN,
                    FORM_CATEGORY = dto.FORM_CATEGORY,
                    SEQUENCE = dto.SEQUENCE,
                    PARENT_ID = dto.PARENT_ID
                };
            }
        }   
        public static PARAMS_PRO MapToModel(ParameterDto dto)
        {
            return new PARAMS_PRO
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                USER_ID = dto.USER_ID,
                CATEGORY = dto.CATEGORY,
                CODE = dto.CODE,
                DESCRIPTION = dto.DESCRIPTION,
                PARAM_VALUE = dto.PARAM_VALUE,
                PARAM_TYPE = dto.PARAM_TYPE,
                MANDATORY_YN = dto.MANDATORY_YN,
                SYSTEM_LEVEL_YN = dto.SYSTEM_LEVEL_YN,
                DEALER_LEVEL_YN = dto.DEALER_LEVEL_YN,
                USER_LEVEL_YN = dto.USER_LEVEL_YN,
                FORM_CATEGORY = dto.FORM_CATEGORY,
                SEQUENCE = dto.SEQUENCE,
                PARENT_ID = dto.PARENT_ID
            };
        }
        public static ParameterDto MapToDto(PARAMS_PRO dto)
        {
            return new ParameterDto
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                USER_ID = dto.USER_ID,
                CATEGORY = dto.CATEGORY,
                CODE = dto.CODE,
                DESCRIPTION = dto.DESCRIPTION,
                PARAM_VALUE = dto.PARAM_VALUE,
                PARAM_TYPE = dto.PARAM_TYPE,
                MANDATORY_YN = dto.MANDATORY_YN,
                SYSTEM_LEVEL_YN = dto.SYSTEM_LEVEL_YN,
                DEALER_LEVEL_YN = dto.DEALER_LEVEL_YN,
                USER_LEVEL_YN = dto.USER_LEVEL_YN,
                FORM_CATEGORY = dto.FORM_CATEGORY,
                SEQUENCE = dto.SEQUENCE,
                PARENT_ID = dto.PARENT_ID
            };
        }

    }
}
