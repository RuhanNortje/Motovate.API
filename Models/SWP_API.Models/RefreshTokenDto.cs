using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "RefreshTokenDto")]

    [KnownType(typeof(RefreshTokenDto))]
    public class RefreshTokenDto
    {
        [DataMember]
        public string UserId { get; set; }
        [DataMember]
        public string UserName { get; set; }
        [DataMember]
        public string ClientID { get; set; }
        [DataMember]
        public DateTime IssuedTime { get; set; }
        [DataMember]
        public DateTime ExpiredTime { get; set; }
        [DataMember]
        public string ProtectedTicket { get; set; }

    }

    public static class RefreshTokenMapper
    {

        public static RefreshToken MapToModel(RefreshTokenDto dto)
        {
            return new RefreshToken
            {
                UserId = dto.UserId,
                UserName = dto.UserName,
                ClientID = dto.ClientID,
                IssuedTime = dto.IssuedTime,
                ExpiredTime = dto.ExpiredTime,
                ProtectedTicket = dto.ProtectedTicket
            };
        }   

        public static RefreshTokenDto MapToDto(RefreshToken model)
        {
            return new RefreshTokenDto
            {
                UserId = model.UserId,
                UserName = model.UserName,
                ClientID = model.ClientID,
                IssuedTime = (DateTime)model.IssuedTime,
                ExpiredTime = (DateTime)model.ExpiredTime,
                ProtectedTicket = model.ProtectedTicket
            };
        }

    }   
}
