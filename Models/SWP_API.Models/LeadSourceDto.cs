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
    [DataContract(Namespace = "SWP_API.Models", Name = "LeadSourceDto")]

    [KnownType(typeof(LeadSourceDto))]
    public class LeadSourceDto
    {

        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Source_Name { get; set; }
        [DataMember]
        public bool Get_Leads { get; set; }
        [DataMember]
        public bool Update_Leads_OnChange { get; set; }
        [DataMember]
        public bool Create_Leads { get; set; }
       
    }

    public static class LeadSourceDtoMapper
    {
        public static LEAD_SOURCES MapDtoToModel(LeadSourceDto dto)
        {
            return new LEAD_SOURCES
            {
                ID = dto.ID,
                Source_Name = dto.Source_Name,
                Get_Leads = dto.Get_Leads,  
                Update_Leads_OnChange = dto.Update_Leads_OnChange,
                Create_Leads = dto.Create_Leads
            };

        }

        public static LeadSourceDto MapModelToDto(LEAD_SOURCES model)
        {
            return new LeadSourceDto
            {
                ID = model.ID,
                Source_Name = model.Source_Name,
                Get_Leads = model.Get_Leads,
                Update_Leads_OnChange = model.Update_Leads_OnChange,
                Create_Leads = model.Create_Leads
            };

        }
    }
   
}
