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
    [DataContract(Namespace = "SWP_API.Models", Name = "DealerDto")]

    [KnownType(typeof(DealerDto))]
    public class DealerDto
    {

        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public int DEALER_CODE { get; set; }
        [DataMember]
        public string DEALER_NAME { get; set; }
        [DataMember]
        public string COMP_REGISTRATION { get; set; }
        [DataMember]
        public string TYPE { get; set; }
        [DataMember]
        public string VAT_REG { get; set; }
        [DataMember]
        public string TEL1_CODE { get; set; }
        [DataMember]
        public string TEL1_NUMBER { get; set; }
        [DataMember]
        public string TEL2_CODE { get; set; }
        [DataMember]
        public string TEL2_NUMBER { get; set; }
        [DataMember]
        public string FAX_CODE { get; set; }
        [DataMember]
        public string FAX_NUMBER { get; set; }
        [DataMember]
        public string EMAIL { get; set; }
        [DataMember]
        public string PHYS_ADDRESS_LINE_1 { get; set; }
        [DataMember]
        public string PHYS_ADDRESS_LINE_2 { get; set; }
        [DataMember]
        public string PHYS_ADDRESS_LINE_3 { get; set; }
        [DataMember]
        public string PHYS_CITY { get; set; }
        [DataMember]
        public string PHYS_PROVINCE { get; set; }
        [DataMember]
        public string PHYS_CODE { get; set; }
        [DataMember]
        public string POST_ADDRESS_LINE_1 { get; set; }
        [DataMember]
        public string POST_ADDRESS_LINE_2 { get; set; }
        [DataMember]
        public string POST_ADDRESS_LINE_3 { get; set; }
        [DataMember]
        public string POST_CITY { get; set; }
        [DataMember]
        public string POST_PROVINCE { get; set; }
        [DataMember]
        public string POST_CODE { get; set; }
        [DataMember]
        public Nullable<int> PARENT_ID { get; set; }
        [DataMember]
        public Nullable<int> REGION_ID { get; set; }
        [DataMember]
        public string REMINDERS_YN { get; set; }
        [DataMember]
        public string MUST_UPGRADE_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> UPGRADE_FROM_WHEN { get; set; }
        [DataMember]
        public string PACKS_ACTIVE_YN { get; set; }
        [DataMember]
        public string WORKING_DAYS { get; set; }
        [DataMember]
        public string DMS_INTEGR8_YN { get; set; }
        [DataMember]
        public string DMS_MODULEDLL { get; set; }
        [DataMember]
        public string CURRENCY_SYMBOL { get; set; }
        [DataMember]
        public string CURRENCY_POSITION { get; set; }
        [DataMember]
        public string GET_ACCESSORIES_STATUS { get; set; }
        [DataMember]
        public string DEBUG { get; set; }
        [DataMember]
        public string DEALER_BANNER_PATH { get; set; }
        [DataMember]
        public string FINANCE_MODULE { get; set; }
        [DataMember]
        public string FINANCE_XSD { get; set; }
        [DataMember]
        public Nullable<double> EXCHANGE_RATE { get; set; }
        [DataMember]
        public Nullable<double> LOCAL_TAX_RATE { get; set; }
        [DataMember]
        public string LOCAL_TAX_TYPE { get; set; }
        [DataMember]
        public string LOCAL_PROCESS_INDICATOR { get; set; }
        [DataMember]
        public string CHG_XRATE_ON_DEAL { get; set; }
        [DataMember]
        public string GOV_PRICE_YN { get; set; }
        [DataMember]
        public string FLEET_PRICE_YN { get; set; }
        [DataMember]
        public string COMMERCIAL_YN { get; set; }
        [DataMember]
        public string PNA_Enabled_YN { get; set; }
        [DataMember]
        public string FSP_NO { get; set; }
        [DataMember]
        public Nullable<int> PABX_ID { get; set; }
        [DataMember]
        public string SHOW_ZERO_COST_YN { get; set; }
        [DataMember]
        public Nullable<int> DFA_SOURCE { get; set; }
        [DataMember]
        public string ALLOW_SERIES { get; set; }
        [DataMember]
        public string BRAND { get; set; }
        [DataMember]
        public Nullable<int> AlarmType { get; set; }
        [DataMember]
        public string ALLOW_DELETE_TASK_YN { get; set; }
        [DataMember]
        public Nullable<int> ALLOW_SHARING { get; set; }
        [DataMember]
        public Nullable<double> ALTERNATIVE_EXCHANGE_RATE { get; set; }
        [DataMember]
        public Nullable<int> DEALER_AGE { get; set; }
        [DataMember]
        public string DEALER_WEEKEND { get; set; }
        [DataMember]
        public string DEF_CELL_CODE { get; set; }
        [DataMember]
        public string FORCE_EMAIL_TO_STOCK_CNTLR_YN { get; set; }
        [DataMember]
        public string FORCE_TRADEIN_BEFORE_DLV_YN { get; set; }
        [DataMember]
        public Nullable<decimal> MAX_DISCOUNT { get; set; }
        [DataMember]
        public string PLAN_TASK_ON_SAT_YN { get; set; }
        [DataMember]
        public string PLAN_TASK_ON_SUN_YN { get; set; }
        [DataMember]
        public string PROMPT_DEALER_AGE { get; set; }
        [DataMember]
        public string SEND_FS_AFTER_PRINT_OTP_YN { get; set; }
        [DataMember]
        public string SEND_FS_AFTER_PRINT_PROP_YN { get; set; }
        [DataMember]
        public string SEND_FS_AFTER_PRINT_RTP_YN { get; set; }
        [DataMember]
        public string SEND_FS_AFTER_SIGN_OTP_YN { get; set; }
        [DataMember]
        public string SEND_FS_AFTER_SIGN_RTP_YN { get; set; }
        [DataMember]
        public string SHOW_FULL_VIN_YN { get; set; }
        [DataMember]
        public string SHOW_MONTHLY_INSTALLMENTS_YN { get; set; }
        [DataMember]
        public string SHOW_OTP_PRINT { get; set; }
        [DataMember]
        public string SMS_ACTIVE { get; set; }
        [DataMember]
        public string SUBSCRIBER_NAME { get; set; }
        [DataMember]
        public Nullable<decimal> DefaultAdminFee { get; set; }
        [DataMember]
        public Nullable<decimal> DefaultOnTheRoadFee { get; set; }
        [DataMember]
        public Nullable<decimal> DefaultLicenseAndRegFee { get; set; }
        [DataMember]
        public Nullable<decimal> DefaultPdiServiceFee { get; set; }

        [DataMember]
        public string DEALER_LICENSE_EXPIRY { get; set; }
        [DataMember]
        public byte[] DEALER_LOGO { get; set; }

        [DataMember]
        public Nullable<decimal> DefaultServiceProviderFee { get; set; }

        [DataMember]
        public string TimeZone { get; set; }

        [DataMember]
        public string TimeZoneId { get; set; }
    }

    public class DealerResponseObject
    {
        [DataMember]
        public int dealerID { get; set; }
        [DataMember]
        public string dealerName { get; set; }
        [DataMember]
        public string PHYS_CITY { get; set; }
        [DataMember]
        public string PHYS_PROVINCE { get; set; }
        [DataMember]
        public int dealerCode { get; set; }
        [DataMember]
        public string TEL1_CODE { get; set; }
        [DataMember]
        public string TEL1_NUMBER { get; set; }
        [DataMember]
        public string BRAND { get; set; }
    }

    public class Dealerbandmodel
    {
      public DealerResponseObject dealer { get; set; }
      public List<VehicleBrand> vehicleDetail { get; set; }

    }

    public class DealerResponse
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public List<DealerResponseObject> Dealer { get; set; }
        [DataMember]
        public string Status { get; set; }

    }   

    public static class DealerDtoMapper
    {
        public static DEALER MapToModel(DealerDto dto)
        {
            return new DEALER
            {
                DEALER_ID = dto.DEALER_ID,
                DEALER_CODE = dto.DEALER_CODE,
                DEALER_NAME = dto.DEALER_NAME,
                COMP_REGISTRATION = dto.COMP_REGISTRATION,
                TYPE = dto.TYPE,
                VAT_REG = dto.VAT_REG,
                TEL1_CODE = dto.TEL1_CODE,
                TEL1_NUMBER = dto.TEL1_NUMBER,
                TEL2_CODE = dto.TEL2_CODE,
                TEL2_NUMBER = dto.TEL2_NUMBER,
                FAX_CODE = dto.FAX_CODE,
                FAX_NUMBER = dto.FAX_NUMBER,
                EMAIL = dto.EMAIL,
                PHYS_ADDRESS_LINE_1 = dto.PHYS_ADDRESS_LINE_1,
                PHYS_ADDRESS_LINE_2 = dto.PHYS_ADDRESS_LINE_2,
                PHYS_ADDRESS_LINE_3 = dto.PHYS_ADDRESS_LINE_3,
                PHYS_CITY = dto.PHYS_CITY,
                PHYS_PROVINCE = dto.PHYS_PROVINCE,
                PHYS_CODE = dto.PHYS_CODE,
                POST_ADDRESS_LINE_1 = dto.POST_ADDRESS_LINE_1,
                POST_ADDRESS_LINE_2 = dto.POST_ADDRESS_LINE_2,
                POST_ADDRESS_LINE_3 = dto.POST_ADDRESS_LINE_3,
                POST_CITY = dto.POST_CITY,
                POST_PROVINCE = dto.POST_PROVINCE,
                POST_CODE = dto.POST_CODE,
                PARENT_ID = dto.PARENT_ID,
                REGION_ID = dto.REGION_ID,
                REMINDERS_YN = dto.REMINDERS_YN,
                MUST_UPGRADE_YN = dto.MUST_UPGRADE_YN,
                UPGRADE_FROM_WHEN = dto.UPGRADE_FROM_WHEN,
                PACKS_ACTIVE_YN = dto.PACKS_ACTIVE_YN,
                WORKING_DAYS = dto.WORKING_DAYS,
                DMS_INTEGR8_YN = dto.DMS_INTEGR8_YN,
                DMS_MODULEDLL = dto.DMS_MODULEDLL,
                CURRENCY_SYMBOL = dto.CURRENCY_SYMBOL,
                CURRENCY_POSITION = dto.CURRENCY_POSITION,
                GET_ACCESSORIES_STATUS = dto.GET_ACCESSORIES_STATUS,
                DEBUG = dto.DEBUG,
                DEALER_BANNER_PATH = dto.DEALER_BANNER_PATH,
                FINANCE_MODULE = dto.FINANCE_MODULE,
                FINANCE_XSD = dto.FINANCE_XSD,
                EXCHANGE_RATE = dto.EXCHANGE_RATE,
                LOCAL_TAX_RATE = dto.LOCAL_TAX_RATE,
                LOCAL_TAX_TYPE = dto.LOCAL_TAX_TYPE,
                LOCAL_PROCESS_INDICATOR = dto.LOCAL_PROCESS_INDICATOR,
                CHG_XRATE_ON_DEAL = dto.CHG_XRATE_ON_DEAL,
                GOV_PRICE_YN = dto.GOV_PRICE_YN,
                FLEET_PRICE_YN = dto.FLEET_PRICE_YN,
                COMMERCIAL_YN = dto.COMMERCIAL_YN,
                PNA_Enabled_YN = dto.PNA_Enabled_YN,
                FSP_NO = dto.FSP_NO,
                PABX_ID = dto.PABX_ID,
                SHOW_ZERO_COST_YN = dto.SHOW_ZERO_COST_YN,
                DFA_SOURCE = dto.DFA_SOURCE,
                ALLOW_SERIES = dto.ALLOW_SERIES,
                BRAND = dto.BRAND,
                AlarmType = dto.AlarmType,
                ALLOW_DELETE_TASK_YN = dto.ALLOW_DELETE_TASK_YN,
                ALLOW_SHARING = dto.ALLOW_SHARING,
                ALTERNATIVE_EXCHANGE_RATE = dto.ALTERNATIVE_EXCHANGE_RATE,
                DEALER_AGE = dto.DEALER_AGE,
                DEALER_WEEKEND = dto.DEALER_WEEKEND,
                DEF_CELL_CODE = dto.DEF_CELL_CODE,
                FORCE_EMAIL_TO_STOCK_CNTLR_YN = dto.FORCE_EMAIL_TO_STOCK_CNTLR_YN,
                FORCE_TRADEIN_BEFORE_DLV_YN = dto.FORCE_TRADEIN_BEFORE_DLV_YN,
                MAX_DISCOUNT = dto.MAX_DISCOUNT,
                PLAN_TASK_ON_SAT_YN = dto.PLAN_TASK_ON_SAT_YN,
                PLAN_TASK_ON_SUN_YN = dto.PLAN_TASK_ON_SUN_YN,
                PROMPT_DEALER_AGE = dto.PROMPT_DEALER_AGE,
                SEND_FS_AFTER_PRINT_OTP_YN = dto.SEND_FS_AFTER_PRINT_OTP_YN,
                SEND_FS_AFTER_PRINT_PROP_YN = dto.SEND_FS_AFTER_PRINT_PROP_YN,
                SEND_FS_AFTER_PRINT_RTP_YN = dto.SEND_FS_AFTER_PRINT_RTP_YN,
                SEND_FS_AFTER_SIGN_OTP_YN = dto.SEND_FS_AFTER_SIGN_OTP_YN,
                SEND_FS_AFTER_SIGN_RTP_YN = dto.SEND_FS_AFTER_SIGN_RTP_YN,
                SHOW_FULL_VIN_YN = dto.SHOW_FULL_VIN_YN,
                SHOW_MONTHLY_INSTALLMENTS_YN = dto.SHOW_MONTHLY_INSTALLMENTS_YN,
                SHOW_OTP_PRINT = dto.SHOW_OTP_PRINT,
                SMS_ACTIVE = dto.SMS_ACTIVE,
                SUBSCRIBER_NAME = dto.SUBSCRIBER_NAME,
                DefaultAdminFee = dto.DefaultAdminFee,
                DefaultOnTheRoadFee = dto.DefaultOnTheRoadFee,
                DefaultLicenseAndRegFee = dto.DefaultLicenseAndRegFee,
                DefaultPdiServiceFee = dto.DefaultPdiServiceFee,
                DEALER_LICENSE_EXPIRY = dto.DEALER_LICENSE_EXPIRY,
                DEALER_LOGO = dto.DEALER_LOGO,
                DefaultServiceProviderFee = dto.DefaultServiceProviderFee,
                TimeZone = dto.TimeZone,
                TimeZoneId = dto.TimeZoneId
            };
        }

        public static DealerDto MapToDto(DEALER model)
        {
            return new DealerDto
            {
                DEALER_ID = model.DEALER_ID,
                DEALER_CODE = model.DEALER_CODE,
                DEALER_NAME = model.DEALER_NAME,
                COMP_REGISTRATION = model.COMP_REGISTRATION,
                TYPE = model.TYPE,
                VAT_REG = model.VAT_REG,
                TEL1_CODE = model.TEL1_CODE,
                TEL1_NUMBER = model.TEL1_NUMBER,
                TEL2_CODE = model.TEL2_CODE,
                TEL2_NUMBER = model.TEL2_NUMBER,
                FAX_CODE = model.FAX_CODE,
                FAX_NUMBER = model.FAX_NUMBER,
                EMAIL = model.EMAIL,
                PHYS_ADDRESS_LINE_1 = model.PHYS_ADDRESS_LINE_1,
                PHYS_ADDRESS_LINE_2 = model.PHYS_ADDRESS_LINE_2,
                PHYS_ADDRESS_LINE_3 = model.PHYS_ADDRESS_LINE_3,
                PHYS_CITY = model.PHYS_CITY,
                PHYS_PROVINCE = model.PHYS_PROVINCE,
                PHYS_CODE = model.PHYS_CODE,
                POST_ADDRESS_LINE_1 = model.POST_ADDRESS_LINE_1,
                POST_ADDRESS_LINE_2 = model.POST_ADDRESS_LINE_2,
                POST_ADDRESS_LINE_3 = model.POST_ADDRESS_LINE_3,
                POST_CITY = model.POST_CITY,
                POST_PROVINCE = model.POST_PROVINCE,
                POST_CODE = model.POST_CODE,
                PARENT_ID = model.PARENT_ID,
                REGION_ID = model.REGION_ID,
                REMINDERS_YN = model.REMINDERS_YN,
                MUST_UPGRADE_YN = model.MUST_UPGRADE_YN,
                UPGRADE_FROM_WHEN = model.UPGRADE_FROM_WHEN,
                PACKS_ACTIVE_YN = model.PACKS_ACTIVE_YN,
                WORKING_DAYS = model.WORKING_DAYS,
                DMS_INTEGR8_YN = model.DMS_INTEGR8_YN,
                DMS_MODULEDLL = model.DMS_MODULEDLL,
                CURRENCY_SYMBOL = model.CURRENCY_SYMBOL,
                CURRENCY_POSITION = model.CURRENCY_POSITION,
                GET_ACCESSORIES_STATUS = model.GET_ACCESSORIES_STATUS,
                DEBUG = model.DEBUG,
                DEALER_BANNER_PATH = model.DEALER_BANNER_PATH,
                FINANCE_MODULE = model.FINANCE_MODULE,
                FINANCE_XSD = model.FINANCE_XSD,
                EXCHANGE_RATE = model.EXCHANGE_RATE,
                LOCAL_TAX_RATE = model.LOCAL_TAX_RATE,
                LOCAL_TAX_TYPE = model.LOCAL_TAX_TYPE,
                LOCAL_PROCESS_INDICATOR = model.LOCAL_PROCESS_INDICATOR,
                CHG_XRATE_ON_DEAL = model.CHG_XRATE_ON_DEAL,
                GOV_PRICE_YN = model.GOV_PRICE_YN,
                FLEET_PRICE_YN = model.FLEET_PRICE_YN,
                COMMERCIAL_YN = model.COMMERCIAL_YN,
                PNA_Enabled_YN = model.PNA_Enabled_YN,
                FSP_NO = model.FSP_NO,
                PABX_ID = model.PABX_ID,
                SHOW_ZERO_COST_YN = model.SHOW_ZERO_COST_YN,
                DFA_SOURCE = model.DFA_SOURCE,
                ALLOW_SERIES = model.ALLOW_SERIES,
                BRAND = model.BRAND,
                AlarmType = model.AlarmType,
                ALLOW_DELETE_TASK_YN = model.ALLOW_DELETE_TASK_YN,
                ALLOW_SHARING = model.ALLOW_SHARING,
                ALTERNATIVE_EXCHANGE_RATE = model.ALTERNATIVE_EXCHANGE_RATE,
                DEALER_AGE = model.DEALER_AGE,
                DEALER_WEEKEND = model.DEALER_WEEKEND,
                DEF_CELL_CODE = model.DEF_CELL_CODE,
                FORCE_EMAIL_TO_STOCK_CNTLR_YN = model.FORCE_EMAIL_TO_STOCK_CNTLR_YN,
                FORCE_TRADEIN_BEFORE_DLV_YN = model.FORCE_TRADEIN_BEFORE_DLV_YN,
                MAX_DISCOUNT = model.MAX_DISCOUNT,
                PLAN_TASK_ON_SAT_YN = model.PLAN_TASK_ON_SAT_YN,
                PLAN_TASK_ON_SUN_YN = model.PLAN_TASK_ON_SUN_YN,
                PROMPT_DEALER_AGE = model.PROMPT_DEALER_AGE,
                SEND_FS_AFTER_PRINT_OTP_YN = model.SEND_FS_AFTER_PRINT_OTP_YN,
                SEND_FS_AFTER_PRINT_PROP_YN = model.SEND_FS_AFTER_PRINT_PROP_YN,
                SEND_FS_AFTER_PRINT_RTP_YN = model.SEND_FS_AFTER_PRINT_RTP_YN,
                SEND_FS_AFTER_SIGN_OTP_YN = model.SEND_FS_AFTER_SIGN_OTP_YN,
                SEND_FS_AFTER_SIGN_RTP_YN = model.SEND_FS_AFTER_SIGN_RTP_YN,
                SHOW_FULL_VIN_YN = model.SHOW_FULL_VIN_YN,
                SHOW_MONTHLY_INSTALLMENTS_YN = model.SHOW_MONTHLY_INSTALLMENTS_YN,
                SHOW_OTP_PRINT = model.SHOW_OTP_PRINT,
                SMS_ACTIVE = model.SMS_ACTIVE,
                SUBSCRIBER_NAME = model.SUBSCRIBER_NAME,
                DefaultAdminFee = model.DefaultAdminFee,
                DefaultOnTheRoadFee = model.DefaultOnTheRoadFee,
                DefaultLicenseAndRegFee = model.DefaultLicenseAndRegFee,
                DefaultPdiServiceFee = model.DefaultPdiServiceFee,
                DEALER_LICENSE_EXPIRY = model.DEALER_LICENSE_EXPIRY,
                DEALER_LOGO = model.DEALER_LOGO,
                DefaultServiceProviderFee = model.DefaultServiceProviderFee,
                TimeZone = model.TimeZone,
                TimeZoneId = model.TimeZoneId
            };
        }
    }
    


    #region (Custom)

    public class HashDashDealerDto
    {
        [DataMember]
        [JsonIgnore]
        public int dealerID { get; set; }
        [DataMember]
        [JsonIgnore]
        public string dealerName { get; set; }
        [DataMember]
        [JsonRequired]
        public int? dealerCode { get; set; }
    }
    #endregion

}
