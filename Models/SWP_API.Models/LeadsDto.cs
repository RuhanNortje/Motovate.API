using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;
using SWP_API.Shared.Enums;
using static SWP_API.Models.LeadsDto;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "LeadsDto")]

    [KnownType(typeof(LeadsDto))]
    public class LeadsDto
    {
        #region(DataMember & Enums)
        

        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int LEAD_CATEGORY_ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public string USER_ID { get; set; }
        [DataMember]
        public Nullable<int> CONTACT_NO { get; set; }
        [DataMember]
        public string TITLE { get; set; }
        [DataMember]
        public string FIRST_NAME { get; set; }
        [DataMember]
        public string LAST_NAME { get; set; }
        [DataMember]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        public string ID_NUMBER { get; set; }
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
        public string FAX_CODE { get; set; }
        [DataMember]
        public string FAX { get; set; }
        [DataMember]
        public string BRAND { get; set; }
        [DataMember]
        public string SERIES_CODE { get; set; }
        [DataMember]
        public string MODEL_CODE { get; set; }
        [DataMember]
        public string CHASSIS_NO { get; set; }
        [DataMember]
        public Nullable<decimal> PRICE { get; set; }
        [DataMember]
        public string REMARK { get; set; }
        [DataMember]
        public string CONTACTED_YN { get; set; }
        [DataMember]
        public string CANCELLED_YN { get; set; }
        [DataMember]
        public string CANCELLED_REASON { get; set; }
        [DataMember]
        public string CANCELLED_BY { get; set; }

        [DataMember]
        public Nullable<System.DateTime> DATE_CREATED { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_MODIFIED { get; set; }
        [DataMember]
        public string ALLOCATED_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_ALLOCATED { get; set; }
        [DataMember]
        public string KEEP_IN_VIEW_YN { get; set; }
        [DataMember]
        public string DELETED_YN { get; set; }
        [DataMember]
        public string EMAIL_LEAD_ID { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LAST_TIME_LEAD_GIVEN { get; set; }
        [DataMember]
        public string SAP_LEADS_NUMBER { get; set; }
        [DataMember]
        public string PENDING { get; set; }
        [DataMember]
        public string PENDING_DATE { get; set; }
        [DataMember]
        public string LEAD_TEXT { get; set; }
        [DataMember]
        public string LEAD_DESC { get; set; }
        [DataMember]
        public string HOT_COLD { get; set; }
        [DataMember]
        public string SERIES_DESC { get; set; }
        [DataMember]
        public string MODEL_DESC { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_CANCELLED { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_CONTACT_CREATED { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_CONTACTED { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_KEEP_IN_VIEW { get; set; }
        [DataMember]
        public string MOBILE_CODE { get; set; }
        [DataMember]
        public Nullable<int> IdTitle { get; set; }
        [DataMember]
        public Nullable<int> IdUser { get; set; }
        [DataMember]
        public int LEAD_CATEGORIESID { get; set; }
        [DataMember]
        public int LEAD_CATEGORIESDEALER_ID { get; set; }
        [DataMember]
        public string LEAD_CATEGORIESDESCRIPTION { get; set; }
        [DataMember]
        public string LEAD_CATEGORIESSCRIPT_PATHNAME { get; set; }
        [DataMember]
        public string LEAD_CATEGORIESESCALATION_1 { get; set; }
        [DataMember]
        public string LEAD_CATEGORIESESCALATION_2 { get; set; }
        [DataMember]
        public string LEAD_CATEGORIESESCALATION_3 { get; set; }
        [DataMember]
        public string LEAD_CATEGORIESDELETED_YN { get; set; }
        [DataMember]
        public byte[] LEAD_CATEGORIESSCRIPT_TEMPLATE { get; set; }
        [DataMember]
        public string VinNumber { get; set; }
        [DataMember] public string TRADEIN_MAKE { get; set; }
        [DataMember] public string TRADEIN_MODEL_DESC { get; set; }
        [DataMember] public int? TRADEIN_MODEL_YEAR { get; set; }
        [DataMember] public string TRADEIN_CONDITION { get; set; }
        [DataMember] public int? TRADEIN_MILEAGE { get; set; }
        [DataMember] public string TRADEIN_REGNO { get; set; }
        [DataMember] public decimal? TRADEIN_AMOUNT_OFFERED { get; set; }
        [DataMember] public string TRADEIN_TRANSMISSION_TYPE { get; set; }
        [DataMember] public string Customer_Marketing_OPT { get; set; }
        [DataMember] public decimal? Deposit { get; set; }
        [DataMember] public decimal? Interest_Rate { get; set; }
        [DataMember] public string TRADEIN_MMCODE { get; set; }
        [DataMember] public bool? Is_MM_Lead { get; set; }
        [DataMember]
        public string DealerName { get; set; }

        [DataMember]
        public string SalesExecName { get; set; }

        [DataMember]
        public string ALLOCATED_BY_USERID { get; set; }
        [DataMember]
        public string ALLOCATED_BY_FULLNAME { get; set; }
        [DataMember] public int? IdLeadSource { get; set; }
        [DataMember] public string SF_ID { get; set; }
        [DataMember] public string Vehicle_Category { get; set; }
        [DataMember] public string Stock_ID { get; set; }
        [DataMember] public string Configuration_Code { get; set; }
        [DataMember] public string HD_ID { get; set; }

        [DataMember] public string sent_to_Dealer { get; set; }
    }
    #endregion
    public static class LeadsDtoMapper
    {
        public static LEAD MapDtoToModel(LeadsDto dto)
        {
            return new LEAD
            {
                ID = dto.ID,
                LEAD_CATEGORY_ID = dto.LEAD_CATEGORY_ID,
                DEALER_ID = dto.DEALER_ID,
                USER_ID = dto.USER_ID,
                CONTACT_NO = dto.CONTACT_NO,
                TITLE = dto.TITLE,
                FIRST_NAME = dto.FIRST_NAME,
                LAST_NAME = dto.LAST_NAME,
                EMAIL_ADDRESS = dto.EMAIL_ADDRESS,
                ID_NUMBER = dto.ID_NUMBER,
                TELH_CODE = dto.TELH_CODE,
                TELH = dto.TELH,
                TELW_CODE = dto.TELW_CODE,
                TELW = dto.TELW,
                MOBILE = dto.MOBILE,
                FAX_CODE = dto.FAX_CODE,
                FAX = dto.FAX,
                BRAND = dto.BRAND,
                SERIES_CODE = dto.SERIES_CODE,
                MODEL_CODE = dto.MODEL_CODE,
                CHASSIS_NO = dto.CHASSIS_NO,
                PRICE = dto.PRICE,
                REMARK = dto.REMARK,
                CONTACTED_YN = dto.CONTACTED_YN,
                CANCELLED_YN = dto.CANCELLED_YN,
                CANCELLED_REASON = dto.CANCELLED_REASON,
                CANCELLED_BY = dto.CANCELLED_BY,
                DATE_CREATED = dto.DATE_CREATED,
                DATE_MODIFIED = dto.DATE_MODIFIED,
                ALLOCATED_YN = dto.ALLOCATED_YN,
                DATE_ALLOCATED = dto.DATE_ALLOCATED,
                KEEP_IN_VIEW_YN = dto.KEEP_IN_VIEW_YN,
                DELETED_YN = dto.DELETED_YN,
                EMAIL_LEAD_ID = dto.EMAIL_LEAD_ID,
                LAST_TIME_LEAD_GIVEN = dto.LAST_TIME_LEAD_GIVEN,
                SAP_LEADS_NUMBER = dto.SAP_LEADS_NUMBER,
                PENDING = dto.PENDING,
                PENDING_DATE = dto.PENDING_DATE,
                LEAD_TEXT = dto.LEAD_TEXT,
                LEAD_DESC = dto.LEAD_DESC,
                HOT_COLD = dto.HOT_COLD,
                SERIES_DESC = dto.SERIES_DESC,
                MODEL_DESC = dto.MODEL_DESC,
                DATE_CANCELLED = dto.DATE_CANCELLED,
                DATE_CONTACT_CREATED = dto.DATE_CONTACT_CREATED,
                DATE_CONTACTED = dto.DATE_CONTACTED,
                DATE_KEEP_IN_VIEW = dto.DATE_KEEP_IN_VIEW,
                MOBILE_CODE = dto.MOBILE_CODE,
                IdTitle = dto.IdTitle,
                IdUser = dto.IdUser,
                VinNumber = dto.VinNumber,
                ALLOCATED_BY_USERID = dto.ALLOCATED_BY_USERID,
                ALLOCATED_BY_FULLNAME = dto.ALLOCATED_BY_FULLNAME,
                //LEAD_CATEGORIES = dto.leadc
                TRADEIN_MODEL_DESC = dto.TRADEIN_MODEL_DESC,
                TRADEIN_MODEL_YEAR = dto.TRADEIN_MODEL_YEAR,
                TRADEIN_CONDITION = dto.TRADEIN_CONDITION,
                TRADEIN_MILEAGE = dto.TRADEIN_MILEAGE,
                TRADEIN_REGNO = dto.TRADEIN_REGNO,
                TRADEIN_AMOUNT_OFFERED = dto.TRADEIN_AMOUNT_OFFERED,
                TRADEIN_TRANSMISSION_TYPE = dto.TRADEIN_TRANSMISSION_TYPE,
                Customer_Marketing_OPT = dto.Customer_Marketing_OPT,
                Deposit = dto.Deposit,
                Interest_Rate = dto.Interest_Rate,
                TRADEIN_MAKE = dto.TRADEIN_MAKE,
                TRADEIN_MMCODE = dto.TRADEIN_MMCODE,
                Is_MM_Lead = dto.Is_MM_Lead,
                IdLeadSource = dto.IdLeadSource,
                SF_ID = dto.SF_ID,
                Vehicle_Category = dto.Vehicle_Category,
                Stock_ID = dto.Stock_ID,
                Configuration_Code = dto.Configuration_Code,
                HD_ID = dto.HD_ID

            };
        }
        public static LeadsDto MapModelToDto(LEAD model)
        {
            return new LeadsDto
            {
                ID = model.ID,
                LEAD_CATEGORY_ID = model.LEAD_CATEGORY_ID,
                DEALER_ID = model.DEALER_ID,
                USER_ID = model.USER_ID,
                CONTACT_NO = model.CONTACT_NO,
                TITLE = model.TITLE,
                FIRST_NAME = model.FIRST_NAME,
                LAST_NAME = model.LAST_NAME,
                EMAIL_ADDRESS = model.EMAIL_ADDRESS,
                ID_NUMBER = model.ID_NUMBER,
                TELH_CODE = model.TELH_CODE,
                TELH = model.TELH,
                TELW_CODE = model.TELW_CODE,
                TELW = model.TELW,
                MOBILE = model.MOBILE,
                FAX_CODE = model.FAX_CODE,
                FAX = model.FAX,
                BRAND = model.BRAND,
                SERIES_CODE = model.SERIES_CODE,
                MODEL_CODE = model.MODEL_CODE,
                CHASSIS_NO = model.CHASSIS_NO,
                PRICE = model.PRICE,
                REMARK = model.REMARK,
                CONTACTED_YN = model.CONTACTED_YN,
                CANCELLED_YN = model.CANCELLED_YN,
                CANCELLED_REASON = model.CANCELLED_REASON,
                CANCELLED_BY = model.CANCELLED_BY,
                DATE_CREATED = model.DATE_CREATED,
                DATE_MODIFIED = model.DATE_MODIFIED,
                ALLOCATED_YN = model.ALLOCATED_YN,
                DATE_ALLOCATED = model.DATE_ALLOCATED,
                KEEP_IN_VIEW_YN = model.KEEP_IN_VIEW_YN,
                DELETED_YN = model.DELETED_YN,
                EMAIL_LEAD_ID = model.EMAIL_LEAD_ID,
                LAST_TIME_LEAD_GIVEN = model.LAST_TIME_LEAD_GIVEN,
                SAP_LEADS_NUMBER = model.SAP_LEADS_NUMBER,
                PENDING = model.PENDING,
                PENDING_DATE = model.PENDING_DATE,
                LEAD_TEXT = model.LEAD_TEXT,
                LEAD_DESC = model.LEAD_DESC,
                HOT_COLD = model.HOT_COLD,
                SERIES_DESC = model.SERIES_DESC,
                MODEL_DESC = model.MODEL_DESC,
                DATE_CANCELLED = model.DATE_CANCELLED,
                DATE_CONTACT_CREATED = model.DATE_CONTACT_CREATED,
                DATE_CONTACTED = model.DATE_CONTACTED,
                DATE_KEEP_IN_VIEW = model.DATE_KEEP_IN_VIEW,
                MOBILE_CODE = model.MOBILE_CODE,
                IdTitle = model.IdTitle,
                //LEAD_CATEGORIESID = leadCategory?.ID ?? default(int),
                IdUser = model.IdUser,
                VinNumber = model.VinNumber,
                ALLOCATED_BY_USERID = model.ALLOCATED_BY_USERID,
                ALLOCATED_BY_FULLNAME = model.ALLOCATED_BY_FULLNAME,
                TRADEIN_MAKE = model.TRADEIN_MAKE,
                TRADEIN_MODEL_DESC = model.TRADEIN_MODEL_DESC,
                TRADEIN_MODEL_YEAR = model.TRADEIN_MODEL_YEAR,
                TRADEIN_CONDITION = model.TRADEIN_CONDITION,
                TRADEIN_MILEAGE = model.TRADEIN_MILEAGE,
                TRADEIN_REGNO = model.TRADEIN_REGNO,
                TRADEIN_AMOUNT_OFFERED = model.TRADEIN_AMOUNT_OFFERED,
                TRADEIN_TRANSMISSION_TYPE = model.TRADEIN_TRANSMISSION_TYPE,
                Customer_Marketing_OPT = model.Customer_Marketing_OPT,
                Deposit = model.Deposit,
                Interest_Rate = model.Interest_Rate,
                TRADEIN_MMCODE = model.TRADEIN_MMCODE,
                Is_MM_Lead = model.Is_MM_Lead,
                IdLeadSource = model.IdLeadSource,
                SF_ID = model.SF_ID,
                Vehicle_Category = model.Vehicle_Category,
                Stock_ID = model.Stock_ID,
                Configuration_Code = model.Configuration_Code,
                HD_ID = model.HD_ID,
                sent_to_Dealer = model.sent_to_Dealer,
                LEAD_CATEGORIESDESCRIPTION = model.LEAD_CATEGORIES?.DESCRIPTION  ?? "N/A"

            };
        }
        public static LEAD MapRequestDtoToModel(LeadsRequest dto)
        {
            return new LEAD
            {
                ID = dto.ID,
                //LEAD_CATEGORY_ID = dto.LEAD_CATEGORY_ID,
                //DEALER_ID = dto.DEALER_ID,
                USER_ID = dto.User_ID,
                //CONTACT_NO = dto.CONTACT_NO,
                TITLE = $@"{dto.TITLE.ToString()}.",
                FIRST_NAME = dto.FIRST_NAME,
                LAST_NAME = dto.LAST_NAME,
                EMAIL_ADDRESS = dto.EMAIL_ADDRESS,
                ID_NUMBER = dto.ID_Number,
                //TELH_CODE = dto.TELH_CODE,
                TELH = dto.HomeTelNr,
                //TELW_CODE = dto.TELW_CODE,
                TELW = dto.WorkTelNr,
                MOBILE = dto.MobileNr,
                //FAX_CODE = dto.FAX_CODE,
                //FAX = dto.FAX,
                BRAND = dto.Brand,
                SERIES_CODE = dto.Series_Code,
                MODEL_CODE = dto.Model_Code,
                CHASSIS_NO = dto.VINNr,
                //PRICE = dto.PRICE,
                CONTACTED_YN = "N",
                CANCELLED_YN = "N",
                //CANCELLED_REASON = dto.CANCELLED_REASON,
                //CANCELLED_BY = dto.CANCELLED_BY,
                DATE_CREATED = DateTime.Now,
                DATE_MODIFIED = DateTime.Now,
                ALLOCATED_YN = "N",
                //DATE_ALLOCATED = dto.DATE_ALLOCATED,
                KEEP_IN_VIEW_YN = "Y",
                DELETED_YN = "N",
                //EMAIL_LEAD_ID = dto.EMAIL_LEAD_ID,
                //LAST_TIME_LEAD_GIVEN = dto.LAST_TIME_LEAD_GIVEN,
                LEAD_DESC = dto.Lead_Description,
                SAP_LEADS_NUMBER = dto.LEAD_NUMBER,
                //PENDING = dto.PENDING,
                //PENDING_DATE = dto.PENDING_DATE,
                LEAD_TEXT = dto.Lead_Text,
                //LEAD_DESC = dto.LEAD_DESC,
                HOT_COLD = "Hot",
                SERIES_DESC = dto.Series,
                MODEL_DESC = dto.Model,
                //DATE_CANCELLED = dto.DATE_CANCELLED,
                //DATE_CONTACT_CREATED = dto.DATE_CONTACT_CREATED,
                //DATE_CONTACTED = dto.DATE_CONTACTED,
                //DATE_KEEP_IN_VIEW = dto.DATE_KEEP_IN_VIEW,
                //MOBILE_CODE = dto.MOBILE_CODE,
                //IdTitle = dto.IdTitle,
                IdUser = dto.IdUser == 0 ? (int?)null : dto.IdUser,
                VinNumber = dto.VINNr,
                DEALER_ID = dto.Dealer_ID,
                LEAD_CATEGORY_ID = dto.Lead_Category_ID,
                //ALLOCATED_BY_USERID = dto.ALLOCATED_BY_USERID,
                //ALLOCATED_BY_FULLNAME = dto.ALLOCATED_BY_FULLNAME,
                ////LEAD_CATEGORIES = dto.leadc
                //TRADEIN_MODEL_DESC = dto.TRADEIN_MODEL_DESC,
                //TRADEIN_MODEL_YEAR = dto.TRADEIN_MODEL_YEAR,
                //TRADEIN_CONDITION = dto.TRADEIN_CONDITION,
                //TRADEIN_MILEAGE = dto.TRADEIN_MILEAGE,
                //TRADEIN_REGNO = dto.TRADEIN_REGNO,
                //TRADEIN_AMOUNT_OFFERED = dto.TRADEIN_AMOUNT_OFFERED,
                //TRADEIN_TRANSMISSION_TYPE = dto.TRADEIN_TRANSMISSION_TYPE,
                //Customer_Marketing_OPT = dto.Customer_Marketing_OPT,
                //Deposit = dto.Deposit,
                //Interest_Rate = dto.Interest_Rate,
                //TRADEIN_MAKE = dto.TRADEIN_MAKE,
                //TRADEIN_MMCODE = dto.TRADEIN_MMCODE,
                //Is_MM_Lead = dto.Is_MM_Lead
            };
        }
        public static LEAD MapRequestDtoToModel(LeadsRequestHashDash dto)
        {
            return new LEAD
            {
                ID = dto.ID,
                //LEAD_CATEGORY_ID = dto.LEAD_CATEGORY_ID,
                //DEALER_ID = dto.DEALER_ID,
                //USER_ID = dto.USER_ID,
                //CONTACT_NO = dto.CONTACT_NO,
                TITLE = $@"{dto.TITLE.ToString()}.",
                FIRST_NAME = dto.FIRST_NAME,
                LAST_NAME = dto.LAST_NAME,
                EMAIL_ADDRESS = dto.EMAIL_ADDRESS,
                ID_NUMBER = dto.ID_Number,
                //TELH_CODE = dto.TELH_CODE,
                TELH = dto.HomeTelNr,
                //TELW_CODE = dto.TELW_CODE,
                TELW = dto.WorkTelNr,
                MOBILE = dto.MobileNr,
                //FAX_CODE = dto.FAX_CODE,
                //FAX = dto.FAX,
                BRAND = dto.Brand,
                SERIES_CODE = dto.Series_Code,
                MODEL_CODE = dto.Model_Code,
                CHASSIS_NO = dto.VINNr,
                //PRICE = dto.PRICE,
                CONTACTED_YN = "N",
                CANCELLED_YN = "N",
                //CANCELLED_REASON = dto.CANCELLED_REASON,
                //CANCELLED_BY = dto.CANCELLED_BY,
                DATE_CREATED = DateTime.Now,
                DATE_MODIFIED = DateTime.Now,
                ALLOCATED_YN = "N",
                //DATE_ALLOCATED = dto.DATE_ALLOCATED,
                //KEEP_IN_VIEW_YN = dto.KEEP_IN_VIEW_YN,
                //DELETED_YN = dto.DELETED_YN,
                //EMAIL_LEAD_ID = dto.EMAIL_LEAD_ID,
                //LAST_TIME_LEAD_GIVEN = dto.LAST_TIME_LEAD_GIVEN,
                LEAD_DESC = dto.Lead_Description,
                SAP_LEADS_NUMBER = dto.LEAD_NUMBER,
                //PENDING = dto.PENDING,
                //PENDING_DATE = dto.PENDING_DATE,
                LEAD_TEXT = dto.Lead_Text,
                //LEAD_DESC = dto.LEAD_DESC,
                HOT_COLD = "Hot",
                SERIES_DESC = dto.Series,
                MODEL_DESC = dto.Model,
                //DATE_CANCELLED = dto.DATE_CANCELLED,
                //DATE_CONTACT_CREATED = dto.DATE_CONTACT_CREATED,
                //DATE_CONTACTED = dto.DATE_CONTACTED,
                //DATE_KEEP_IN_VIEW = dto.DATE_KEEP_IN_VIEW,
                //MOBILE_CODE = dto.MOBILE_CODE,
                //IdTitle = dto.IdTitle,
                //IdUser = dto.IdUser,
                VinNumber = dto.VINNr,
                //ALLOCATED_BY_USERID = dto.ALLOCATED_BY_USERID,
                //ALLOCATED_BY_FULLNAME = dto.ALLOCATED_BY_FULLNAME,
                ////LEAD_CATEGORIES = dto.leadc
                //TRADEIN_MODEL_DESC = dto.TRADEIN_MODEL_DESC,
                //TRADEIN_MODEL_YEAR = dto.TRADEIN_MODEL_YEAR,
                //TRADEIN_CONDITION = dto.TRADEIN_CONDITION,
                //TRADEIN_MILEAGE = dto.TRADEIN_MILEAGE,
                //TRADEIN_REGNO = dto.TRADEIN_REGNO,
                //TRADEIN_AMOUNT_OFFERED = dto.TRADEIN_AMOUNT_OFFERED,
                //TRADEIN_TRANSMISSION_TYPE = dto.TRADEIN_TRANSMISSION_TYPE,
                //Customer_Marketing_OPT = dto.Customer_Marketing_OPT,
                //Deposit = dto.Deposit,
                //Interest_Rate = dto.Interest_Rate,
                //TRADEIN_MAKE = dto.TRADEIN_MAKE,
                //TRADEIN_MMCODE = dto.TRADEIN_MMCODE,
                //Is_MM_Lead = dto.Is_MM_Lead
                HD_ID = dto.HD_ID
            };
        }
        public static LEAD MapRequestDtoToModel(LeadsRequestSalesForce dto)
        {
            return new LEAD
            {
                ID = dto.ID,
                //LEAD_CATEGORY_ID = dto.LEAD_CATEGORY_ID,
                //DEALER_ID = dto.DEALER_ID,
                //USER_ID = dto.USER_ID,
                //CONTACT_NO = dto.CONTACT_NO,
                TITLE = $@"{dto.TITLE.ToString()}.",
                FIRST_NAME = dto.FIRST_NAME,
                LAST_NAME = dto.LAST_NAME,
                EMAIL_ADDRESS = dto.EMAIL_ADDRESS,
                ID_NUMBER = dto.ID_Number,
                //TELH_CODE = dto.TELH_CODE,
                TELH = dto.HomeTelNr,
                //TELW_CODE = dto.TELW_CODE,
                TELW = dto.WorkTelNr,
                MOBILE = dto.MobileNr,
                //FAX_CODE = dto.FAX_CODE,
                //FAX = dto.FAX,
                BRAND = dto.Brand,
                SERIES_CODE = dto.Series_Code,
                MODEL_CODE = dto.Model_Code,
                CHASSIS_NO = dto.VINNr,
                //PRICE = dto.PRICE,
                //REMARK = dto.Notes,
                CONTACTED_YN = "N",
                CANCELLED_YN = "N",
                //CANCELLED_REASON = dto.CANCELLED_REASON,
                //CANCELLED_BY = dto.CANCELLED_BY,
                DATE_CREATED = DateTime.Now,
                DATE_MODIFIED = DateTime.Now,
                ALLOCATED_YN = "N",
                //DATE_ALLOCATED = dto.DATE_ALLOCATED,
                KEEP_IN_VIEW_YN = "Y",
                DELETED_YN = "N",
                //EMAIL_LEAD_ID = dto.EMAIL_LEAD_ID,
                //LAST_TIME_LEAD_GIVEN = dto.LAST_TIME_LEAD_GIVEN,
                LEAD_DESC = dto.Lead_Description,
                SAP_LEADS_NUMBER = dto.LEAD_NUMBER,
                //PENDING = dto.PENDING,
                //PENDING_DATE = dto.PENDING_DATE,
                LEAD_TEXT = dto.Lead_Text,
                //LEAD_DESC = dto.LEAD_DESC,
                HOT_COLD = "Hot",
                SERIES_DESC = dto.Series,
                MODEL_DESC = dto.Model,
                //DATE_CANCELLED = dto.DATE_CANCELLED,
                //DATE_CONTACT_CREATED = dto.DATE_CONTACT_CREATED,
                //DATE_CONTACTED = dto.DATE_CONTACTED,
                //DATE_KEEP_IN_VIEW = dto.DATE_KEEP_IN_VIEW,
                //MOBILE_CODE = dto.MOBILE_CODE,
                //IdTitle = dto.IdTitle,
                //IdUser = dto.IdUser,
                VinNumber = dto.VINNr,
                //ALLOCATED_BY_USERID = dto.ALLOCATED_BY_USERID,
                //ALLOCATED_BY_FULLNAME = dto.ALLOCATED_BY_FULLNAME,
                ////LEAD_CATEGORIES = dto.leadc
                //TRADEIN_MODEL_DESC = dto.TRADEIN_MODEL_DESC,
                //TRADEIN_MODEL_YEAR = dto.TRADEIN_MODEL_YEAR,
                //TRADEIN_CONDITION = dto.TRADEIN_CONDITION,
                //TRADEIN_MILEAGE = dto.TRADEIN_MILEAGE,
                //TRADEIN_REGNO = dto.TRADEIN_REGNO,
                //TRADEIN_AMOUNT_OFFERED = dto.TRADEIN_AMOUNT_OFFERED,
                //TRADEIN_TRANSMISSION_TYPE = dto.TRADEIN_TRANSMISSION_TYPE,
                //Customer_Marketing_OPT = dto.Customer_Marketing_OPT,
                //Deposit = dto.Deposit,
                //Interest_Rate = dto.Interest_Rate,
                //TRADEIN_MAKE = dto.TRADEIN_MAKE,
                //TRADEIN_MMCODE = dto.TRADEIN_MMCODE,
                //Is_MM_Lead = dto.Is_MM_Lead,
                SF_ID = dto.SF_ID,
                Vehicle_Category = dto.Vehicle_Category,
                Stock_ID = dto.Stock_ID,
                Configuration_Code = dto.Configuration_Code,
            };
        }
        public static LEAD MapRequestDtoToModel(LeadCarsRequest dto)
        {
            return new LEAD
            {
                ID = dto.ID,
                //LEAD_CATEGORY_ID = dto.LEAD_CATEGORY_ID,
                //DEALER_ID = dto.DEALER_ID,
                //USER_ID = dto.USER_ID,
                //CONTACT_NO = dto.CONTACT_NO,
                TITLE = $@"{dto.TITLE.ToString()}.",
                FIRST_NAME = dto.FIRST_NAME,
                LAST_NAME = dto.LAST_NAME,
                EMAIL_ADDRESS = dto.EMAIL_ADDRESS,
                ID_NUMBER = dto.ID_Number,
                //TELH_CODE = dto.TELH_CODE,
                TELH = dto.HomeTelNr,
                //TELW_CODE = dto.TELW_CODE,
                TELW = dto.WorkTelNr,
                MOBILE = dto.MobileNr,
                //FAX_CODE = dto.FAX_CODE,
                //FAX = dto.FAX,
                BRAND = dto.Brand,
                SERIES_CODE = dto.Series_Code,
                MODEL_CODE = dto.Model_Code,
               // CHASSIS_NO = dto.VINNr,
                //PRICE = dto.PRICE,
                //REMARK = dto.Notes,
                CONTACTED_YN = "N",
                CANCELLED_YN = "N",
                //CANCELLED_REASON = dto.CANCELLED_REASON,
                //CANCELLED_BY = dto.CANCELLED_BY,
                DATE_CREATED = DateTime.Now,
                DATE_MODIFIED = DateTime.Now,
                ALLOCATED_YN = "N",
                //DATE_ALLOCATED = dto.DATE_ALLOCATED,
                KEEP_IN_VIEW_YN = "Y",
                DELETED_YN = "N",
                //EMAIL_LEAD_ID = dto.EMAIL_LEAD_ID,
                //LAST_TIME_LEAD_GIVEN = dto.LAST_TIME_LEAD_GIVEN,
                LEAD_DESC = dto.Lead_Description,
                //SAP_LEADS_NUMBER = dto.LEAD_NUMBER,
                //PENDING = dto.PENDING,
                //PENDING_DATE = dto.PENDING_DATE,
                //LEAD_TEXT = dto.Lead_Text,
                //LEAD_DESC = dto.LEAD_DESC,
                HOT_COLD = "Hot",
                SERIES_DESC = dto.Series,
                MODEL_DESC = dto.Model,
                //DATE_CANCELLED = dto.DATE_CANCELLED,
                //DATE_CONTACT_CREATED = dto.DATE_CONTACT_CREATED,
                //DATE_CONTACTED = dto.DATE_CONTACTED,
                //DATE_KEEP_IN_VIEW = dto.DATE_KEEP_IN_VIEW,
                //MOBILE_CODE = dto.MOBILE_CODE,
                //IdTitle = dto.IdTitle,
                //IdUser = dto.IdUser,
               // VinNumber = dto.VINNr,
                //ALLOCATED_BY_USERID = dto.ALLOCATED_BY_USERID,
                //ALLOCATED_BY_FULLNAME = dto.ALLOCATED_BY_FULLNAME,
                ////LEAD_CATEGORIES = dto.leadc
                //TRADEIN_MODEL_DESC = dto.TRADEIN_MODEL_DESC,
                //TRADEIN_MODEL_YEAR = dto.TRADEIN_MODEL_YEAR,
                //TRADEIN_CONDITION = dto.TRADEIN_CONDITION,
                //TRADEIN_MILEAGE = dto.TRADEIN_MILEAGE,
                //TRADEIN_REGNO = dto.TRADEIN_REGNO,
                //TRADEIN_AMOUNT_OFFERED = dto.TRADEIN_AMOUNT_OFFERED,
                //TRADEIN_TRANSMISSION_TYPE = dto.TRADEIN_TRANSMISSION_TYPE,
                //Customer_Marketing_OPT = dto.Customer_Marketing_OPT,
                //Deposit = dto.Deposit,
                //Interest_Rate = dto.Interest_Rate,
                //TRADEIN_MAKE = dto.TRADEIN_MAKE,
                //TRADEIN_MMCODE = dto.TRADEIN_MMCODE,
                //Is_MM_Lead = dto.Is_MM_Lead,
                //SF_ID = dto.SF_ID,
                //Vehicle_Category = dto.Vehicle_Category,
                //Stock_ID = dto.Stock_ID,
                //Configuration_Code = dto.Configuration_Code,
                sent_to_Dealer = dto.sent_to_Dealer,
            };
        }

    }
    #region(Custom Classes)
    #region(Responses)
    public class LeadsResponse
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public int SWP_Lead_ID { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        [JsonIgnore]
        public bool isNewLead { get; set; }
        public bool EcommerceIntegrated { get; set; }
        public bool SuccessfullyReserved { get; set; }
        public List<string> emailAddresses { get; set; }
        public string returnEmailBodyAddition { get; set; }
        public string VIN { get; set; }
        public int dealerId { get; set; }

    }
    public class LeadsResponseHashDash
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public int Contact_ID { get; set; }
        [DataMember]
        public int Lead_ID { get; set; }
        [DataMember]
        public string Status { get; set; }

    }
    #endregion
    #region(Requests)
    public class LeadsRequest
    {
        [DataMember]
        [JsonIgnore]
        public int ID { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Integration_Company { get; set; }
        [DataMember]
        [JsonRequired]
        public int SWP_DealerCode { get; set; }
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
        [JsonRequired]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        [JsonRequired]
        [DefaultValue("Test Drive API")]
        public string LEAD_CategoryDescription { get; set; }
        [DataMember]
        [JsonRequired]
        public string LEAD_NUMBER { get; set; }
        [DataMember]
        public string ID_Number { get; set; }
        [DataMember]
        public string MobileNr { get; set; }

        [DataMember]
        public string WorkTelNr { get; set; }

        [DataMember]
        public string HomeTelNr { get; set; }

        [DataMember]
        public string Brand { get; set; }
        [DataMember]
        public string Series_Code { get; set; }
        [DataMember]
        public string Series { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        public string Model_Code { get; set; }
        [DataMember]
        public string VINNr { get; set; }
        [DataMember]
        public string Lead_Text { get; set; }
        [DataMember]
        public string Lead_Description { get; set; }
        [DataMember]
        public LeadStatusEnum Lead_Status_Enum { get; set; }
        [DataMember]
        public int Dealer_ID { get; set; }
        [DataMember]
        public int Lead_Category_ID { get; set; }
        [DataMember]
        public string User_ID { get; set; }
        [DataMember]
        public int IdUser { get; set; }


    }
    public class LeadsRequestHashDash
    {
        [DataMember]
        [JsonIgnore]
        public int ID { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Integration_Company { get; set; }
        [DataMember]
        [JsonRequired]
        public int SWP_DealerCode { get; set; }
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
        [JsonRequired]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        [JsonRequired]
        public string LEAD_CategoryDescription { get; set; }
        [DataMember]
        [JsonRequired]
        public string LEAD_NUMBER { get; set; }
        [DataMember]
        [JsonRequired]
        public string HD_ID { get; set; }
        [DataMember]
        [JsonRequired]
        public string SWP_UserID { get; set; }
        [DataMember]
        [JsonRequired]
        public string HD_UserID { get; set; }
        [DataMember]
        public string ID_Number { get; set; }
        [DataMember]
        public string MobileNr { get; set; }

        [DataMember]
        public string WorkTelNr { get; set; }

        [DataMember]
        public string HomeTelNr { get; set; }

        [DataMember]
        public string Brand { get; set; }
        [DataMember]
        public string Series_Code { get; set; }
        [DataMember]
        public string Series { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        public string Model_Code { get; set; }
        [DataMember]
        public string VINNr { get; set; }
        [DataMember]
        public string Lead_Text { get; set; }
        [DataMember]
        public string Lead_Description { get; set; }
        [DataMember]
        public LeadStatusEnum Lead_Status_Enum { get; set; }
        [DataMember]
        public DateTime? Date_Allocated { get; set; }
        [DataMember]
        public DateTime? Date_Contacted { get; set; }
        [DataMember]
        public DateTime? Date_Cancelled { get; set; }
        [DataMember]
        public string Cancel_Reason { get; set; }

    }

    public class LeadsRequestSalesForce
    {
        [DataMember]
        [JsonIgnore]
        public int ID { get; set; }
        [DataMember]
        [JsonIgnore]
        public int SWP_LOG_ID { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Integration_Company { get; set; }
        [DataMember]
        [JsonRequired]
        public int SWP_DealerCode { get; set; }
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
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        [JsonRequired]
        public string LEAD_CategoryDescription { get; set; }
        [DataMember]
        [JsonRequired]
        public string LEAD_NUMBER { get; set; }
        [DataMember]
        [JsonRequired]
        public string SF_ID { get; set; }
        [DataMember]
        public string Stock_ID { get; set; }
        [DataMember]
        public string Vehicle_Category { get; set; }
        [DataMember]
        public string ID_Number { get; set; }
        [DataMember]
        public string MobileNr { get; set; }
        [DataMember]
        public string WorkTelNr { get; set; }
        [DataMember]
        public string HomeTelNr { get; set; }
        [DataMember]
        public string Brand { get; set; }
        [DataMember]
        public string Series_Code { get; set; }
        [DataMember]
        public string Series { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        public string Model_Code { get; set; }
        [DataMember]
        public string VINNr { get; set; }
        [DataMember]
        public string Lead_Text { get; set; }
        [DataMember]
        public string Lead_Description { get; set; }
        [DataMember]
        public string Configuration_Code { get; set; }
        [DataMember]
        public bool statusByLeadConv { get; set; }
        [DataMember]
        public string status { get; set; }

    }
    public class ExternalLeadsStatusUpdateRequest
    {
        [DataMember]
        [JsonRequired]
        public int SWP_Lead_ID { get; set; }
        [DataMember]
        [JsonRequired]
        public string Status { get; set; }
        [DataMember]
        [JsonRequired]
        public string Reason { get; set; }
        [DataMember]
        [JsonRequired]
        public string Remark { get; set; }
        [DataMember]
        public string Retail_Reg_Reference { get; set; }


    }

    public class LeadCarsRequest
    {
        [DataMember]
        [JsonIgnore]
        public int ID { get; set; }
        [DataMember]
        [JsonRequired]
        public int Dealer_ID { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Integration_Company { get; set; }
       
        [DataMember]
        [JsonRequired]
        public string TITLE { get; set; }
        [DataMember]
        [JsonRequired]
        public string FIRST_NAME { get; set; }
        [DataMember]
        [JsonRequired]
        public string LAST_NAME { get; set; }
        [DataMember]
        [JsonRequired]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        [JsonIgnore]
        [DefaultValue("Cars.co.za Lead entry")]
        public string LEAD_CategoryDescription { get; set; }
       
        [DataMember]
        public string ID_Number { get; set; }
        [DataMember]
        public string MobileNr { get; set; }

        [DataMember]
        [JsonIgnore]
        public string WorkTelNr { get; set; }

        [DataMember]
        [JsonIgnore]
        public string HomeTelNr { get; set; }

        [DataMember]
        public string Brand { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Series_Code { get; set; }
        [DataMember]
        public string Series { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        [JsonIgnore]
        public string Model_Code { get; set; }
        [DataMember]
        [JsonIgnore]
        public string LEAD_TEXT { get; set; }
        [DataMember]
        [JsonRequired]
        public string NEW_OR_USED { get; set; }
        [DataMember]
        public string Lead_Description { get; set; }
        [DataMember]
        public LeadStatusEnum Lead_Status_Enum { get; set; }
        [DataMember]
        [JsonIgnore]
        public string sent_to_Dealer { get; set; }
        [DataMember]
        [JsonIgnore]
        public string lead_source { get; set; }
    }

    #endregion
    #endregion
}
