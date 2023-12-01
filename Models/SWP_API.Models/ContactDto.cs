using Newtonsoft.Json;
using SWP_API.DAL;
using SWP_API.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "ContactDto")]

    [KnownType(typeof(ContactDto))]
    public class ContactDto
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION 
        ////ECC/ END CUSTOM CODE SECTION 
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public Nullable<int> DEALER_ID { get; set; }
        [DataMember]
        public Nullable<int> CONTACT_NO { get; set; }
        [DataMember]
        public Nullable<int> COMPANY_NO { get; set; }
        [DataMember]
        public string TITLE { get; set; }
        [DataMember]
        public string FIRST_NAME { get; set; }
        [DataMember]
        public string INITIALS { get; set; }
        [DataMember]
        public string LAST_NAME { get; set; }
        [DataMember]
        public string SALUTATION { get; set; }
        [DataMember]
        public string EMAIL { get; set; }
        [DataMember]
        public string TELH_CODE { get; set; }
        [DataMember]
        public string TELH { get; set; }
        [DataMember]
        public string TELW_CODE { get; set; }
        [DataMember]
        public string TELW { get; set; }
        [DataMember]
        public string MOBILE { get; set; }
        [DataMember]
        public string PREF_PHONE { get; set; }
        [DataMember]
        public string FAX_CODE { get; set; }
        [DataMember]
        public string FAX { get; set; }
        [DataMember]
        public string ID_TYPE { get; set; }
        [DataMember]
        public string ID_NUMBER { get; set; }
        [DataMember]
        public string DEALER_CUSTOMER_NO { get; set; }
        [DataMember]
        public Nullable<int> WHOLESALER_CUSTOMER_NO { get; set; }
        [DataMember]
        public Nullable<int> OPPORTUNITY_ID { get; set; }
        [DataMember]
        public Nullable<int> TEMPERATURE { get; set; }
        [DataMember]
        public string CLIENT_DRIVER_STATUS { get; set; }
        [DataMember]
        public string POSTAL_ADDRESS_1 { get; set; }
        [DataMember]
        public string POSTAL_ADDRESS_2 { get; set; }
        [DataMember]
        public string POSTAL_SUBURB { get; set; }
        [DataMember]
        public string POSTAL_CODE { get; set; }
        [DataMember]
        public string STREET_ADDRESS_1 { get; set; }
        [DataMember]
        public string STREET_ADDRESS_2 { get; set; }
        [DataMember]
        public string SUBURB { get; set; }
        [DataMember]
        public string CITY { get; set; }
        [DataMember]
        public string STATE { get; set; }
        [DataMember]
        public string STREET_CODE { get; set; }
        [DataMember]
        public string COUNTRY { get; set; }
        [DataMember]
        public string DRIVERS_LIC_NO { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DRIVERS_LIC_EXPIRY { get; set; }
        [DataMember]
        public Nullable<System.DateTime> BIRTHDATE { get; set; }
        [DataMember]
        public Nullable<System.DateTime> SPOUSE_BIRTHDATE { get; set; }
        [DataMember]
        public Nullable<System.DateTime> WEDDING_DATE { get; set; }
        [DataMember]
        public Nullable<int> NO_OF_KIDS { get; set; }
        [DataMember]
        public Nullable<decimal> ANNUAL_INCOME { get; set; }
        [DataMember]
        public string PARTNER_TITLE { get; set; }
        [DataMember]
        public string PARTNER_FIRST_NAME { get; set; }
        [DataMember]
        public string PARTNER_LAST_NAME { get; set; }
        [DataMember]
        public string SECRETARY_TITLE { get; set; }
        [DataMember]
        public string SECRETARY_FIRST_NAME { get; set; }
        [DataMember]
        public string SECRETARY_LAST_NAME { get; set; }
        [DataMember]
        public string SECRETARY_EMAIL { get; set; }
        [DataMember]
        public Nullable<int> CUSTOMER_STATUS_ID { get; set; }
        [DataMember]
        public Nullable<int> FOLLOWUP_OCCURENCE_ID { get; set; }
        [DataMember]
        public Nullable<int> PREF_LANGUAGE_ID { get; set; }
        [DataMember]
        public Nullable<int> FAMILY_ID { get; set; }
        [DataMember]
        public Nullable<int> RELIGION_ID { get; set; }
        [DataMember]
        public Nullable<int> PROFESSION_ID { get; set; }
        [DataMember]
        public Nullable<int> VEHICLE_PARK_ID { get; set; }
        [DataMember]
        public Nullable<int> ORIGIN_ID { get; set; }
        [DataMember]
        public Nullable<int> BCAW_ID { get; set; }
        [DataMember]
        public Nullable<int> FAV_MAGAZINE_ID { get; set; }
        [DataMember]
        public string USERDEF_STR1 { get; set; }
        [DataMember]
        public string USERDEF_STR2 { get; set; }
        [DataMember]
        public string USERDEF_STR3 { get; set; }
        [DataMember]
        public Nullable<int> USERDEF_NUM1 { get; set; }
        [DataMember]
        public Nullable<int> USERDEF_NUM2 { get; set; }
        [DataMember]
        public Nullable<int> USERDEF_NUM3 { get; set; }
        [DataMember]
        public Nullable<decimal> USERDEF_MONEY1 { get; set; }
        [DataMember]
        public Nullable<decimal> USERDEF_MONEY2 { get; set; }
        [DataMember]
        public Nullable<decimal> USERDEF_MONEY3 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> USERDEF_DATE1 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> USERDEF_DATE2 { get; set; }
        [DataMember]
        public Nullable<System.DateTime> USERDEF_DATE3 { get; set; }
        [DataMember]
        public string U_TITLE { get; set; }
        [DataMember]
        public string U_FIRST_NAME { get; set; }
        [DataMember]
        public string U_LAST_NAME { get; set; }
        [DataMember]
        public string U_TOWN { get; set; }
        [DataMember]
        public string PLAN_FOLLOW_UPS_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_CREATED { get; set; }
        [DataMember]
        public string CREATED_BY { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_MODIFIED { get; set; }
        [DataMember]
        public string MODIFIED_BY { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_OF_LAST_PURCHASE { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_OF_MOST_RECENT_TASK { get; set; }
        [DataMember]
        public string OPEN_PROSPECT_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_PROSPECT_GRABBED { get; set; }
        [DataMember]
        public string GRABBED_BY { get; set; }
        [DataMember]
        public string CONTACT_ACTIVE_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_DELETED { get; set; }
        [DataMember]
        public string DELETED_BY { get; set; }
        [DataMember]
        public string REMARK { get; set; }
        [DataMember]
        public string ALLOWED_IN_DB_YN { get; set; }
        [DataMember]
        public string USE_CAMPAIGNS_YN { get; set; }
        [DataMember]
        public string KYC_VERIFICATION_YN { get; set; }
        [DataMember]
        public string KYC_TYPE { get; set; }
        [DataMember]
        public Nullable<System.DateTime> KYC_DATE { get; set; }
        [DataMember]
        public string MAIDEN_NAME { get; set; }
        [DataMember]
        public string INTERNET_ACCESS { get; set; }
        [DataMember]
        public string GENDER { get; set; }
        [DataMember]
        public string HOBBY { get; set; }
        [DataMember]
        public string FUTURE_COM_YN { get; set; }
        [DataMember]
        public string DRIVER_YN { get; set; }
        [DataMember]
        public Nullable<int> OWNER_CONTACT_NO { get; set; }
        [DataMember]
        public string POSTAL_POBOX_YN { get; set; }
        [DataMember]
        public string EMPLOYER { get; set; }
        [DataMember]
        public string PROPERCASE { get; set; }
        [DataMember]
        public string MAIN_FLEET_CONTACT { get; set; }
        [DataMember]
        public Nullable<int> SALES_CYCLE { get; set; }
        [DataMember]
        public Nullable<int> LEAD_ID { get; set; }
        [DataMember]
        public Nullable<int> POINTOFCONTACT_ID { get; set; }
        [DataMember]
        public string EMAIL2 { get; set; }
        [DataMember]
        public string ORIGIN_EXTRA_INFO { get; set; }
        [DataMember]
        public Nullable<int> AUTOHUB_EXPORT_CONTACT_NUMBER { get; set; }
        [DataMember]
        public Nullable<System.DateTime> AUTOHUB_EXPORT_DATE { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_VALIDATED { get; set; }
        [DataMember]
        public string DEACTIVATED { get; set; }
        [DataMember]
        public Nullable<int> DEACTIVATED_CODE { get; set; }
        [DataMember]
        public string DEAL_OFF_COMMENT { get; set; }
        [DataMember]
        public string DEAL_OFF_YN { get; set; }
        [DataMember]
        public string DRIVERS_LIC_CODE { get; set; }
        [DataMember]
        public string EMAIL_ADDRESS_VALID_YN { get; set; }
        [DataMember]
        public string EMAIL3 { get; set; }
        [DataMember]
        public string EXCLUDE_PHONE { get; set; }
        [DataMember]
        public string EXCLUDE_SMS_YN { get; set; }
        [DataMember]
        public string EXTRA_ORIGIN_INFO { get; set; }
        [DataMember]
        public string HAS_EMAIL { get; set; }
        [DataMember]
        public string ID_NUMBER_VALID_YN { get; set; }
        [DataMember]
        public string ISA_STATUS { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LAST_DEAL_OFF_DATE { get; set; }
        [DataMember]
        public string MAILABLE { get; set; }
        [DataMember]
        public string MOBILE_CODE { get; set; }
        [DataMember]
        public string MOBILE_CODE2 { get; set; }
        [DataMember]
        public string MOBILE_CODE3 { get; set; }
        [DataMember]
        public string MOBILE2 { get; set; }
        [DataMember]
        public string MOBILE3 { get; set; }
        [DataMember]
        public Nullable<int> NATIONALITY_ID { get; set; }
        [DataMember]
        public string NOSHOW { get; set; }
        [DataMember]
        public Nullable<int> POSITION_ID { get; set; }
        [DataMember]
        public string POSTAL_ADDRESS_SAME_PHYS { get; set; }
        [DataMember]
        public string POSTAL_ADDRESS_VALID_YN { get; set; }
        [DataMember]
        public string POSTAL_TYPE { get; set; }
        [DataMember]
        public string SALES_EXEC { get; set; }
        [DataMember]
        public string STREET_ADDRESS_VALID_YN { get; set; }
        [DataMember]
        public string WORK_ADDRESS_1 { get; set; }
        [DataMember]
        public string WORK_ADDRESS_2 { get; set; }
        [DataMember]
        public string WORK_ADDRESS_SAME_PHYS { get; set; }
        [DataMember]
        public string WORK_CITY { get; set; }
        [DataMember]
        public string WORK_CODE { get; set; }
        [DataMember]
        public string WORK_COUNTRY { get; set; }
        [DataMember]
        public string WORK_STATE { get; set; }
        [DataMember]
        public string WORK_SUBURB { get; set; }
        [DataMember]
        public Nullable<int> IdTitle { get; set; }
        [DataMember]
        public Nullable<int> IdCreatedBy { get; set; }
        [DataMember]
        public string TitleArabic { get; set; }
        [DataMember]
        public string FirstNameArabic { get; set; }
        [DataMember]
        public string LastNameArabic { get; set; }

        [DataMember]
        public Nullable<int> IdCompany { get; set; }

        [DataMember]
        public bool IsLicenseCardScanned { get; set; }

        [DataMember]
        public Nullable<int> IdDecodeResult { get; set; }

        [DataMember]
        public string General_Info_Communication { get; set; }

        [DataMember]
        public string Promotional_Info_Communication { get; set; }

        [DataMember]
        public Nullable<int> Category_Lookup_ID { get; set; }

        ////BCC/ BEGIN CUSTOM CODE SECTION
        [DataMember]
        public string FullName
        {
            get { return $@"{TITLE} {LAST_NAME}, {FIRST_NAME}"; }
            protected set { }
        }
        ////ECC/ END CUSTOM CODE SECTION 
        [DataMember]
        public string CUSTOMERREFERENCEID { get; set; }

        [DataMember]
        public bool? Is_Vehicle_Trader { get; set; }
        [DataMember]
        public string HD_ID { get; set; }
    }

    public class ContactRequest
    {
        public int DealerID {get; set;}

        public string Title { get; set;}
        public string FirstName {get; set;}
        public string LastName {get; set;}
        public string EmailAddress{ get; set;}
        public string PhoneNumber {get; set;}   
        public int iduser { get; set;}
        public string user_id { get; set; } 
    
    }

    public class ContactResponse
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public int ContactNo { get; set; }
        [DataMember]
        public int Contact_ID { get; set; }
        [DataMember]
        public string Status { get; set; }

    }


    public static class ContactDtoMapper
    {

        public static ContactDto MapToDto(CONTACT model)
        {
            return new ContactDto
            {
                ID = model.ID,
                DEALER_ID = model.DEALER_ID,
                CONTACT_NO = model.CONTACT_NO,
                COMPANY_NO = model.COMPANY_NO,
                TITLE = model.TITLE,
                FIRST_NAME = model.FIRST_NAME,
                INITIALS = model.INITIALS,
                LAST_NAME = model.LAST_NAME,
                SALUTATION = model.SALUTATION,
                EMAIL = model.EMAIL,
                TELH_CODE = model.TELH_CODE,
                TELH = model.TELH,
                TELW_CODE = model.TELW_CODE,
                TELW = model.TELW,
                MOBILE = model.MOBILE,
                PREF_PHONE = model.PREF_PHONE,
                FAX_CODE = model.FAX_CODE,
                FAX = model.FAX,
                ID_TYPE = model.ID_TYPE,
                ID_NUMBER = model.ID_NUMBER,
                DEALER_CUSTOMER_NO = model.DEALER_CUSTOMER_NO,
                WHOLESALER_CUSTOMER_NO = model.WHOLESALER_CUSTOMER_NO,
                OPPORTUNITY_ID = model.OPPORTUNITY_ID,
                TEMPERATURE = model.TEMPERATURE,
                CLIENT_DRIVER_STATUS = model.CLIENT_DRIVER_STATUS,
                POSTAL_ADDRESS_1 = model.POSTAL_ADDRESS_1,
                POSTAL_ADDRESS_2 = model.POSTAL_ADDRESS_2,
                POSTAL_SUBURB = model.POSTAL_SUBURB,
                POSTAL_CODE = model.POSTAL_CODE,
                STREET_ADDRESS_1 = model.STREET_ADDRESS_1,
                STREET_ADDRESS_2 = model.STREET_ADDRESS_2,
                SUBURB = model.SUBURB,
                CITY = model.CITY,
                STATE = model.STATE,
                STREET_CODE = model.STREET_CODE,
                COUNTRY = model.COUNTRY,
                DRIVERS_LIC_NO = model.DRIVERS_LIC_NO,
                DRIVERS_LIC_EXPIRY = model.DRIVERS_LIC_EXPIRY,
                BIRTHDATE = model.BIRTHDATE,
                SPOUSE_BIRTHDATE = model.SPOUSE_BIRTHDATE,
                WEDDING_DATE = model.WEDDING_DATE,
                NO_OF_KIDS = model.NO_OF_KIDS,
                ANNUAL_INCOME = model.ANNUAL_INCOME,
                PARTNER_TITLE = model.PARTNER_TITLE,
                PARTNER_FIRST_NAME = model.PARTNER_FIRST_NAME,
                PARTNER_LAST_NAME = model.PARTNER_LAST_NAME,
                SECRETARY_TITLE = model.SECRETARY_TITLE,
                SECRETARY_FIRST_NAME = model.SECRETARY_FIRST_NAME,
                SECRETARY_LAST_NAME = model.SECRETARY_LAST_NAME,
                SECRETARY_EMAIL = model.SECRETARY_EMAIL,
                CUSTOMER_STATUS_ID = model.CUSTOMER_STATUS_ID,
                FOLLOWUP_OCCURENCE_ID = model.FOLLOWUP_OCCURENCE_ID,
                PREF_LANGUAGE_ID = model.PREF_LANGUAGE_ID,
                FAMILY_ID = model.FAMILY_ID,
                RELIGION_ID = model.RELIGION_ID,
                PROFESSION_ID = model.PROFESSION_ID,
                VEHICLE_PARK_ID = model.VEHICLE_PARK_ID,
                ORIGIN_ID = model.ORIGIN_ID,
                BCAW_ID = model.BCAW_ID,
                FAV_MAGAZINE_ID = model.FAV_MAGAZINE_ID,
                USERDEF_STR1 = model.USERDEF_STR1,
                USERDEF_STR2 = model.USERDEF_STR2,
                USERDEF_STR3 = model.USERDEF_STR3,
                USERDEF_NUM1 = model.USERDEF_NUM1,
                USERDEF_NUM2 = model.USERDEF_NUM2,
                USERDEF_NUM3 = model.USERDEF_NUM3,
                USERDEF_MONEY1 = model.USERDEF_MONEY1,
                USERDEF_MONEY2 = model.USERDEF_MONEY2,
                USERDEF_MONEY3 = model.USERDEF_MONEY3,
                USERDEF_DATE1 = model.USERDEF_DATE1,
                USERDEF_DATE2 = model.USERDEF_DATE2,
                USERDEF_DATE3 = model.USERDEF_DATE3,
                U_TITLE = model.U_TITLE,
                U_FIRST_NAME = model.U_FIRST_NAME,
                U_LAST_NAME = model.U_LAST_NAME,
                U_TOWN = model.U_TOWN,
                PLAN_FOLLOW_UPS_YN = model.PLAN_FOLLOW_UPS_YN,
                DATE_CREATED = model.DATE_CREATED,
                CREATED_BY = model.CREATED_BY,
                DATE_MODIFIED = model.DATE_MODIFIED,
                MODIFIED_BY = model.MODIFIED_BY,
                DATE_OF_LAST_PURCHASE = model.DATE_OF_LAST_PURCHASE,
                DATE_OF_MOST_RECENT_TASK = model.DATE_OF_MOST_RECENT_TASK,
                OPEN_PROSPECT_YN = model.OPEN_PROSPECT_YN,
                DATE_PROSPECT_GRABBED = model.DATE_PROSPECT_GRABBED,
                GRABBED_BY = model.GRABBED_BY,
                CONTACT_ACTIVE_YN = model.CONTACT_ACTIVE_YN,
                DATE_DELETED = model.DATE_DELETED,
                DELETED_BY = model.DELETED_BY,
                REMARK = model.REMARK,
                ALLOWED_IN_DB_YN = model.ALLOWED_IN_DB_YN,
                USE_CAMPAIGNS_YN = model.USE_CAMPAIGNS_YN,
                KYC_VERIFICATION_YN = model.KYC_VERIFICATION_YN,
                KYC_TYPE = model.KYC_TYPE,
                KYC_DATE = model.KYC_DATE,
                MAIDEN_NAME = model.MAIDEN_NAME,
                INTERNET_ACCESS = model.INTERNET_ACCESS,
                GENDER = model.GENDER,
                HOBBY = model.HOBBY,
                FUTURE_COM_YN = model.FUTURE_COM_YN,
                DRIVER_YN = model.DRIVER_YN,
                OWNER_CONTACT_NO = model.OWNER_CONTACT_NO,
                POSTAL_POBOX_YN = model.POSTAL_POBOX_YN,
                EMPLOYER = model.EMPLOYER,
                PROPERCASE = model.PROPERCASE,
                MAIN_FLEET_CONTACT = model.MAIN_FLEET_CONTACT,
                SALES_CYCLE = model.SALES_CYCLE,
                LEAD_ID = model.LEAD_ID,
                POINTOFCONTACT_ID = model.POINTOFCONTACT_ID,
                EMAIL2 = model.EMAIL2,
                ORIGIN_EXTRA_INFO = model.ORIGIN_EXTRA_INFO,
                AUTOHUB_EXPORT_CONTACT_NUMBER = model.AUTOHUB_EXPORT_CONTACT_NUMBER,
                AUTOHUB_EXPORT_DATE = model.AUTOHUB_EXPORT_DATE,
                DATE_VALIDATED = model.DATE_VALIDATED,
                DEACTIVATED = model.DEACTIVATED,
                DEACTIVATED_CODE = model.DEACTIVATED_CODE,
                DEAL_OFF_COMMENT = model.DEAL_OFF_COMMENT,
                DEAL_OFF_YN = model.DEAL_OFF_YN,
                DRIVERS_LIC_CODE = model.DRIVERS_LIC_CODE,
                EMAIL_ADDRESS_VALID_YN = model.EMAIL_ADDRESS_VALID_YN,
                EMAIL3 = model.EMAIL3,
                EXCLUDE_PHONE = model.EXCLUDE_PHONE,
                EXCLUDE_SMS_YN = model.EXCLUDE_SMS_YN,
                EXTRA_ORIGIN_INFO = model.EXTRA_ORIGIN_INFO,
                HAS_EMAIL = model.HAS_EMAIL,
                ID_NUMBER_VALID_YN = model.ID_NUMBER_VALID_YN,
                ISA_STATUS = model.ISA_STATUS,
                LAST_DEAL_OFF_DATE = model.LAST_DEAL_OFF_DATE,
                MAILABLE = model.MAILABLE,
                MOBILE_CODE = model.MOBILE_CODE,
                MOBILE_CODE2 = model.MOBILE_CODE2,
                MOBILE_CODE3 = model.MOBILE_CODE3,
                MOBILE2 = model.MOBILE2,
                MOBILE3 = model.MOBILE3,
                NATIONALITY_ID = model.NATIONALITY_ID,
                NOSHOW = model.NOSHOW,
                POSITION_ID = model.POSITION_ID,
                POSTAL_ADDRESS_SAME_PHYS = model.POSTAL_ADDRESS_SAME_PHYS,
                POSTAL_ADDRESS_VALID_YN = model.POSTAL_ADDRESS_VALID_YN,
                POSTAL_TYPE = model.POSTAL_TYPE,
                SALES_EXEC = model.SALES_EXEC,
                STREET_ADDRESS_VALID_YN = model.STREET_ADDRESS_VALID_YN,
                WORK_ADDRESS_1 = model.WORK_ADDRESS_1,
                WORK_ADDRESS_2 = model.WORK_ADDRESS_2,
                WORK_ADDRESS_SAME_PHYS = model.WORK_ADDRESS_SAME_PHYS,
                WORK_CITY = model.WORK_CITY,
                WORK_CODE = model.WORK_CODE,
                WORK_COUNTRY = model.WORK_COUNTRY,
                WORK_STATE = model.WORK_STATE,
                WORK_SUBURB = model.WORK_SUBURB,
                IdTitle = model.IdTitle,
                IdCreatedBy = model.IdCreatedBy,
                TitleArabic = model.TitleArabic,
                FirstNameArabic = model.FirstNameArabic,
                LastNameArabic = model.LastNameArabic,
                IdCompany = model.IdCompany,
                IsLicenseCardScanned = model.IsLicenseCardScanned,
                IdDecodeResult = model.IdDecodeResult,
                General_Info_Communication = model.General_Info_Communication,
                Promotional_Info_Communication = model.Promotional_Info_Communication,
                Category_Lookup_ID = model.Category_Lookup_ID,
                CUSTOMERREFERENCEID = model.CUSTOMERREFERENCEID,
                Is_Vehicle_Trader = model.Is_Vehicle_Trader,
                HD_ID = model.HD_ID
            };
        }


    }
    #region (Custom)

    public class HashDashContactDto
    {
        [DataMember]
        [JsonIgnore]
        public int ID { get; set; }
        [DataMember]
        [JsonIgnore]
        public Nullable<int> CONTACT_NO { get; set; }
        [DataMember]
        [JsonRequired]
        public TitleEnums TITLE { get; set; }
        [DataMember]
        [JsonRequired]
        public string FIRST_NAME { get; set; }
        [DataMember]
        [JsonRequired]
        public string LAST_NAME { get; set; }
        [DataMember]
        public string EMAIL { get; set; }
        [DataMember]
        public string TELH { get; set; }
        [DataMember]
        public string TELW { get; set; }
        [DataMember]
        public string MOBILE { get; set; }
        [DataMember]
        public string ID_NUMBER { get; set; }
        [DataMember]
        public IDTypes ID_Type { get; set; }
        [DataMember]
        [JsonRequired]
        public bool General_Info_Communication { get; set; }
        [DataMember]
        [JsonRequired]
        public bool Promotional_Info_Communication { get; set; }
        [DataMember]
        public string POSTAL_ADDRESS_1 { get; set; }
        [DataMember]
        public string POSTAL_SUBURB { get; set; }
        [DataMember]
        public string POSTAL_CITY { get; set; }
        [DataMember]
        public string POSTAL_CODE { get; set; }
        [DataMember]
        public string STREET_ADDRESS_1 { get; set; }
        [DataMember]
        public string SUBURB { get; set; }
        [DataMember]
        public string CITY { get; set; }
        [DataMember]
        public string STREET_CODE { get; set; }
        [DataMember]
        [JsonRequired]
        public string HD_Contact_ID { get; set; }

    }
    #endregion
}
