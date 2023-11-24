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
    [DataContract(Namespace = "SWP_API.Models", Name = "SECURITY_ROLEDto")]
    [KnownType(typeof(SECURITY_ROLEDto))]
    public class SECURITY_ROLEDto
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string CODE { get; set; }
        [DataMember]
        public string DESCRIPTION { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }  
    }

    public class SECURITY_ROLEDtoMapper
    { 
    
        public static SECURITY_ROLEDto MapToDto(SECURITY_ROLE model)
        {
            if (model == null)
                return null;

            var dto = new SECURITY_ROLEDto()
            {
                ID = model.ID,
                CODE = model.CODE,
                DESCRIPTION = model.DESCRIPTION,
                DEALER_ID = model.DEALER_ID
            };

            return dto;
        }

        public static SECURITY_ROLE MapToModel(SECURITY_ROLEDto dto)
        {
            if (dto == null)
                return null;

            var model = new SECURITY_ROLE()
            {
                ID = dto.ID,
                CODE = dto.CODE,
                DESCRIPTION = dto.DESCRIPTION,
                DEALER_ID = dto.DEALER_ID
            };

            return model;
        }

        public static List<SECURITY_ROLEDto> MapToDto(List<SECURITY_ROLE> models)
        {
            if (models == null)
                return null;

            var dtos = new List<SECURITY_ROLEDto>();
            foreach (var model in models)
            {
                dtos.Add(MapToDto(model));
            }

            return dtos;
        }

        public static List<SECURITY_ROLE> MapToModel(List<SECURITY_ROLEDto> dtos)
        {
            if (dtos == null)
                return null;

            var models = new List<SECURITY_ROLE>();
            foreach (var dto in dtos)
            {
                models.Add(MapToModel(dto));
            }

            return models;
        }
    
    }
}
