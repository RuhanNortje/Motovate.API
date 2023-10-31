using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models
{
    public class TaskDto
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public string FOR_SALESMAN { get; set; }
        [DataMember]
        public int CONTACT_NO { get; set; }
        [DataMember]
        public string TASK_FOR { get; set; }
        [DataMember]
        public System.DateTime DATE_CREATED { get; set; }
        [DataMember]
        public string CREATED_BY { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_UPDATED { get; set; }
        [DataMember]
        public string UPDATED_BY { get; set; }
        [DataMember]
        public System.DateTime DATE_START { get; set; }
        [DataMember]
        public System.DateTime DATE_END { get; set; }
        [DataMember]
        public int LOOKUP_ID { get; set; }

        [DataMember]
        public string OPEN_YN { get; set; } = "Y";
        [DataMember]
        public string SYSTEM_GEN_YN { get; set; }

        [DataMember]
        public string DELETED_YN { get; set; } = "N";
        [DataMember]
        public int DEAL_NUMBER { get; set; }
        [DataMember]
        public Nullable<System.DateTime> REMINDER_DATE { get; set; }
        [DataMember]
        public string REMINDER_DISMISSED { get; set; }
        [DataMember]
        public string NOTES { get; set; }
        [DataMember]
        public string USER_NOTES { get; set; }
        [DataMember]
        public Nullable<int> ORIGINAL_ID { get; set; }

        [DataMember]
        public string SHOW_IN_DIARY_YN { get; set; } = "Y";
        [DataMember]
        public Nullable<int> PABX_CDR_ID { get; set; }
        [DataMember]
        public string AllDay_YN { get; set; }
        [DataMember]
        public Nullable<int> ATTENDEES_ID { get; set; }
        [DataMember]
        public Nullable<int> ATTENDEES_TASK_ID { get; set; }
        [DataMember]
        public Nullable<System.DateTime> AUTOHUB_EXPORT_DATE { get; set; }
        [DataMember]
        public string CAR_BRAND { get; set; }
        [DataMember]
        public string CAR_MODEL { get; set; }
        [DataMember]
        public string CAR_SERIES { get; set; }
        [DataMember]
        public Nullable<int> COMPANY_NO { get; set; }
        [DataMember]
        public string ISA_STATUS { get; set; }
        [DataMember]
        public string OUTLOOK_ID { get; set; }
        [DataMember]
        public string Recurrence { get; set; }
        [DataMember]
        public string Snoozed { get; set; }
        [DataMember]
        public Nullable<System.DateTime> Snoozed_Until { get; set; }
        [DataMember]
        public Nullable<int> TASK_FOLLOWUPS_ID { get; set; }
        [DataMember]
        public Nullable<int> ORIGIN_ID { get; set; }
        [DataMember]
        public Nullable<int> IdContact { get; set; }
        [DataMember]
        public Nullable<int> IdUser { get; set; }
        [DataMember]
        public string CONTACTTITLE { get; set; }
        [DataMember]
        public string CONTACTFIRST_NAME { get; set; }
        [DataMember]
        public string CONTACTLAST_NAME { get; set; }

        ////BCC/ BEGIN CUSTOM CODE SECTION 
        [DataMember]
        public string FullName
        {
            get { return $@"{CONTACTTITLE} {CONTACTFIRST_NAME} {CONTACTLAST_NAME}"; }
            protected set { }
        }

        [DataMember]
        public string TaskTypeLookupDescription { get; set; }

    }


    public class TaskRequest
    { 
        public int dealerId { get; set; }
        public int Contact_No { get; set; }

        public int idContact { get; set; }

        public DateTime startdate { get; set; }

        public DateTime endDate { get; set; }

        public int idUser_defualt { get; set; }
    
    }

    public static class TaskDtoMapper
    {
        public static TaskDto MapToDto(TASK model)
        {
            return new TaskDto
            {
                ID = model.ID,
                DEALER_ID = model.DEALER_ID,
                FOR_SALESMAN = model.FOR_SALESMAN,
                CONTACT_NO = model.CONTACT_NO,
                TASK_FOR = model.TASK_FOR,
                DATE_CREATED = model.DATE_CREATED,
                CREATED_BY = model.CREATED_BY,
                DATE_UPDATED = model.DATE_UPDATED,
                UPDATED_BY = model.UPDATED_BY,
                DATE_START = model.DATE_START,
                DATE_END = model.DATE_END,//.Date,
                LOOKUP_ID = model.LOOKUP_ID,
                OPEN_YN = model.OPEN_YN,
                SYSTEM_GEN_YN = model.SYSTEM_GEN_YN,
                DELETED_YN = model.DELETED_YN,
                DEAL_NUMBER = model.DEAL_NUMBER,
                REMINDER_DATE = model.REMINDER_DATE,
                REMINDER_DISMISSED = model.REMINDER_DISMISSED,
                NOTES = model.NOTES,
                USER_NOTES = model.USER_NOTES,
                ORIGINAL_ID = model.ORIGINAL_ID,
                SHOW_IN_DIARY_YN = model.SHOW_IN_DIARY_YN,
                PABX_CDR_ID = model.PABX_CDR_ID,
                AllDay_YN = model.AllDay_YN,
                ATTENDEES_ID = model.ATTENDEES_ID,
                ATTENDEES_TASK_ID = model.ATTENDEES_TASK_ID,
                AUTOHUB_EXPORT_DATE = model.AUTOHUB_EXPORT_DATE,
                CAR_BRAND = model.CAR_BRAND,
                CAR_MODEL = model.CAR_MODEL,
                CAR_SERIES = model.CAR_SERIES,
                COMPANY_NO = model.COMPANY_NO,
                ISA_STATUS = model.ISA_STATUS,
                OUTLOOK_ID = model.OUTLOOK_ID,
                Recurrence = model.Recurrence,
                Snoozed = model.Snoozed,
                Snoozed_Until = model.Snoozed_Until,
                TASK_FOLLOWUPS_ID = model.TASK_FOLLOWUPS_ID,
                ORIGIN_ID = model.ORIGIN_ID,
                IdContact = model.IdContact,
                IdUser = model.IdUser,
                CONTACTTITLE = model.CONTACT?.TITLE,
                CONTACTFIRST_NAME = model.CONTACT?.FIRST_NAME,
                CONTACTLAST_NAME = model.CONTACT?.LAST_NAME
            };
        }

        public static TASK MapToModel(TaskDto dto)
        {
            return new TASK
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                FOR_SALESMAN = dto.FOR_SALESMAN,
                CONTACT_NO = dto.CONTACT_NO,
                TASK_FOR = dto.TASK_FOR,
                DATE_CREATED = dto.DATE_CREATED,
                CREATED_BY = dto.CREATED_BY,
                DATE_UPDATED = dto.DATE_UPDATED,
                UPDATED_BY = dto.UPDATED_BY,
                DATE_START = dto.DATE_START,
                DATE_END = dto.DATE_END,
                LOOKUP_ID = dto.LOOKUP_ID,
                OPEN_YN = dto.OPEN_YN,
                SYSTEM_GEN_YN = dto.SYSTEM_GEN_YN,
                DELETED_YN = dto.DELETED_YN,
                DEAL_NUMBER = dto.DEAL_NUMBER,
                REMINDER_DATE = dto.REMINDER_DATE,
                REMINDER_DISMISSED = dto.REMINDER_DISMISSED,
                NOTES = dto.NOTES,
                USER_NOTES = dto.USER_NOTES,
                ORIGINAL_ID = dto.ORIGINAL_ID,
                SHOW_IN_DIARY_YN = dto.SHOW_IN_DIARY_YN,
                PABX_CDR_ID = dto.PABX_CDR_ID,
                AllDay_YN = dto.AllDay_YN,
                ATTENDEES_ID = dto.ATTENDEES_ID,
                ATTENDEES_TASK_ID = dto.ATTENDEES_TASK_ID,
                AUTOHUB_EXPORT_DATE = dto.AUTOHUB_EXPORT_DATE,
                CAR_BRAND = dto.CAR_BRAND,
                CAR_MODEL = dto.CAR_MODEL,
                CAR_SERIES = dto.CAR_SERIES,
                COMPANY_NO = dto.COMPANY_NO,
                ISA_STATUS = dto.ISA_STATUS,
                OUTLOOK_ID = dto.OUTLOOK_ID,
                Recurrence = dto.Recurrence,
                Snoozed = dto.Snoozed,
                Snoozed_Until = dto.Snoozed_Until,
                TASK_FOLLOWUPS_ID = dto.TASK_FOLLOWUPS_ID,
                ORIGIN_ID = dto.ORIGIN_ID,
                IdContact = dto.IdContact,
                IdUser = dto.IdUser
            };
        }

    }

}
