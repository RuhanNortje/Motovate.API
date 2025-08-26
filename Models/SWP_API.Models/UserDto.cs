using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Enums;
using static SWP_API.Models.LeadsDto;

namespace SWP_API.Models
{
    [DataContract(Namespace = "SWP_API.Models", Name = "UserDto")]

    [KnownType(typeof(UserDto))]
    public class UserDto
    {

        public enum UserRolesEnum
        {
            [Description("FNIMEM"), EnumMember(Value = "FNIMEM")]
            FinancePerson = 0,
            [Description("SALEXE"), EnumMember(Value = "SALEXE")]
            SalesExecutive = 1,
            [Description("DEAPRI"), EnumMember(Value = "DEAPRI")]
            DealerPrinciple = 2,
            [Description("SALMAN"), EnumMember(Value = "SALMAN")]
            SalesManager = 3,
        }

        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public string USER_ID { get; set; }
        [DataMember]
        public string TITLE { get; set; }
        [DataMember]
        public string FIRST_NAME { get; set; }
        [DataMember]
        public string LAST_NAME { get; set; }
        [DataMember]
        public string PASSWORD { get; set; }
        [DataMember]
        public string CELLPHONE { get; set; }
        [DataMember]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        public string IDNUMBER { get; set; }
        [DataMember]
        public string TELH_CODE { get; set; }
        [DataMember]
        public string TELH_NUMBER { get; set; }
        [DataMember]
        public string TELWD_CODE { get; set; }
        [DataMember]
        public string TELWD_NUMBER { get; set; }
        [DataMember]
        public string FAX_CODE { get; set; }
        [DataMember]
        public string FAX_NUMBER { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_OF_BIRTH { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_OF_EMPLOYMENT { get; set; }
        [DataMember]
        public string DEPARTMENT { get; set; }
        [DataMember]
        public string MASTER_USER_YN { get; set; }
        [DataMember]
        public string SALES_MANAGER_YN { get; set; }
        [DataMember]
        public string SALES_EXEC_YN { get; set; }
        [DataMember]
        public string STOCK_CONTROLLER_YN { get; set; }
        [DataMember]
        public Nullable<int> REPORTS_TO_ID { get; set; }
        [DataMember]
        public string SALES_EXEC_CODE { get; set; }
        [DataMember]
        public string REMINDERS_YN { get; set; }
        [DataMember]
        public string BRAND { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LAST_LOGIN { get; set; }
        [DataMember]
        public Nullable<int> REGION_ID { get; set; }
        [DataMember]
        public string VERSION { get; set; }
        [DataMember]
        public string NOTES { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LAST_CHANGE { get; set; }
        [DataMember]
        public string LAST_CHANGE_BY { get; set; }
        [DataMember]
        public Nullable<int> TASKS_PER_DAY { get; set; }
        [DataMember]
        public Nullable<int> DB_TASKS_PER_DAY { get; set; }
        [DataMember]
        public string DELETED_YN { get; set; }
        [DataMember]
        public string DP_YN { get; set; }
        [DataMember]
        public string SUPER_USER_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LAST_TIME_LEAD_GIVEN { get; set; }
        [DataMember]
        public string GOTOWEBSITE { get; set; }
        [DataMember]
        public string EMPLOYEE_CODE { get; set; }
        [DataMember]
        public string WEBSITEURL { get; set; }
        [DataMember]
        public string PABX_WORKING_FOR_IDNO { get; set; }
        [DataMember]
        public string AUTOHUB_SALESMAN_ID { get; set; }
        [DataMember]
        public string CRM_COORDINATOR_YN { get; set; }
        [DataMember]
        public string CROSS_SELL_YN { get; set; }
        [DataMember]
        public string ROLE_CODE { get; set; }
        [DataMember]
        public string RULE_VALIDATION { get; set; }
        [DataMember]
        public string SALES_DEPARTMENT { get; set; }
        [DataMember]
        public string SAVE_ON_FINANCE_YN { get; set; }
        [DataMember]
        public string SERITI_PASSWORD { get; set; }
        [DataMember]
        public string SERITI_USER_NAME { get; set; }
        [DataMember]
        public string USER_NAME { get; set; }
        [DataMember]
        public string ACTIVE_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> AUTOHUB_EXPORT_DATE { get; set; }
        [DataMember]
        public Nullable<int> IdTitle { get; set; }
        [DataMember]
        public string ExchangePassword { get; set; }
        [DataMember]
        public int DEALERDEALER_CODE { get; set; }
        [DataMember]
        public string DEALERDEALER_NAME { get; set; }
        [DataMember]
        public string DealersOnlineUsername { get; set; }
        [DataMember]
        public string DealersOnlinePassword { get; set; }
        [DataMember]
        public string UseAsLeadEscalation1_YN { get; set; }
        [DataMember]
        public string UseAsLeadEscalation2_YN { get; set; }
        [DataMember]
        public string UseAsLeadEscalation3_YN { get; set; }
        [DataMember]
        public string UseAsLeadEscalation4_YN { get; set; }
        [DataMember]
        public string UseDefaultNewVehicleLeads { get; set; }
        [DataMember]
        public string UseDefaultMasterCarPreOwnedVehicleLeads { get; set; }
        [DataMember]
        public string UserPasswordUpdated { get; set; }
        [DataMember]
        public string HD_ID { get; set; }
        [DataMember]
        public string FullNameWithUserID
        {
            get
            {
                var cultureInfo = Thread.CurrentThread.CurrentCulture;
                var textInfo = cultureInfo.TextInfo;
                //todo: ergh not my best work. Dont judge 
                var fname = FIRST_NAME ?? string.Empty;
                var lname = LAST_NAME ?? string.Empty;
                var userID = USER_ID ?? string.Empty;
                return textInfo.ToTitleCase(fname.ToLower()) + " " + textInfo.ToTitleCase(lname.ToLower()) + " (" + textInfo.ToTitleCase(userID.ToLower()) + ")";
            }
            protected set { }
        }
        [DataMember]
        public string FullName
        {
            get
            {
                var cultureInfo = Thread.CurrentThread.CurrentCulture;
                var textInfo = cultureInfo.TextInfo;
                //todo: ergh not my best work. Dont judge 
                var fname = FIRST_NAME ?? string.Empty;
                var lname = LAST_NAME ?? string.Empty;               
                return textInfo.ToTitleCase(fname.ToLower()) + " " + textInfo.ToTitleCase(lname.ToLower());
            }
            protected set { }
        }
    }

    public static class UserDtoMapper
    {
        public static UserDto MapToDto(USER model)
        {
            using (var dealerRepo = new Repository<DEALER>())
            {
                return new UserDto
                {
                    ID = model.ID,
                    DEALER_ID = model.DEALER_ID,
                    USER_ID = model.USER_ID,
                    TITLE = model.TITLE,
                    FIRST_NAME = model.FIRST_NAME,
                    LAST_NAME = model.LAST_NAME,
                    PASSWORD = model.PASSWORD,
                    CELLPHONE = model.CELLPHONE,
                    EMAIL_ADDRESS = model.EMAIL_ADDRESS,
                    IDNUMBER = model.IDNUMBER,
                    TELH_CODE = model.TELH_CODE,
                    TELH_NUMBER = model.TELH_NUMBER,
                    TELWD_CODE = model.TELWD_CODE,
                    TELWD_NUMBER = model.TELWD_NUMBER,
                    FAX_CODE = model.FAX_CODE,
                    FAX_NUMBER = model.FAX_NUMBER,
                    DATE_OF_BIRTH = model.DATE_OF_BIRTH,
                    DATE_OF_EMPLOYMENT = model.DATE_OF_EMPLOYMENT,
                    DEPARTMENT = model.DEPARTMENT,
                    MASTER_USER_YN = model.MASTER_USER_YN,
                    SALES_MANAGER_YN = model.SALES_MANAGER_YN,
                    SALES_EXEC_YN = model.SALES_EXEC_YN,
                    STOCK_CONTROLLER_YN = model.STOCK_CONTROLLER_YN,
                    REPORTS_TO_ID = model.REPORTS_TO_ID,
                    SALES_EXEC_CODE = model.SALES_EXEC_CODE,
                    REMINDERS_YN = model.REMINDERS_YN,
                    BRAND = model.BRAND,
                    LAST_LOGIN = model.LAST_LOGIN,
                    REGION_ID = model.REGION_ID,
                    VERSION = model.VERSION,
                    NOTES = model.NOTES,
                    LAST_CHANGE = model.LAST_CHANGE,
                    LAST_CHANGE_BY = model.LAST_CHANGE_BY,
                    TASKS_PER_DAY = model.TASKS_PER_DAY,
                    DB_TASKS_PER_DAY = model.DB_TASKS_PER_DAY,
                    DELETED_YN = model.DELETED_YN,
                    DP_YN = model.DP_YN,
                    SUPER_USER_YN = model.SUPER_USER_YN,
                    LAST_TIME_LEAD_GIVEN = model.LAST_TIME_LEAD_GIVEN,
                    GOTOWEBSITE = model.GOTOWEBSITE,
                    EMPLOYEE_CODE = model.EMPLOYEE_CODE,
                    WEBSITEURL = model.WEBSITEURL,
                    PABX_WORKING_FOR_IDNO = model.PABX_WORKING_FOR_IDNO,
                    AUTOHUB_SALESMAN_ID = model.AUTOHUB_SALESMAN_ID,
                    CRM_COORDINATOR_YN = model.CRM_COORDINATOR_YN,
                    CROSS_SELL_YN = model.CROSS_SELL_YN,
                    ROLE_CODE = model.ROLE_CODE,
                    RULE_VALIDATION = model.RULE_VALIDATION,
                    SALES_DEPARTMENT = model.SALES_DEPARTMENT,
                    SAVE_ON_FINANCE_YN = model.SAVE_ON_FINANCE_YN,
                    SERITI_PASSWORD = model.SERITI_PASSWORD,
                    SERITI_USER_NAME = model.SERITI_USER_NAME,
                    USER_NAME = model.USER_NAME,
                    ACTIVE_YN = model.ACTIVE_YN,
                    AUTOHUB_EXPORT_DATE = model.AUTOHUB_EXPORT_DATE,
                    IdTitle = model.IdTitle,
                    ExchangePassword = model.ExchangePassword,
                    //DEALERDEALER_CODE = dealerRepo.Get(model.DEALER_ID)?.DEALER_CODE ?? default(int),
                    //DEALERDEALER_NAME = dealerRepo.Get(model.DEALER_ID)?.DEALER_NAME ?? "",
                    DealersOnlineUsername = model.DealersOnlineUsername,
                    DealersOnlinePassword = model.DealersOnlinePassword,
                    UseAsLeadEscalation1_YN = model.UseAsLeadEscalation1_YN,
                    UseAsLeadEscalation2_YN = model.UseAsLeadEscalation2_YN,
                    UseAsLeadEscalation3_YN = model.UseAsLeadEscalation3_YN,
                    UseAsLeadEscalation4_YN = model.UseAsLeadEscalation4_YN,
                    UseDefaultNewVehicleLeads = model.UseDefaultNewVehicleLeads,
                    UseDefaultMasterCarPreOwnedVehicleLeads = model.UseDefaultMasterCarPreOwnedVehicleLeads,
                    HD_ID = model.HD_ID
                };
            }
        }
      

        public static USER MapToModel(UserDto dto)
        {
            return new USER
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                USER_ID = dto.USER_ID,
                TITLE = dto.TITLE,
                FIRST_NAME = dto.FIRST_NAME,
                LAST_NAME = dto.LAST_NAME,
                PASSWORD = dto.PASSWORD,
                CELLPHONE = dto.CELLPHONE,
                EMAIL_ADDRESS = dto.EMAIL_ADDRESS,
                IDNUMBER = dto.IDNUMBER,
                TELH_CODE = dto.TELH_CODE,
                TELH_NUMBER = dto.TELH_NUMBER,
                TELWD_CODE = dto.TELWD_CODE,
                TELWD_NUMBER = dto.TELWD_NUMBER,
                FAX_CODE = dto.FAX_CODE,
                FAX_NUMBER = dto.FAX_NUMBER,
                DATE_OF_BIRTH = dto.DATE_OF_BIRTH,
                DATE_OF_EMPLOYMENT = dto.DATE_OF_EMPLOYMENT,
                DEPARTMENT = dto.DEPARTMENT,
                MASTER_USER_YN = dto.MASTER_USER_YN,
                SALES_MANAGER_YN = dto.SALES_MANAGER_YN,
                SALES_EXEC_YN = dto.SALES_EXEC_YN,
                STOCK_CONTROLLER_YN = dto.STOCK_CONTROLLER_YN,
                REPORTS_TO_ID = dto.REPORTS_TO_ID,
                SALES_EXEC_CODE = dto.SALES_EXEC_CODE,
                REMINDERS_YN = dto.REMINDERS_YN,
                BRAND = dto.BRAND,
                LAST_LOGIN = dto.LAST_LOGIN,
                REGION_ID = dto.REGION_ID,
                VERSION = dto.VERSION,
                NOTES = dto.NOTES,
                LAST_CHANGE = dto.LAST_CHANGE,
                LAST_CHANGE_BY = dto.LAST_CHANGE_BY,
                TASKS_PER_DAY = dto.TASKS_PER_DAY,
                DB_TASKS_PER_DAY = dto.DB_TASKS_PER_DAY,
                DELETED_YN = dto.DELETED_YN,
                DP_YN = dto.DP_YN,
                SUPER_USER_YN = dto.SUPER_USER_YN,
                LAST_TIME_LEAD_GIVEN = dto.LAST_TIME_LEAD_GIVEN,
                GOTOWEBSITE = dto.GOTOWEBSITE,
                EMPLOYEE_CODE = dto.EMPLOYEE_CODE,
                WEBSITEURL = dto.WEBSITEURL,
                PABX_WORKING_FOR_IDNO = dto.PABX_WORKING_FOR_IDNO,
                AUTOHUB_SALESMAN_ID = dto.AUTOHUB_SALESMAN_ID,
                CRM_COORDINATOR_YN = dto.CRM_COORDINATOR_YN,
                CROSS_SELL_YN = dto.CROSS_SELL_YN,
                ROLE_CODE = dto.ROLE_CODE,
                RULE_VALIDATION = dto.RULE_VALIDATION,
                SALES_DEPARTMENT = dto.SALES_DEPARTMENT,
                SAVE_ON_FINANCE_YN = dto.SAVE_ON_FINANCE_YN,
                SERITI_PASSWORD = dto.SERITI_PASSWORD,
                SERITI_USER_NAME = dto.SERITI_USER_NAME,
                USER_NAME = dto.USER_NAME,
                ACTIVE_YN = dto.ACTIVE_YN,
                AUTOHUB_EXPORT_DATE = dto.AUTOHUB_EXPORT_DATE,
                IdTitle = dto.IdTitle,
                ExchangePassword = dto.ExchangePassword,
                DealersOnlineUsername = dto.DealersOnlineUsername,
                DealersOnlinePassword = dto.DealersOnlinePassword,
                UseAsLeadEscalation1_YN = dto.UseAsLeadEscalation1_YN,
                UseAsLeadEscalation2_YN = dto.UseAsLeadEscalation2_YN,
                UseAsLeadEscalation3_YN = dto.UseAsLeadEscalation3_YN,
                UseAsLeadEscalation4_YN = dto.UseAsLeadEscalation4_YN,
                UseDefaultNewVehicleLeads = dto.UseDefaultNewVehicleLeads,
                UseDefaultMasterCarPreOwnedVehicleLeads = dto.UseDefaultMasterCarPreOwnedVehicleLeads,
                HD_ID = dto.HD_ID
            };
        }
    }

    #region(Custom Classes)

    #region(Responses)
    public class UserResponse : ResponseBase
    {
        [DataMember]
        public int SWP_ID { get; set; }
        [DataMember]
        public string DEALER_CODE { get; set; }
        [DataMember]
        public string DEALER_NAME { get; set; }
        [DataMember]
        public string USER_ID { get; set; }
        [DataMember]
        public TitleEnums TITLE { get; set; }
        [DataMember]
        public string FIRST_NAME { get; set; }
        [DataMember]
        public string LAST_NAME { get; set; }
        [DataMember]
        public string CELLPHONE { get; set; }
        [DataMember]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        public string IDNUMBER { get; set; }
        [DataMember]
        public string ACTIVE_YN { get; set; }
        [DataMember]
        public UserDepartment Department { get; set; }
        [DataMember]
        public UserRoles UserRole { get; set; }


    }

    public class HashDashUserResponse : ResponseBase
    {
        [DataMember]
        public int SWP_ID { get; set; }
        
        [DataMember]
        public string DEALER_CODE { get; set; }
        [DataMember]
        public string DEALER_NAME { get; set; }
        [DataMember]
        public string USER_ID { get; set; }
        [DataMember]
        public TitleEnums TITLE { get; set; }
        [DataMember]
        public string FIRST_NAME { get; set; }
        [DataMember]
        public string LAST_NAME { get; set; }
        [DataMember]
        public string CELLPHONE { get; set; }
        [DataMember]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        public string IDNUMBER { get; set; }
        [DataMember]
        public string ACTIVE_YN { get; set; }
        [DataMember]
        public UserDepartment Department { get; set; }
        [DataMember]
        public UserRoles UserRole { get; set; }
        [DataMember]
        public string HD_User_ID { get; set; }


    }

    #endregion
    #region(Requests)
    public class UserRequest
    {
        [DataMember]
        [JsonRequired]
        public int SWP_DealerCode { get; set; }
        [DataMember]
        [JsonRequired]
        public string SWP_USER_ID { get; set; }
    }
    public class HashDashUserRequest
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
        public string SWP_USER_ID { get; set; }
        [DataMember]
        [JsonRequired]
        public string HashDash_USER_ID { get; set; }
    }

    #endregion





    #region (Custom)

    public class HashDashUserDto 
    {

        [DataMember]
        [JsonIgnore]
        public int ID { get; set; }
        [DataMember]
        [JsonRequired]
        public string USER_ID { get; set; }
        [DataMember]
        [JsonRequired]
        public int Dealer_Code { get; set; }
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
        public string CELLPHONE { get; set; }
        [DataMember]
        public string EMAIL_ADDRESS { get; set; }
        [DataMember]
        [JsonRequired]
        public string IDNUMBER { get; set; }
        [DataMember]
        [JsonRequired]
        public UserRoles UserRole { get; set; }
        [DataMember]
        [JsonRequired]
        public string HD_User_ID { get; set; }
        [DataMember]
        [JsonRequired]
        public UserDepartment Department { get; set; }

    }
    #endregion
    #endregion

}
