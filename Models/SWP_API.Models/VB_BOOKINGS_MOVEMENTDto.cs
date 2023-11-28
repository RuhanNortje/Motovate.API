using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "VB_BOOKINGS_MOVEMENTDto")]

    [KnownType(typeof(VB_BOOKINGS_MOVEMENTDto))]
    public class VB_BOOKINGS_MOVEMENTDto
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public int? VB_BOOKING_ID { get; set; }
        [DataMember] public int? VB_VEHICLE_ID { get; set; }
        [DataMember] public string USER_ID { get; set; }
        [DataMember] public DateTime? MOVEMENT_DATE { get; set; }
        [DataMember] public string STATUS { get; set; }

    }

    public class VB_BOOKINGS_MOVEMENTDtoMapper
    {

        public static VB_BOOKINGS_MOVEMENTDto MapToDto(VB_BOOKINGS_MOVEMENT model)
        {

            if (model == null)
                return null;

            var dto = new VB_BOOKINGS_MOVEMENTDto()
            { 
            
                ID = model.ID,
                VB_BOOKING_ID = model.VB_BOOKING_ID,
                VB_VEHICLE_ID = model.VB_VEHICLE_ID,
                USER_ID = model.USER_ID,
                MOVEMENT_DATE = model.MOVEMENT_DATE,
                STATUS = model.STATUS,

            }; 
            
            return dto;
            
        }

        public static VB_BOOKINGS_MOVEMENT MapToModel(VB_BOOKINGS_MOVEMENTDto dto)
        {

            if (dto == null)
                return null;

            var model = new VB_BOOKINGS_MOVEMENT()
            {

                ID = dto.ID,
                VB_BOOKING_ID = dto.VB_BOOKING_ID,
                VB_VEHICLE_ID = dto.VB_VEHICLE_ID,
                USER_ID = dto.USER_ID,
                MOVEMENT_DATE = dto.MOVEMENT_DATE,
                STATUS = dto.STATUS,

            };

            return model;

        }   

        public static List<VB_BOOKINGS_MOVEMENTDto> MapToDto(List<VB_BOOKINGS_MOVEMENT> models)
        {

            if (models == null)
                return null;

            var dtos = new List<VB_BOOKINGS_MOVEMENTDto>();

            foreach (var model in models)
            {

                var dto = MapToDto(model);
                dtos.Add(dto);

            }

            return dtos;

        }   


        public static List<VB_BOOKINGS_MOVEMENT> MapToModel(List<VB_BOOKINGS_MOVEMENTDto> dtos)
        {

            if (dtos == null)
                return null;

            var models = new List<VB_BOOKINGS_MOVEMENT>();

            foreach (var dto in dtos)
            {

                var model = MapToModel(dto);
                models.Add(model);

            }

            return models;

        }   

    }


}


