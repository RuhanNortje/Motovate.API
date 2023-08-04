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
    [DataContract(Namespace = "SWP_API.Models", Name = "ParamsApiDto")]

    [KnownType(typeof(ParamsApiDto))]
    public class ParamsApiDto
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
        public string PARAM_VALUE { get; set; }
        [DataMember]
        public string PARAM_TYPE { get; set; }
    }

    public static class ParamsApiDtoMapper
    {
        public static PARAMS_API MapDtoToModel(ParamsApiDto dto)
        {
            return new PARAMS_API
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                CATEGORY = dto.CATEGORY,
                CODE = dto.CODE,
                DESCRIPTION = dto.DESCRIPTION,
                PARAM_VALUE = dto.PARAM_VALUE,
                PARAM_TYPE = dto.PARAM_TYPE
            };

        }

        public static ParamsApiDto MapModelToDto(PARAMS_API model)
        {
            return new ParamsApiDto
            {
                ID = model.ID,
                DEALER_ID = model.DEALER_ID,
                CATEGORY = model.CATEGORY,
                CODE = model.CODE,
                DESCRIPTION = model.DESCRIPTION,
                PARAM_VALUE = model.PARAM_VALUE,
                PARAM_TYPE = model.PARAM_TYPE
            };

        }
    }
   
}
