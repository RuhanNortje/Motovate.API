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
    [DataContract(Namespace = "SWP_API.Models", Name = "Leads_Sources_LinkDto")]
    [KnownType(typeof(Leads_Sources_LinkDto))]

    public class Leads_Sources_LinkDto
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public DateTime Create_Date { get; set; }
        [DataMember] public int IdLead { get; set; }
        [DataMember] public int IdLeadSource { get; set; }
        [DataMember] public string SourceName { get; set; }

        [DataMember] public bool SourceCanCreate { get; set; }
        [DataMember] public bool SourceCanUpdate { get; set; }  
        [DataMember] public bool SourceCanGet { get; set; }  


    }

    public static class Leads_Sources_LinkDtoMapper
    {

        public static Leads_Sources_Link MapToModel(Leads_Sources_LinkDto dto)
        {
            var model = new Leads_Sources_Link();
            model.ID = dto.ID;
            model.Create_Date = dto.Create_Date;
            model.IdLead = dto.IdLead;
            model.IdLeadSource = dto.IdLeadSource;

            return model;
        }


        public static Leads_Sources_LinkDto MapToDto(Leads_Sources_Link mod)
        {
            return new Leads_Sources_LinkDto
            {
                ID = mod.ID,
                Create_Date = mod.Create_Date,
                IdLead = mod.IdLead,
                IdLeadSource = mod.IdLeadSource,
                SourceName = mod.LEAD_SOURCES.Source_Name,
                SourceCanCreate = mod.LEAD_SOURCES.Create_Leads,
                SourceCanUpdate = mod.LEAD_SOURCES.Update_Leads_OnChange,
                SourceCanGet = mod.LEAD_SOURCES.Get_Leads
                
            };
        }

    }
}
