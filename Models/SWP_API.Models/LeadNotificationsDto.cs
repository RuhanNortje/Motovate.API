using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "LeadNotificationsDto")]

    [KnownType(typeof(LeadNotificationsDto))]
    public class LeadNotificationsDto
    {

        [DataMember] public int ID { get; set; }
        [DataMember] public int? Dealer_ID { get; set; }
        [DataMember] public int? Lead_ID { get; set; }
        [DataMember] public string Lead_Reference_No { get; set; }
        [DataMember] public DateTime Date_Inserted { get; set; }
        [DataMember] public bool? Actioned { get; set; }
        [DataMember] public string Actioned_Type { get; set; }
        [DataMember] public bool? Action_Success { get; set; }
        [DataMember] public string Email_Msg { get; set; }
        [DataMember] public DateTime? Email_Date_Sent { get; set; }
        [DataMember] public int? Action_Count { get; set; }
        [DataMember] public bool? UserActioned { get; set; }
        [DataMember] public int? EscalationStage { get; set; }
        [DataMember] public DateTime? EscalationDate { get; set; }
        [DataMember] public DateTime? UserAction_date { get; set; }
    }

    public static class LeadNotificationsDtoMapper
    {
        public static LEAD_NOTIFICATIONS  MapToModel(LeadNotificationsDto dto)
        {
            var model = new LEAD_NOTIFICATIONS();
            model.ID = dto.ID;
            model.Lead_ID = dto.Lead_ID;
            model.Lead_Reference_No = dto.Lead_Reference_No;
            model.Date_Inserted = dto.Date_Inserted;
            model.Actioned = dto.Actioned;
            model.Actioned_Type = dto.Actioned_Type;
            model.Action_Success = dto.Action_Success;
            model.Email_Msg = dto.Email_Msg;
            model.Email_Date_Sent = dto.Email_Date_Sent;
            model.Dealer_ID = dto.Dealer_ID;
            model.Action_Count = dto.Action_Count;
            model.EscalationStage = dto.EscalationStage;
            model.UserActioned = dto.UserActioned;
            model.EscalationDate = dto.EscalationDate;
            model.UserAction_Date = dto.UserAction_date;

            return model;
        }

        public static LeadNotificationsDto MapToDto(LEAD_NOTIFICATIONS mod)
        {
            return new LeadNotificationsDto
            {
                ID = mod.ID,
                Lead_ID = mod.Lead_ID,
                Lead_Reference_No = mod.Lead_Reference_No,
                Date_Inserted = mod.Date_Inserted,
                Actioned = mod.Actioned,
                Actioned_Type = mod.Actioned_Type,
                Action_Success = mod.Action_Success,
                Email_Msg = mod.Email_Msg,
                Email_Date_Sent = mod.Email_Date_Sent,
                Dealer_ID = mod.Dealer_ID,
                Action_Count = mod.Action_Count,
                EscalationStage = mod.EscalationStage,
                UserActioned = mod.UserActioned,
                EscalationDate = mod.EscalationDate,
                UserAction_date = mod.UserAction_Date
            };
        }
    }

}
