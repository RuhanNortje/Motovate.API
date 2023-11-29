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
    [DataContract(Namespace = "SWP_API.Models", Name = "NotificationMessageDto")]

    [KnownType(typeof(NotificationMessageDto))]
    public class NotificationMessageDto
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string TITLE { get; set; }
        [DataMember]
        public string BODY { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public int USER_ID { get; set; }
        [DataMember]
        public string READ_YN { get; set; }
        [DataMember]
        public string TYPE { get; set; }
        [DataMember]
        public Nullable<DateTime> DATE_CREATED { get; set; }
        [DataMember]
        public Nullable<DateTime> DATE_READ { get; set; }
    }

    public class NotificationMessageMapper 
    {

        public static NotificationMessageDto MapToDto(NOTIFICATION_MESSAGES entity)
        {
            NotificationMessageDto dto = new NotificationMessageDto();
            dto.ID = entity.ID;
            dto.TITLE = entity.TITLE;
            dto.BODY = entity.BODY;
            dto.DEALER_ID = entity.DEALER_ID;
            dto.USER_ID = entity.USER_ID;
            dto.READ_YN = entity.READ_YN;
            dto.TYPE = entity.TYPE;
            dto.DATE_CREATED = entity.DATE_CREATED;
            dto.DATE_READ = entity.DATE_READ;
            return dto;
        }   

        public static NOTIFICATION_MESSAGES MapToEntity(NotificationMessageDto dto)
        {
            NOTIFICATION_MESSAGES entity = new NOTIFICATION_MESSAGES();
            entity.ID = dto.ID;
            entity.TITLE = dto.TITLE;
            entity.BODY = dto.BODY;
            entity.DEALER_ID = dto.DEALER_ID;
            entity.USER_ID = dto.USER_ID;
            entity.READ_YN = dto.READ_YN;
            entity.TYPE = dto.TYPE;
            entity.DATE_CREATED = dto.DATE_CREATED;
            entity.DATE_READ = dto.DATE_READ;
            return entity;
        }

        public static List<NotificationMessageDto> MapToDto(List<NOTIFICATION_MESSAGES> entities)
        {
            List<NotificationMessageDto> dtos = new List<NotificationMessageDto>();
            foreach (var p in entities)
            {
                dtos.Add(MapToDto(p));
            }
            return dtos;
        }   

        public static List<NOTIFICATION_MESSAGES> MapToEntity(List<NotificationMessageDto> dtos)
        {
            List<NOTIFICATION_MESSAGES> entities = new List<NOTIFICATION_MESSAGES>();
            foreach (var p in dtos)
            {
                entities.Add(MapToEntity(p));
            }
            return entities;    
        }

    }

 }
