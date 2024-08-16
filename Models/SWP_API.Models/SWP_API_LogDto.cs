using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "SWP_API_LogDto")]

    [KnownType(typeof(SWP_API_LogDto))]
    public class SWP_API_LogDto
    {
        
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public DateTime Call_Date { get; set; }
        [DataMember]
        public int From_IdIntegration { get; set; }
        [DataMember]
        public string FullRequest { get; set; }
        [DataMember]
        public string Controller_Name { get; set; }
        [DataMember]
        public string Controller_Function { get; set; }
        [DataMember]
        public string FullResponse { get; set; }
        [DataMember]
        public bool? HadError { get; set; }
        [DataMember]
        public DateTime? Call_Return_Date { get; set; } 
    }

    public static class SWP_API_LogDtoMapper
    {
        public static SWP_API_Logs MapDtoToModel(SWP_API_LogDto dto)
        {
            return new SWP_API_Logs {
                ID = dto.ID,
                Call_Date = dto.Call_Date,
                FullRequest = dto.FullRequest,
                Controller_Name = dto.Controller_Name,
                Controller_Function = dto.Controller_Function,  
                FullResponse = dto.FullResponse,
                HadError = dto.HadError,
                Call_Return_Date = dto.Call_Return_Date
            };
        }

        public static SWP_API_LogDto MapModelToDto(SWP_API_Logs model)
        {
            return new SWP_API_LogDto
            {
                ID = model.ID,
                Call_Date = model.Call_Date,
                FullRequest = model.FullRequest,
                Controller_Name = model.Controller_Name,
                Controller_Function = model.Controller_Function,
                FullResponse = model.FullResponse,
                HadError = model.HadError,
                Call_Return_Date = model.Call_Return_Date
            };
        }

    }
    public class SWP_API_LOGControllerCreateResponse : ResponseBase
    {
        [DataMember]
        public SWP_API_LogDto log { get; set; }
    }
}
