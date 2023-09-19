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
    [DataContract(Namespace = "SWP_API.Models", Name = "RegisterDto")]
    [KnownType(typeof(RegisterDto))]
    public class RegisterDto
    {
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public string FLAG { get; set; }
        [DataMember]
        public int NEXT_NUMBER { get; set; }
        [DataMember]
        public int IdRegister { get; set; }
    }

    public static class RegisterDtoMapper 
    {
        public static RegisterDto MapToDto(REGISTER model)
        {
            return new RegisterDto
            {
                DEALER_ID = model.DEALER_ID,
                FLAG = model.FLAG,
                NEXT_NUMBER = model.NEXT_NUMBER,
                IdRegister = model.IdRegister
            };
        }
    }

    
}
