using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SWP_API.Models
{

    [DataContract(Namespace = "SWP_API.Models", Name = "USER_LEADS_ASSIGNDto")]

    [KnownType(typeof(USER_LEADS_ASSIGNDto))]

    public class USER_LEADS_ASSIGNDto
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public int? User_ID { get; set; }
        [DataMember] public int? Dealer_ID { get; set; }
        [DataMember] public string Assign_next { get; set; }
        [DataMember] public int? Main_Dealer { get; set; }

        [DataMember] public string Department { get; set; }
    }
    public class USER_LEADS_ASSIGNDtoMapper  
    {
       
        public USER_LEADS_ASSIGNDto MapToDto(USER_LEADS_ASSIGN mod)
        {
            return new USER_LEADS_ASSIGNDto
            {
                ID = mod.ID,
                User_ID = mod.User_ID,
                Dealer_ID = mod.Dealer_ID,
                Assign_next = mod.Assign_next,
                Main_Dealer = mod.Main_Dealer,
                Department = mod.Department
            };
        }
        public USER_LEADS_ASSIGN MapToModel(USER_LEADS_ASSIGNDto dto)
        {
            var model = new USER_LEADS_ASSIGN();
            model.ID = dto.ID;
            model.User_ID = dto.User_ID;
            model.Dealer_ID = dto.Dealer_ID;
            model.Assign_next = dto.Assign_next;
            model.Main_Dealer = dto.Main_Dealer;
            model.Department = dto.Department;

            return model;
        }
        
    }
}
