using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using SWP_API.DAL;
using SWP_API.Shared.Handlers;
using Newtonsoft.Json;
using SWP_API.Shared.Enums;

namespace SWP_API.Models
{

    [Serializable]
    [DataContract(Namespace = "MotovateOnTheMove.Models.Dto", Name = "QuoteDto")]
    [KnownType(typeof(QuoteDto))]
    public class QuoteDto
    {

        ////BCC/ BEGIN CUSTOM CODE SECTION 
        [DataMember]
        public string FullName
        {
            get { return $@"{CONTACTTitle1Abbreviation} {CONTACTFIRST_NAME} {CONTACTLAST_NAME}"; }
            protected set { }
        }
        ////ECC/ END CUSTOM CODE SECTION 
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public int QUOTE_NO { get; set; }
        [DataMember]
        public int CONTACT_NO { get; set; }
        [DataMember]
        public Nullable<int> COMPANY_NO { get; set; }
        [DataMember]
        public string REG_IN_COMPANYNAME_YN { get; set; }
        [DataMember]
        public System.DateTime VALID_UNTIL { get; set; }
        [DataMember]
        public System.DateTime DATE_CREATED { get; set; }
        [DataMember]
        public string CREATED_BY { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_UPDATED { get; set; }
        [DataMember]
        public string UPDATED_BY { get; set; }
        [DataMember]
        public int DEAL_NUMBER { get; set; }
        [DataMember]
        public System.DateTime PRICE_DATE { get; set; }
        [DataMember]
        public int PRICE_CATEGORY_ID { get; set; }
        [DataMember]
        public int ORDER_TYPE_ID { get; set; }
        [DataMember]
        public string BRAND { get; set; }
        [DataMember]
        public string SERIES_CODE { get; set; }
        [DataMember]
        public string SERIES_DESC { get; set; }
        [DataMember]
        public string BODY_CODE { get; set; }
        [DataMember]
        public string MODEL_CODE { get; set; }
        [DataMember]
        public string MODEL_DESC { get; set; }
        [DataMember]
        public string CHASSIS_NO { get; set; }
        [DataMember]
        public string VIN_NO { get; set; }
        [DataMember]
        public string ENGINE_NO { get; set; }
        [DataMember]
        public string STOCK_NO { get; set; }
        [DataMember]
        public string REG_NO { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_REG { get; set; }
        [DataMember]
        public int MODEL_YEAR { get; set; }
        [DataMember]
        public string MILEAGE { get; set; }
        [DataMember]
        public string CUSTOMER_ORDER_NUMBER { get; set; }
        [DataMember]
        public string OUR_ORDER_NUMBER { get; set; }
        [DataMember]
        public string MANUF_JOB_NO { get; set; }
        [DataMember]
        public string LAST_TRACK_POINT { get; set; }
        [DataMember]
        public string EXT_LAC_CODE { get; set; }
        [DataMember]
        public string EXT_LAC_DESC { get; set; }
        [DataMember]
        public string EXT_COLOUR_CODE { get; set; }
        [DataMember]
        public string EXT_COLOUR_DESC { get; set; }
        [DataMember]
        public string INT_TRIMTYPE_CODE { get; set; }
        [DataMember]
        public string INT_TRIMTYPE_DESC { get; set; }
        [DataMember]
        public string INT_TRIM_CODE { get; set; }
        [DataMember]
        public string INT_TRIM_DESC { get; set; }
        [DataMember]
        public string EXT_PICNAME { get; set; }
        [DataMember]
        public string INT_PICNAME { get; set; }
        [DataMember]
        public string PACKAGE_CODE { get; set; }
        [DataMember]
        public string PACKAGE_DESC { get; set; }
        [DataMember]
        public decimal VEHICLE_PRICE { get; set; }
        [DataMember]
        public decimal EXT_COLOUR_PRICE { get; set; }
        [DataMember]
        public decimal INT_TRIM_PRICE { get; set; }
        [DataMember]
        public decimal PACKAGE_PRICE { get; set; }
        [DataMember]
        public decimal SUNDRIES { get; set; }
        [DataMember]
        public decimal LICENCE_AND_REG_FEE { get; set; }
        [DataMember]
        public decimal MANUF_FITTED_OPTIONS { get; set; }
        [DataMember]
        public decimal DEALER_ADDED_OPTIONS { get; set; }
        [DataMember]
        public decimal VAP_OPTIONS { get; set; }
        [DataMember]
        public decimal TOTAL_VEHICLE_COST { get; set; }
        [DataMember]
        public decimal DEPOSIT_PERC { get; set; }
        [DataMember]
        public decimal DISCOUNT_PERC { get; set; }
        [DataMember]
        public decimal RESIDUAL_PERC { get; set; }
        [DataMember]
        public decimal FUTURE_DEPOSIT_PERC { get; set; }
        [DataMember]
        public decimal DEPOSIT_AMOUNT { get; set; }
        [DataMember]
        public decimal DISCOUNT_AMOUNT { get; set; }
        [DataMember]
        public decimal RESIDUAL_AMOUNT { get; set; }
        [DataMember]
        public decimal FUTURE_DEPOSIT_AMOUNT { get; set; }
        [DataMember]
        public decimal EXTRA_CASH_DEPOSIT { get; set; }
        [DataMember]
        public decimal TRADEIN_EQUITY { get; set; }
        [DataMember]
        public Nullable<decimal> TOTAL_DEPOSIT { get; set; }
        [DataMember]
        public Nullable<decimal> BALANCE_PAYABLE { get; set; }
        [DataMember]
        public decimal TOTAL_VAT_AMOUNT { get; set; }
        [DataMember]
        public string PAY_IN_ADVANCE_YN { get; set; }
        [DataMember]
        public Nullable<decimal> INTEREST_RATE { get; set; }
        [DataMember]
        public Nullable<int> INSTALLMENT_MONTHS_1 { get; set; }
        [DataMember]
        public Nullable<decimal> INSTALLMENT_1 { get; set; }
        [DataMember]
        public Nullable<int> INSTALLMENT_MONTHS_2 { get; set; }
        [DataMember]
        public Nullable<decimal> INSTALLMENT_2 { get; set; }
        [DataMember]
        public Nullable<int> INSTALLMENT_MONTHS_3 { get; set; }
        [DataMember]
        public Nullable<decimal> INSTALLMENT_3 { get; set; }
        [DataMember]
        public string FINANCE_METHOD { get; set; }
        [DataMember]
        public string BANK_NAME { get; set; }
        [DataMember]
        public string BRANCH_NAME { get; set; }
        [DataMember]
        public string BRANCH_ADDRESS { get; set; }
        [DataMember]
        public string BRANCH_CONTACT_PERSON { get; set; }
        [DataMember]
        public string BRANCH_CONTACT_TELNO { get; set; }
        [DataMember]
        public string BRANCH_CONTACT_FAX { get; set; }
        [DataMember]
        public string DISC_AUTH_NEEDED_YN { get; set; }
        [DataMember]
        public string DISC_AUTH_CODE { get; set; }
        [DataMember]
        public string DISC_AUTH_GRANTED_YN { get; set; }
        [DataMember]
        public string DISC_AUTH_GRANTED_BY { get; set; }
        [DataMember]
        public string QUOTE_AUTH_NEEDED_YN { get; set; }
        [DataMember]
        public string QUOTE_AUTH_CODE { get; set; }
        [DataMember]
        public string QUOTE_AUTH_GRANTED_YN { get; set; }
        [DataMember]
        public string QUOTE_AUTH_GRANTED_BY { get; set; }
        [DataMember]
        public string OTP_AUTH_NEEDED_YN { get; set; }
        [DataMember]
        public string OTP_AUTH_CODE { get; set; }
        [DataMember]
        public string OTP_AUTH_GRANTED_YN { get; set; }
        [DataMember]
        public string OTP_AUTH_GRANTED_BY { get; set; }
        [DataMember]
        public string CHASSISNO_LOOKEDUP_YN { get; set; }
        [DataMember]
        public string STOCKNO_LOOKEDUP_YN { get; set; }
        [DataMember]
        public int QUOTE_PRINT_COUNT { get; set; }
        [DataMember]
        public int OTP_PRINT_COUNT { get; set; }
        [DataMember]
        public string OTP_SIGNED_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> OTP_SIGNED_WHEN { get; set; }
        [DataMember]
        public string OTP_SIGNED_BY { get; set; }
        [DataMember]
        public string CAR_SOLD_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CAR_SOLD_WHEN { get; set; }
        [DataMember]
        public string CAR_SOLD_BY { get; set; }
        [DataMember]
        public string CAR_DELIVERED_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CAR_DELIVERED_WHEN { get; set; }
        [DataMember]
        public string CAR_DELIVERED_BY { get; set; }
        [DataMember]
        public string LOST_SALE_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> LOST_SALE_WHEN { get; set; }
        [DataMember]
        public string LOST_SALE_BY { get; set; }
        [DataMember]
        public string STATUS { get; set; }
        [DataMember]
        public string DELETED_YN { get; set; }
        [DataMember]
        public string DELETED_BY { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_DELETED { get; set; }
        [DataMember]
        public string INSURANCE_YN { get; set; }
        [DataMember]
        public Nullable<int> CLAIM_FREE_YEARS { get; set; }
        [DataMember]
        public string COVER_TYPE { get; set; }
        [DataMember]
        public Nullable<decimal> INSURANCE_TOTAL_VALUE { get; set; }
        [DataMember]
        public string ANYONE_CAN_DRIVE_YN { get; set; }
        [DataMember]
        public Nullable<int> RISK_FLAG_1 { get; set; }
        [DataMember]
        public Nullable<int> RISK_FLAG_2 { get; set; }
        [DataMember]
        public Nullable<int> RISK_FLAG_3 { get; set; }
        [DataMember]
        public Nullable<decimal> RIOT_PREM { get; set; }
        [DataMember]
        public Nullable<decimal> RENTAL_PREM { get; set; }
        [DataMember]
        public Nullable<decimal> INSURANCE_PREM { get; set; }
        [DataMember]
        public string VERSION { get; set; }
        [DataMember]
        public Nullable<int> LEAD_ID { get; set; }
        [DataMember]
        public Nullable<int> LEAD_ID1 { get; set; }
        [DataMember]
        public Nullable<int> LEAD_ID2 { get; set; }
        [DataMember]
        public Nullable<int> LEAD_ID3 { get; set; }
        [DataMember]
        public Nullable<int> LEAD_ID4 { get; set; }
        [DataMember]
        public Nullable<int> LEAD_ID5 { get; set; }
        [DataMember]
        public string NOTES { get; set; }
        [DataMember]
        public decimal TOTAL_VEHICLE_COST_EX_TAX { get; set; }
        [DataMember]
        public string SELL_TO_COMPANY_YN { get; set; }
        [DataMember]
        public string QUICK_QUOTE_YN { get; set; }
        [DataMember]
        public string ORIGIN_ID { get; set; }
        [DataMember]
        public string SOLD_TO_NAME { get; set; }
        [DataMember]
        public string SOLD_TO_ADDRESS { get; set; }
        [DataMember]
        public string DELIVER_TO_NAME { get; set; }
        [DataMember]
        public string DELIVER_TO_ADDRESS { get; set; }
        [DataMember]
        public Nullable<int> REFERRED_BY { get; set; }
        [DataMember]
        public string DEMO_DONE_YN { get; set; }
        [DataMember]
        public string DMS_STATUS { get; set; }
        [DataMember]
        public Nullable<int> SUBMIT_COUNT { get; set; }
        [DataMember]
        public Nullable<decimal> PRE_DELIVERY_FEE { get; set; }
        [DataMember]
        public Nullable<decimal> FINANCE_SERVICE_PROV_FEE { get; set; }
        [DataMember]
        public string USER_NOTES { get; set; }
        [DataMember]
        public string FINANCE_SUBMIT_COUNT { get; set; }
        [DataMember]
        public string FINANCE_STATUS { get; set; }
        [DataMember]
        public string FINANCE_REF_NO { get; set; }
        [DataMember]
        public string MC_POLICY_EXTENTION { get; set; }
        [DataMember]
        public decimal PNA_OPTIONS { get; set; }
        [DataMember]
        public decimal LOCAL_PRICE { get; set; }
        [DataMember]
        public Nullable<decimal> RATE_ON_QUOTE { get; set; }
        [DataMember]
        public decimal LOCAL_PRINCIPAL_DEBT { get; set; }
        [DataMember]
        public Nullable<decimal> LOCAL_VAT_AMOUNT { get; set; }
        [DataMember]
        public Nullable<decimal> LOCAL_PRICE_EXCL { get; set; }
        [DataMember]
        public Nullable<decimal> VEHICLE_COST { get; set; }
        [DataMember]
        public Nullable<decimal> SCHEME { get; set; }
        [DataMember]
        public Nullable<decimal> CPS { get; set; }
        [DataMember]
        public Nullable<decimal> FINANCE_REBATE { get; set; }
        [DataMember]
        public Nullable<decimal> PDI_COST { get; set; }
        [DataMember]
        public Nullable<decimal> COMP_INSURANCE { get; set; }
        [DataMember]
        public Nullable<decimal> BANK_INSURANCE { get; set; }
        [DataMember]
        public Nullable<decimal> AD_COVER { get; set; }
        [DataMember]
        public Nullable<decimal> MOTOR_CLUB { get; set; }
        [DataMember]
        public Nullable<decimal> UNIT_PROFIT { get; set; }
        [DataMember]
        public Nullable<decimal> OTHER_ACCESSORIES { get; set; }
        [DataMember]
        public Nullable<decimal> BACKEND_PROFIT { get; set; }
        [DataMember]
        public Nullable<decimal> TOTAL_PROFIT { get; set; }
        [DataMember]
        public string REG_AUTHORITY { get; set; }
        [DataMember]
        public string SALES_TYPE { get; set; }
        [DataMember]
        public string FLEET_COMPANY { get; set; }
        [DataMember]
        public string FLEET_CODE { get; set; }
        [DataMember]
        public string CONDITION { get; set; }
        [DataMember]
        public string FREEDOM_OF_CHOICE { get; set; }
        [DataMember]
        public string MC_WARRANTY_EXTENSION { get; set; }
        [DataMember]
        public string MC_MECH_CHECK_NO { get; set; }
        [DataMember]
        public Nullable<System.DateTime> MC_POLICY_SALES_DATE { get; set; }
        [DataMember]
        public string MC_POLICY_NO { get; set; }
        [DataMember]
        public string MC_POLICY_CODE { get; set; }
        [DataMember]
        public string PRE_OWNED_FREEWAY_PLAN_NO { get; set; }
        [DataMember]
        public string MM_CODE { get; set; }
        [DataMember]
        public string RETAIL_REG_REF_NO { get; set; }
        [DataMember]
        public string RETAIL_REG_STATUS { get; set; }
        [DataMember]
        public Nullable<decimal> EXTENDED_WARRANTY { get; set; }
        [DataMember]
        public Nullable<decimal> DFA_SELL_TOTAL { get; set; }
        [DataMember]
        public Nullable<decimal> DFA_COST_TOTAL { get; set; }
        [DataMember]
        public Nullable<decimal> VAP_PROFIT { get; set; }
        [DataMember]
        public Nullable<decimal> TOTAL_NC_OPTIONS { get; set; }
        [DataMember]
        public string RETAIL_OPTIONS_1 { get; set; }
        [DataMember]
        public string RETAIL_OPTIONS_2 { get; set; }
        [DataMember]
        public string RETAIL_OPTIONS_3 { get; set; }
        [DataMember]
        public string RETAIL_OPTIONS_4 { get; set; }
        [DataMember]
        public string RETAIL_OPTIONS_5 { get; set; }
        [DataMember]
        public string SHOW_INSTALLMENT { get; set; }
        [DataMember]
        public Nullable<decimal> ON_THE_ROAD_FEE { get; set; }
        [DataMember]
        public string SHOW_THANK_YOU_MSG { get; set; }
        [DataMember]
        public string ORIGINAL_CONTACT { get; set; }
        [DataMember]
        public Nullable<int> DISPLAY_MODEL_YEAR { get; set; }
        [DataMember]
        public Nullable<int> MULTIPLIER { get; set; }
        [DataMember]
        public Nullable<int> CONTACTS_ADDED { get; set; }
        [DataMember]
        public Nullable<int> ORIGINAL_QUOTE_NUM { get; set; }
        [DataMember]
        public string FLEET_SALE_TYPE { get; set; }
        [DataMember]
        public string FLEET_SALE { get; set; }
        [DataMember]
        public Nullable<decimal> FFA_SELL_TOTAL { get; set; }
        [DataMember]
        public Nullable<decimal> FFA_COST_TOTAL { get; set; }
        [DataMember]
        public Nullable<decimal> FACTORY_ASSIST { get; set; }
        [DataMember]
        public Nullable<decimal> RETAIL_INCENTIVE { get; set; }
        [DataMember]
        public Nullable<decimal> MANUAL_FLEET_CLAIM { get; set; }
        [DataMember]
        public string GP { get; set; }
        [DataMember]
        public string SERITI_DEALER_CODE { get; set; }
        [DataMember]
        public string BRANCH_CLNT_ACCOUNT_NO { get; set; }
        [DataMember]
        public string BRANCH_CODE { get; set; }
        [DataMember]
        public string BRANCH_VAT_REG { get; set; }
        [DataMember]
        public string CLIENT_DETAILS_PRINTED { get; set; }
        [DataMember]
        public Nullable<decimal> CO2_TAX { get; set; }
        [DataMember]
        public string CONN_DRIVE_ATTACHED_IDNUM { get; set; }
        [DataMember]
        public string CONN_DRIVE_PRINTED_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_CONN_DRIVE_PRINTED { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DATE_SENT_TO_FS { get; set; }
        [DataMember]
        public string EMAIL_QUOTE_YN { get; set; }
        [DataMember]
        public Nullable<decimal> FACTORY_ASSISTANCE { get; set; }
        [DataMember]
        public Nullable<decimal> FAP { get; set; }
        [DataMember]
        public Nullable<decimal> FAP_PERC { get; set; }
        [DataMember]
        public Nullable<System.DateTime> FIRST_REG_DATE { get; set; }
        [DataMember]
        public Nullable<decimal> FLEET_REBATE { get; set; }
        [DataMember]
        public string FS_APPROVED_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> INVOICE_DATE { get; set; }
        [DataMember]
        public string INVOICE_NO { get; set; }
        [DataMember]
        public string LETTER_APPROVAL_PRINTED { get; set; }
        [DataMember]
        public string LETTER_APPROVAL2_PRINTED { get; set; }
        [DataMember]
        public Nullable<decimal> LICENCE_AND_REG_COST { get; set; }
        [DataMember]
        public string LOST_SALE_MAKE { get; set; }
        [DataMember]
        public string LOST_SALE_MODEL { get; set; }
        [DataMember]
        public string LOST_SALE_REASON { get; set; }
        [DataMember]
        public string LOST_SALE_SERIES { get; set; }
        [DataMember]
        public string LOST_SALE_TYPE { get; set; }
        [DataMember]
        public string MM_QUOTE_YN { get; set; }
        [DataMember]
        public string NOTE_TOP_YN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> OTP_PRINT_WHEN { get; set; }
        [DataMember]
        public Nullable<System.DateTime> PERF_INVOICE_DATE { get; set; }
        [DataMember]
        public string PERF_INVOICE_NO { get; set; }
        [DataMember]
        public Nullable<System.DateTime> QUOTE_PRINT_WHEN { get; set; }
        [DataMember]
        public Nullable<decimal> REBATE_PERC { get; set; }
        [DataMember]
        public string SENT_TO_FS_YN { get; set; }
        [DataMember]
        public string SHOW_NEGATIVE_EQUITY { get; set; }
        [DataMember]
        public Nullable<decimal> TRADEIN_REFUND { get; set; }
        [DataMember]
        public Nullable<decimal> TRADEIN_TOTALOFFERED { get; set; }
        [DataMember]
        public string VEHICLE_TRADEIN_PRINTED { get; set; }
        [DataMember]
        public string VEHICLE_TRADEIN2_PRINTED { get; set; }
        [DataMember]
        public Nullable<int> IdContact { get; set; }
        [DataMember]
        public Nullable<int> IdUser { get; set; }
        [DataMember]
        public Nullable<bool> ClientIsDriver { get; set; }
        [DataMember]
        public Nullable<int> IdDriver { get; set; }
        [DataMember]
        public Nullable<int> IdCompany { get; set; }
        [DataMember]
        public string CONTACTTITLE { get; set; }
        [DataMember]
        public string CONTACTFIRST_NAME { get; set; }
        [DataMember]
        public string CONTACTLAST_NAME { get; set; }
        [DataMember]
        public string CONTACTTitle1Abbreviation { get; set; }

        //[DataMember]
        //public IEnumerable<AppraisalDto> APPRAISALS { get; set; }
        //[DataMember]
        //public IEnumerable<QuoteOptionDto> QUOTE_OPTIONS { get; set; }
        //this is the ordertype lookup
        [DataMember]
        public string LOOKUPDESCRIPTION { get; set; }
        //[DataMember]
        //public IEnumerable<CostingOptionDto> COSTING_OPTIONS { get; set; }
        [DataMember]
        public Nullable<bool> IsActuallyDelivered { get; set; }
        [DataMember]
        public Nullable<System.DateTime> ActualDeliveryDate { get; set; }
        [DataMember]
        public Nullable<System.DateTime> PRODUCTION_DATE { get; set; }
        [DataMember]
        public Nullable<int> IdInsuranceProvider { get; set; }
        [DataMember]
        public Nullable<int> IdFinanceHouse { get; set; }
        [DataMember]
        public Nullable<int> IdStock { get; set; }
        [DataMember]
        public bool IsStockQuote { get; set; }
        [DataMember]
        public bool IsVinQuote { get; set; }
        [DataMember]
        public string VinXml { get; set; }
        [DataMember]
        public string OptionXml { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DateVinLookedUp { get; set; }
        [DataMember]
        public Nullable<int> PricingYear { get; set; }
        [DataMember]
        public Boolean? IsIXQuote { get; set; }

        [DataMember]
        public int? IX_DealerID { get; set; }
        [DataMember]
        public Boolean? Electronic_OTP { get; set; }
        [DataMember]
        public string QuicklySignDocKey { get; set; }
        [DataMember]
        public int? Quoted_DealerID { get; set; }
        [DataMember]
        public string CommissionNumber { get; set; }
        [DataMember]
        public bool? IsCommQuote { get; set; }

        [DataMember]
        public string DSP_URL { get; set; }


        ////BCC/ BEGIN CUSTOM CODE SECTION 
        [DataMember]
        public string ModelNameWithCode
        {
            get { return $@"{MODEL_DESC} ({MODEL_CODE})"; }
            protected set { }
        }
        ////ECC/ END CUSTOM CODE SECTION 

    }

    public class QuoteDtoMapper
    {

        ////BCC/ BEGIN CUSTOM CODE SECTION 
        public QuoteDto MapToDto(QUOTE model)
        {

            return new QuoteDto
            {
                ID = model.ID,
                DEALER_ID = model.DEALER_ID,
                QUOTE_NO = model.QUOTE_NO,
                CONTACT_NO = model.CONTACT_NO,
                COMPANY_NO = model.COMPANY_NO,
                REG_IN_COMPANYNAME_YN = model.REG_IN_COMPANYNAME_YN,
                VALID_UNTIL = model.VALID_UNTIL,
                DATE_CREATED = model.DATE_CREATED,
                CREATED_BY = model.CREATED_BY,
                DATE_UPDATED = model.DATE_UPDATED,
                UPDATED_BY = model.UPDATED_BY,
                DEAL_NUMBER = model.DEAL_NUMBER,
                PRICE_DATE = model.PRICE_DATE,
                PRICE_CATEGORY_ID = model.PRICE_CATEGORY_ID,
                ORDER_TYPE_ID = model.ORDER_TYPE_ID,
                BRAND = model.BRAND,
                SERIES_CODE = model.SERIES_CODE,
                SERIES_DESC = model.SERIES_DESC,
                BODY_CODE = model.BODY_CODE,
                MODEL_CODE = model.MODEL_CODE,
                MODEL_DESC = model.MODEL_DESC,
                CHASSIS_NO = model.CHASSIS_NO,
                VIN_NO = model.VIN_NO,
                ENGINE_NO = model.ENGINE_NO,
                STOCK_NO = model.STOCK_NO,
                REG_NO = model.REG_NO,
                DATE_REG = model.DATE_REG,
                MODEL_YEAR = model.MODEL_YEAR,
                MILEAGE = model.MILEAGE,
                CUSTOMER_ORDER_NUMBER = model.CUSTOMER_ORDER_NUMBER,
                OUR_ORDER_NUMBER = model.OUR_ORDER_NUMBER,
                MANUF_JOB_NO = model.MANUF_JOB_NO,
                LAST_TRACK_POINT = model.LAST_TRACK_POINT,
                EXT_LAC_CODE = model.EXT_LAC_CODE,
                EXT_LAC_DESC = model.EXT_LAC_DESC,
                EXT_COLOUR_CODE = model.EXT_COLOUR_CODE,
                EXT_COLOUR_DESC = model.EXT_COLOUR_DESC,
                INT_TRIMTYPE_CODE = model.INT_TRIMTYPE_CODE,
                INT_TRIMTYPE_DESC = model.INT_TRIMTYPE_DESC,
                INT_TRIM_CODE = model.INT_TRIM_CODE,
                INT_TRIM_DESC = model.INT_TRIM_DESC,
                EXT_PICNAME = model.EXT_PICNAME,
                INT_PICNAME = model.INT_PICNAME,
                PACKAGE_CODE = model.PACKAGE_CODE,
                PACKAGE_DESC = model.PACKAGE_DESC,
                VEHICLE_PRICE = model.VEHICLE_PRICE,
                EXT_COLOUR_PRICE = model.EXT_COLOUR_PRICE,
                INT_TRIM_PRICE = model.INT_TRIM_PRICE,
                PACKAGE_PRICE = model.PACKAGE_PRICE,
                SUNDRIES = model.SUNDRIES,
                LICENCE_AND_REG_FEE = model.LICENCE_AND_REG_FEE,
                MANUF_FITTED_OPTIONS = model.MANUF_FITTED_OPTIONS,
                DEALER_ADDED_OPTIONS = model.DEALER_ADDED_OPTIONS,
                VAP_OPTIONS = model.VAP_OPTIONS,
                TOTAL_VEHICLE_COST = model.TOTAL_VEHICLE_COST,
                DEPOSIT_PERC = model.DEPOSIT_PERC,
                DISCOUNT_PERC = model.DISCOUNT_PERC,
                RESIDUAL_PERC = model.RESIDUAL_PERC,
                FUTURE_DEPOSIT_PERC = model.FUTURE_DEPOSIT_PERC,
                DEPOSIT_AMOUNT = model.DEPOSIT_AMOUNT,
                DISCOUNT_AMOUNT = model.DISCOUNT_AMOUNT,
                RESIDUAL_AMOUNT = model.RESIDUAL_AMOUNT,
                FUTURE_DEPOSIT_AMOUNT = model.FUTURE_DEPOSIT_AMOUNT,
                EXTRA_CASH_DEPOSIT = model.EXTRA_CASH_DEPOSIT,
                TRADEIN_EQUITY = model.TRADEIN_EQUITY,
                TOTAL_DEPOSIT = model.TOTAL_DEPOSIT,
                BALANCE_PAYABLE = model.BALANCE_PAYABLE,
                TOTAL_VAT_AMOUNT = model.TOTAL_VAT_AMOUNT,
                PAY_IN_ADVANCE_YN = model.PAY_IN_ADVANCE_YN,
                INTEREST_RATE = model.INTEREST_RATE,
                INSTALLMENT_MONTHS_1 = model.INSTALLMENT_MONTHS_1,
                INSTALLMENT_1 = model.INSTALLMENT_1,
                INSTALLMENT_MONTHS_2 = model.INSTALLMENT_MONTHS_2,
                INSTALLMENT_2 = model.INSTALLMENT_2,
                INSTALLMENT_MONTHS_3 = model.INSTALLMENT_MONTHS_3,
                INSTALLMENT_3 = model.INSTALLMENT_3,
                FINANCE_METHOD = model.FINANCE_METHOD,
                BANK_NAME = model.BANK_NAME,
                BRANCH_NAME = model.BRANCH_NAME,
                BRANCH_ADDRESS = model.BRANCH_ADDRESS,
                BRANCH_CONTACT_PERSON = model.BRANCH_CONTACT_PERSON,
                BRANCH_CONTACT_TELNO = model.BRANCH_CONTACT_TELNO,
                BRANCH_CONTACT_FAX = model.BRANCH_CONTACT_FAX,
                DISC_AUTH_NEEDED_YN = model.DISC_AUTH_NEEDED_YN,
                DISC_AUTH_CODE = model.DISC_AUTH_CODE,
                DISC_AUTH_GRANTED_YN = model.DISC_AUTH_GRANTED_YN,
                DISC_AUTH_GRANTED_BY = model.DISC_AUTH_GRANTED_BY,
                QUOTE_AUTH_NEEDED_YN = model.QUOTE_AUTH_NEEDED_YN,
                QUOTE_AUTH_CODE = model.QUOTE_AUTH_CODE,
                QUOTE_AUTH_GRANTED_YN = model.QUOTE_AUTH_GRANTED_YN,
                QUOTE_AUTH_GRANTED_BY = model.QUOTE_AUTH_GRANTED_BY,
                OTP_AUTH_NEEDED_YN = model.OTP_AUTH_NEEDED_YN,
                OTP_AUTH_CODE = model.OTP_AUTH_CODE,
                OTP_AUTH_GRANTED_YN = model.OTP_AUTH_GRANTED_YN,
                OTP_AUTH_GRANTED_BY = model.OTP_AUTH_GRANTED_BY,
                CHASSISNO_LOOKEDUP_YN = model.CHASSISNO_LOOKEDUP_YN,
                STOCKNO_LOOKEDUP_YN = model.STOCKNO_LOOKEDUP_YN,
                QUOTE_PRINT_COUNT = model.QUOTE_PRINT_COUNT,
                OTP_PRINT_COUNT = model.OTP_PRINT_COUNT,
                OTP_SIGNED_YN = model.OTP_SIGNED_YN,
                OTP_SIGNED_WHEN = model.OTP_SIGNED_WHEN,
                OTP_SIGNED_BY = model.OTP_SIGNED_BY,
                CAR_SOLD_YN = model.CAR_SOLD_YN,
                CAR_SOLD_WHEN = model.CAR_SOLD_WHEN,
                CAR_SOLD_BY = model.CAR_SOLD_BY,
                CAR_DELIVERED_YN = model.CAR_DELIVERED_YN,
                CAR_DELIVERED_WHEN = model.CAR_DELIVERED_WHEN,
                CAR_DELIVERED_BY = model.CAR_DELIVERED_BY,
                LOST_SALE_YN = model.LOST_SALE_YN,
                LOST_SALE_WHEN = model.LOST_SALE_WHEN,
                LOST_SALE_BY = model.LOST_SALE_BY,
                STATUS = model.STATUS,
                DELETED_YN = model.DELETED_YN,
                DELETED_BY = model.DELETED_BY,
                DATE_DELETED = model.DATE_DELETED,
                INSURANCE_YN = model.INSURANCE_YN,
                CLAIM_FREE_YEARS = model.CLAIM_FREE_YEARS,
                COVER_TYPE = model.COVER_TYPE,
                INSURANCE_TOTAL_VALUE = model.INSURANCE_TOTAL_VALUE,
                ANYONE_CAN_DRIVE_YN = model.ANYONE_CAN_DRIVE_YN,
                RISK_FLAG_1 = model.RISK_FLAG_1,
                RISK_FLAG_2 = model.RISK_FLAG_2,
                RISK_FLAG_3 = model.RISK_FLAG_3,
                RIOT_PREM = model.RIOT_PREM,
                RENTAL_PREM = model.RENTAL_PREM,
                INSURANCE_PREM = model.INSURANCE_PREM,
                VERSION = model.VERSION,
                LEAD_ID = model.LEAD_ID,
                LEAD_ID1 = model.LEAD_ID1,
                LEAD_ID2 = model.LEAD_ID2,
                LEAD_ID3 = model.LEAD_ID3,
                LEAD_ID4 = model.LEAD_ID4,
                LEAD_ID5 = model.LEAD_ID5,
                NOTES = model.NOTES,
                TOTAL_VEHICLE_COST_EX_TAX = model.TOTAL_VEHICLE_COST_EX_TAX,
                SELL_TO_COMPANY_YN = model.SELL_TO_COMPANY_YN,
                QUICK_QUOTE_YN = model.QUICK_QUOTE_YN,
                ORIGIN_ID = model.ORIGIN_ID,
                SOLD_TO_NAME = model.SOLD_TO_NAME,
                SOLD_TO_ADDRESS = model.SOLD_TO_ADDRESS,
                DELIVER_TO_NAME = model.DELIVER_TO_NAME,
                DELIVER_TO_ADDRESS = model.DELIVER_TO_ADDRESS,
                REFERRED_BY = model.REFERRED_BY,
                DEMO_DONE_YN = model.DEMO_DONE_YN,
                DMS_STATUS = model.DMS_STATUS,
                SUBMIT_COUNT = model.SUBMIT_COUNT,
                PRE_DELIVERY_FEE = model.PRE_DELIVERY_FEE,
                FINANCE_SERVICE_PROV_FEE = model.FINANCE_SERVICE_PROV_FEE,
                USER_NOTES = model.USER_NOTES,
                FINANCE_SUBMIT_COUNT = model.FINANCE_SUBMIT_COUNT,
                FINANCE_STATUS = model.FINANCE_STATUS,
                FINANCE_REF_NO = model.FINANCE_REF_NO,
                MC_POLICY_EXTENTION = model.MC_POLICY_EXTENTION,
                PNA_OPTIONS = model.PNA_OPTIONS,
                LOCAL_PRICE = model.LOCAL_PRICE,
                RATE_ON_QUOTE = model.RATE_ON_QUOTE,
                LOCAL_PRINCIPAL_DEBT = model.LOCAL_PRINCIPAL_DEBT,
                LOCAL_VAT_AMOUNT = model.LOCAL_VAT_AMOUNT,
                LOCAL_PRICE_EXCL = model.LOCAL_PRICE_EXCL,
                VEHICLE_COST = model.VEHICLE_COST,
                SCHEME = model.SCHEME,
                CPS = model.CPS,
                FINANCE_REBATE = model.FINANCE_REBATE,
                PDI_COST = model.PDI_COST,
                COMP_INSURANCE = model.COMP_INSURANCE,
                BANK_INSURANCE = model.BANK_INSURANCE,
                AD_COVER = model.AD_COVER,
                MOTOR_CLUB = model.MOTOR_CLUB,
                UNIT_PROFIT = model.UNIT_PROFIT,
                OTHER_ACCESSORIES = model.OTHER_ACCESSORIES,
                BACKEND_PROFIT = model.BACKEND_PROFIT,
                TOTAL_PROFIT = model.TOTAL_PROFIT,
                REG_AUTHORITY = model.REG_AUTHORITY,
                SALES_TYPE = model.SALES_TYPE,
                FLEET_COMPANY = model.FLEET_COMPANY,
                FLEET_CODE = model.FLEET_CODE,
                CONDITION = model.CONDITION,
                FREEDOM_OF_CHOICE = model.FREEDOM_OF_CHOICE,
                MC_WARRANTY_EXTENSION = model.MC_WARRANTY_EXTENSION,
                MC_MECH_CHECK_NO = model.MC_MECH_CHECK_NO,
                MC_POLICY_SALES_DATE = model.MC_POLICY_SALES_DATE,
                MC_POLICY_NO = model.MC_POLICY_NO,
                MC_POLICY_CODE = model.MC_POLICY_CODE,
                PRE_OWNED_FREEWAY_PLAN_NO = model.PRE_OWNED_FREEWAY_PLAN_NO,
                MM_CODE = model.MM_CODE,
                RETAIL_REG_REF_NO = model.RETAIL_REG_REF_NO,
                RETAIL_REG_STATUS = model.RETAIL_REG_STATUS,
                EXTENDED_WARRANTY = model.EXTENDED_WARRANTY,
                DFA_SELL_TOTAL = model.DFA_SELL_TOTAL,
                DFA_COST_TOTAL = model.DFA_COST_TOTAL,
                VAP_PROFIT = model.VAP_PROFIT,
                TOTAL_NC_OPTIONS = model.TOTAL_NC_OPTIONS,
                RETAIL_OPTIONS_1 = model.RETAIL_OPTIONS_1,
                RETAIL_OPTIONS_2 = model.RETAIL_OPTIONS_2,
                RETAIL_OPTIONS_3 = model.RETAIL_OPTIONS_3,
                RETAIL_OPTIONS_4 = model.RETAIL_OPTIONS_4,
                RETAIL_OPTIONS_5 = model.RETAIL_OPTIONS_5,
                SHOW_INSTALLMENT = model.SHOW_INSTALLMENT,
                ON_THE_ROAD_FEE = model.ON_THE_ROAD_FEE,
                SHOW_THANK_YOU_MSG = model.SHOW_THANK_YOU_MSG,
                ORIGINAL_CONTACT = model.ORIGINAL_CONTACT,
                DISPLAY_MODEL_YEAR = model.DISPLAY_MODEL_YEAR,
                MULTIPLIER = model.MULTIPLIER,
                CONTACTS_ADDED = model.CONTACTS_ADDED,
                ORIGINAL_QUOTE_NUM = model.ORIGINAL_QUOTE_NUM,
                FLEET_SALE_TYPE = model.FLEET_SALE_TYPE,
                FLEET_SALE = model.FLEET_SALE,
                FFA_SELL_TOTAL = model.FFA_SELL_TOTAL,
                FFA_COST_TOTAL = model.FFA_COST_TOTAL,
                FACTORY_ASSIST = model.FACTORY_ASSIST,
                RETAIL_INCENTIVE = model.RETAIL_INCENTIVE,
                MANUAL_FLEET_CLAIM = model.MANUAL_FLEET_CLAIM,
                GP = model.GP,
                SERITI_DEALER_CODE = model.SERITI_DEALER_CODE,
                BRANCH_CLNT_ACCOUNT_NO = model.BRANCH_CLNT_ACCOUNT_NO,
                BRANCH_CODE = model.BRANCH_CODE,
                BRANCH_VAT_REG = model.BRANCH_VAT_REG,
                CLIENT_DETAILS_PRINTED = model.CLIENT_DETAILS_PRINTED,
                CO2_TAX = model.CO2_TAX,
                CONN_DRIVE_ATTACHED_IDNUM = model.CONN_DRIVE_ATTACHED_IDNUM,
                CONN_DRIVE_PRINTED_YN = model.CONN_DRIVE_PRINTED_YN,
                DATE_CONN_DRIVE_PRINTED = model.DATE_CONN_DRIVE_PRINTED,
                DATE_SENT_TO_FS = model.DATE_SENT_TO_FS,
                EMAIL_QUOTE_YN = model.EMAIL_QUOTE_YN,
                FACTORY_ASSISTANCE = model.FACTORY_ASSISTANCE,
                FAP = model.FAP,
                FAP_PERC = model.FAP_PERC,
                FIRST_REG_DATE = model.FIRST_REG_DATE,
                FLEET_REBATE = model.FLEET_REBATE,
                FS_APPROVED_YN = model.FS_APPROVED_YN,
                INVOICE_DATE = model.INVOICE_DATE,
                INVOICE_NO = model.INVOICE_NO,
                LETTER_APPROVAL_PRINTED = model.LETTER_APPROVAL_PRINTED,
                LETTER_APPROVAL2_PRINTED = model.LETTER_APPROVAL2_PRINTED,
                LICENCE_AND_REG_COST = model.LICENCE_AND_REG_COST,
                LOST_SALE_MAKE = model.LOST_SALE_MAKE,
                LOST_SALE_MODEL = model.LOST_SALE_MODEL,
                LOST_SALE_REASON = model.LOST_SALE_REASON,
                LOST_SALE_SERIES = model.LOST_SALE_SERIES,
                LOST_SALE_TYPE = model.LOST_SALE_TYPE,
                MM_QUOTE_YN = model.MM_QUOTE_YN,
                NOTE_TOP_YN = model.NOTE_TOP_YN,
                OTP_PRINT_WHEN = model.OTP_PRINT_WHEN,
                PERF_INVOICE_DATE = model.PERF_INVOICE_DATE,
                PERF_INVOICE_NO = model.PERF_INVOICE_NO,
                QUOTE_PRINT_WHEN = model.QUOTE_PRINT_WHEN,
                REBATE_PERC = model.REBATE_PERC,
                SENT_TO_FS_YN = model.SENT_TO_FS_YN,
                SHOW_NEGATIVE_EQUITY = model.SHOW_NEGATIVE_EQUITY,
                TRADEIN_REFUND = model.TRADEIN_REFUND,
                TRADEIN_TOTALOFFERED = model.TRADEIN_TOTALOFFERED,
                VEHICLE_TRADEIN_PRINTED = model.VEHICLE_TRADEIN_PRINTED,
                VEHICLE_TRADEIN2_PRINTED = model.VEHICLE_TRADEIN2_PRINTED,
                IdContact = model.IdContact,
                CONTACTTITLE = model.CONTACT?.TITLE,
                CONTACTFIRST_NAME = model.CONTACT?.FIRST_NAME,
                CONTACTLAST_NAME = model.CONTACT?.LAST_NAME,
                CONTACTTitle1Abbreviation = model.CONTACT?.Title1?.Abbreviation,
                IdUser = model.IdUser,
                //APPRAISALS = model.APPRAISALS.AsQueryable().Select(this._appraisalMapper.SelectorExpression),
                LOOKUPDESCRIPTION = model.LOOKUP?.DESCRIPTION,
                ClientIsDriver = model.ClientIsDriver,
                IdDriver = model.IdDriver,
                IdCompany = model.IdCompany,
                //We dont need this
                //QUOTE_OPTIONS = model.QUOTE_OPTIONS.AsQueryable().Select(this._quoteoptionMapper.SelectorExpression),
                IsActuallyDelivered = model.IsActuallyDelivered,
                ActualDeliveryDate = model.ActualDeliveryDate,
                IdFinanceHouse = model.IdFinanceHouse,
                IdInsuranceProvider = model.IdInsuranceProvider,
                IdStock = model.IdStock,
                IsStockQuote = model.IsStockQuote,
                IsVinQuote = model.IsVinQuote,
                VinXml = model.VinXml,
                OptionXml = model.OptionXml,
                DateVinLookedUp = model.DateVinLookedUp,
                PricingYear = model.PricingYear,
                IsIXQuote = model.IsIXQuote,
                IX_DealerID = model.IX_DealerID,
                Electronic_OTP = model.Electronic_OTP,
                QuicklySignDocKey = model.QuicklySignDocKey,
                Quoted_DealerID = model.Quoted_DealerID,
                CommissionNumber = model.CommissionNumber,
                IsCommQuote = model.IsCommQuote,
                DSP_URL = model.DSP_URL
            };
        }




        public QUOTE MapToModel(QuoteDto dto)
        {
            try
            {
                ////BCC/ BEGIN CUSTOM CODE SECTION 
                var model = new QUOTE();
                model.ID = dto.ID;
                model.DEALER_ID = dto.DEALER_ID;
                model.QUOTE_NO = dto.QUOTE_NO;
                model.CONTACT_NO = dto.CONTACT_NO;
                model.COMPANY_NO = dto.COMPANY_NO;
                model.REG_IN_COMPANYNAME_YN = dto.REG_IN_COMPANYNAME_YN;
                model.VALID_UNTIL = dto.VALID_UNTIL;
                model.DATE_CREATED = dto.DATE_CREATED;
                model.CREATED_BY = dto.CREATED_BY;
                model.DATE_UPDATED = dto.DATE_UPDATED;
                model.UPDATED_BY = dto.UPDATED_BY;
                model.DEAL_NUMBER = dto.DEAL_NUMBER;
                model.PRICE_DATE = dto.PRICE_DATE;
                model.PRICE_CATEGORY_ID = dto.PRICE_CATEGORY_ID;
                model.ORDER_TYPE_ID = dto.ORDER_TYPE_ID;
                model.BRAND = dto.BRAND;
                model.SERIES_CODE = dto.SERIES_CODE;
                model.SERIES_DESC = dto.SERIES_DESC;
                model.BODY_CODE = dto.BODY_CODE;
                model.MODEL_CODE = dto.MODEL_CODE;
                model.MODEL_DESC = dto.MODEL_DESC;
                model.CHASSIS_NO = dto.CHASSIS_NO;
                model.VIN_NO = dto.VIN_NO;
                model.ENGINE_NO = dto.ENGINE_NO;
                model.STOCK_NO = dto.STOCK_NO;
                model.REG_NO = dto.REG_NO;
                model.DATE_REG = dto.DATE_REG;
                model.MODEL_YEAR = dto.MODEL_YEAR;
                model.MILEAGE = dto.MILEAGE;
                model.CUSTOMER_ORDER_NUMBER = dto.CUSTOMER_ORDER_NUMBER;
                model.OUR_ORDER_NUMBER = dto.OUR_ORDER_NUMBER;
                model.MANUF_JOB_NO = dto.MANUF_JOB_NO;
                model.LAST_TRACK_POINT = dto.LAST_TRACK_POINT;
                model.EXT_LAC_CODE = dto.EXT_LAC_CODE;
                model.EXT_LAC_DESC = dto.EXT_LAC_DESC;
                model.EXT_COLOUR_CODE = dto.EXT_COLOUR_CODE;
                model.EXT_COLOUR_DESC = dto.EXT_COLOUR_DESC;
                model.INT_TRIMTYPE_CODE = dto.INT_TRIMTYPE_CODE;
                model.INT_TRIMTYPE_DESC = dto.INT_TRIMTYPE_DESC;
                model.INT_TRIM_CODE = dto.INT_TRIM_CODE;
                model.INT_TRIM_DESC = dto.INT_TRIM_DESC;
                model.EXT_PICNAME = dto.EXT_PICNAME;
                model.INT_PICNAME = dto.INT_PICNAME;
                model.PACKAGE_CODE = dto.PACKAGE_CODE;
                model.PACKAGE_DESC = dto.PACKAGE_DESC;
                model.VEHICLE_PRICE = dto.VEHICLE_PRICE;
                model.EXT_COLOUR_PRICE = dto.EXT_COLOUR_PRICE;
                model.INT_TRIM_PRICE = dto.INT_TRIM_PRICE;
                model.PACKAGE_PRICE = dto.PACKAGE_PRICE;
                model.SUNDRIES = dto.SUNDRIES;
                model.LICENCE_AND_REG_FEE = dto.LICENCE_AND_REG_FEE;
                model.MANUF_FITTED_OPTIONS = dto.MANUF_FITTED_OPTIONS;
                model.DEALER_ADDED_OPTIONS = dto.DEALER_ADDED_OPTIONS;
                model.VAP_OPTIONS = dto.VAP_OPTIONS;
                model.TOTAL_VEHICLE_COST = dto.TOTAL_VEHICLE_COST;
                model.DEPOSIT_PERC = dto.DEPOSIT_PERC;
                model.DISCOUNT_PERC = dto.DISCOUNT_PERC;
                model.RESIDUAL_PERC = dto.RESIDUAL_PERC;
                model.FUTURE_DEPOSIT_PERC = dto.FUTURE_DEPOSIT_PERC;
                model.DEPOSIT_AMOUNT = dto.DEPOSIT_AMOUNT;
                model.DISCOUNT_AMOUNT = dto.DISCOUNT_AMOUNT;
                model.RESIDUAL_AMOUNT = dto.RESIDUAL_AMOUNT;
                model.FUTURE_DEPOSIT_AMOUNT = dto.FUTURE_DEPOSIT_AMOUNT;
                model.EXTRA_CASH_DEPOSIT = dto.EXTRA_CASH_DEPOSIT;
                model.TRADEIN_EQUITY = dto.TRADEIN_EQUITY;
                model.TOTAL_DEPOSIT = dto.TOTAL_DEPOSIT;
                model.BALANCE_PAYABLE = dto.BALANCE_PAYABLE;
                model.TOTAL_VAT_AMOUNT = dto.TOTAL_VAT_AMOUNT;
                model.PAY_IN_ADVANCE_YN = dto.PAY_IN_ADVANCE_YN;
                model.INTEREST_RATE = dto.INTEREST_RATE;
                model.INSTALLMENT_MONTHS_1 = dto.INSTALLMENT_MONTHS_1;
                model.INSTALLMENT_1 = dto.INSTALLMENT_1;
                model.INSTALLMENT_MONTHS_2 = dto.INSTALLMENT_MONTHS_2;
                model.INSTALLMENT_2 = dto.INSTALLMENT_2;
                model.INSTALLMENT_MONTHS_3 = dto.INSTALLMENT_MONTHS_3;
                model.INSTALLMENT_3 = dto.INSTALLMENT_3;
                model.FINANCE_METHOD = dto.FINANCE_METHOD;
                model.BANK_NAME = dto.BANK_NAME;
                model.BRANCH_NAME = dto.BRANCH_NAME;
                model.BRANCH_ADDRESS = dto.BRANCH_ADDRESS;
                model.BRANCH_CONTACT_PERSON = dto.BRANCH_CONTACT_PERSON;
                model.BRANCH_CONTACT_TELNO = dto.BRANCH_CONTACT_TELNO;
                model.BRANCH_CONTACT_FAX = dto.BRANCH_CONTACT_FAX;
                model.DISC_AUTH_NEEDED_YN = dto.DISC_AUTH_NEEDED_YN;
                model.DISC_AUTH_CODE = dto.DISC_AUTH_CODE;
                model.DISC_AUTH_GRANTED_YN = dto.DISC_AUTH_GRANTED_YN;
                model.DISC_AUTH_GRANTED_BY = dto.DISC_AUTH_GRANTED_BY;
                model.QUOTE_AUTH_NEEDED_YN = dto.QUOTE_AUTH_NEEDED_YN;
                model.QUOTE_AUTH_CODE = dto.QUOTE_AUTH_CODE;
                model.QUOTE_AUTH_GRANTED_YN = dto.QUOTE_AUTH_GRANTED_YN;
                model.QUOTE_AUTH_GRANTED_BY = dto.QUOTE_AUTH_GRANTED_BY;
                model.OTP_AUTH_NEEDED_YN = dto.OTP_AUTH_NEEDED_YN;
                model.OTP_AUTH_CODE = dto.OTP_AUTH_CODE;
                model.OTP_AUTH_GRANTED_YN = dto.OTP_AUTH_GRANTED_YN;
                model.OTP_AUTH_GRANTED_BY = dto.OTP_AUTH_GRANTED_BY;
                model.CHASSISNO_LOOKEDUP_YN = dto.CHASSISNO_LOOKEDUP_YN;
                model.STOCKNO_LOOKEDUP_YN = dto.STOCKNO_LOOKEDUP_YN;
                model.QUOTE_PRINT_COUNT = dto.QUOTE_PRINT_COUNT;
                model.OTP_PRINT_COUNT = dto.OTP_PRINT_COUNT;
                model.OTP_SIGNED_YN = dto.OTP_SIGNED_YN;
                model.OTP_SIGNED_WHEN = dto.OTP_SIGNED_WHEN;
                model.OTP_SIGNED_BY = dto.OTP_SIGNED_BY;
                model.CAR_SOLD_YN = dto.CAR_SOLD_YN;
                model.CAR_SOLD_WHEN = dto.CAR_SOLD_WHEN;
                model.CAR_SOLD_BY = dto.CAR_SOLD_BY;
                model.CAR_DELIVERED_YN = dto.CAR_DELIVERED_YN;
                model.CAR_DELIVERED_WHEN = dto.CAR_DELIVERED_WHEN;
                model.CAR_DELIVERED_BY = dto.CAR_DELIVERED_BY;
                model.LOST_SALE_YN = dto.LOST_SALE_YN;
                model.LOST_SALE_WHEN = dto.LOST_SALE_WHEN;
                model.LOST_SALE_BY = dto.LOST_SALE_BY;
                model.STATUS = dto.STATUS;
                model.DELETED_YN = dto.DELETED_YN;
                model.DELETED_BY = dto.DELETED_BY;
                model.DATE_DELETED = dto.DATE_DELETED;
                model.INSURANCE_YN = dto.INSURANCE_YN;
                model.CLAIM_FREE_YEARS = dto.CLAIM_FREE_YEARS;
                model.COVER_TYPE = dto.COVER_TYPE;
                model.INSURANCE_TOTAL_VALUE = dto.INSURANCE_TOTAL_VALUE;
                model.ANYONE_CAN_DRIVE_YN = dto.ANYONE_CAN_DRIVE_YN;
                model.RISK_FLAG_1 = dto.RISK_FLAG_1;
                model.RISK_FLAG_2 = dto.RISK_FLAG_2;
                model.RISK_FLAG_3 = dto.RISK_FLAG_3;
                model.RIOT_PREM = dto.RIOT_PREM;
                model.RENTAL_PREM = dto.RENTAL_PREM;
                model.INSURANCE_PREM = dto.INSURANCE_PREM;
                model.VERSION = dto.VERSION;
                model.LEAD_ID = dto.LEAD_ID;
                model.LEAD_ID1 = dto.LEAD_ID1;
                model.LEAD_ID2 = dto.LEAD_ID2;
                model.LEAD_ID3 = dto.LEAD_ID3;
                model.LEAD_ID4 = dto.LEAD_ID4;
                model.LEAD_ID5 = dto.LEAD_ID5;
                model.NOTES = dto.NOTES;
                model.TOTAL_VEHICLE_COST_EX_TAX = dto.TOTAL_VEHICLE_COST_EX_TAX;
                model.SELL_TO_COMPANY_YN = dto.SELL_TO_COMPANY_YN;
                model.QUICK_QUOTE_YN = dto.QUICK_QUOTE_YN;
                model.ORIGIN_ID = dto.ORIGIN_ID;
                model.SOLD_TO_NAME = dto.SOLD_TO_NAME;
                model.SOLD_TO_ADDRESS = dto.SOLD_TO_ADDRESS;
                model.DELIVER_TO_NAME = dto.DELIVER_TO_NAME;
                model.DELIVER_TO_ADDRESS = dto.DELIVER_TO_ADDRESS;
                model.REFERRED_BY = dto.REFERRED_BY;
                model.DEMO_DONE_YN = dto.DEMO_DONE_YN;
                model.DMS_STATUS = dto.DMS_STATUS;
                model.SUBMIT_COUNT = dto.SUBMIT_COUNT;
                model.PRE_DELIVERY_FEE = dto.PRE_DELIVERY_FEE;
                model.FINANCE_SERVICE_PROV_FEE = dto.FINANCE_SERVICE_PROV_FEE;
                model.USER_NOTES = dto.USER_NOTES;
                model.FINANCE_SUBMIT_COUNT = dto.FINANCE_SUBMIT_COUNT;
                model.FINANCE_STATUS = dto.FINANCE_STATUS;
                model.FINANCE_REF_NO = dto.FINANCE_REF_NO;
                model.MC_POLICY_EXTENTION = dto.MC_POLICY_EXTENTION;
                model.PNA_OPTIONS = dto.PNA_OPTIONS;
                model.LOCAL_PRICE = dto.LOCAL_PRICE;
                model.RATE_ON_QUOTE = dto.RATE_ON_QUOTE;
                model.LOCAL_PRINCIPAL_DEBT = dto.LOCAL_PRINCIPAL_DEBT;
                model.LOCAL_VAT_AMOUNT = dto.LOCAL_VAT_AMOUNT;
                model.LOCAL_PRICE_EXCL = dto.LOCAL_PRICE_EXCL;
                model.VEHICLE_COST = dto.VEHICLE_COST;
                model.SCHEME = dto.SCHEME;
                model.CPS = dto.CPS;
                model.FINANCE_REBATE = dto.FINANCE_REBATE;
                model.PDI_COST = dto.PDI_COST;
                model.COMP_INSURANCE = dto.COMP_INSURANCE;
                model.BANK_INSURANCE = dto.BANK_INSURANCE;
                model.AD_COVER = dto.AD_COVER;
                model.MOTOR_CLUB = dto.MOTOR_CLUB;
                model.UNIT_PROFIT = dto.UNIT_PROFIT;
                model.OTHER_ACCESSORIES = dto.OTHER_ACCESSORIES;
                model.BACKEND_PROFIT = dto.BACKEND_PROFIT;
                model.TOTAL_PROFIT = dto.TOTAL_PROFIT;
                model.REG_AUTHORITY = dto.REG_AUTHORITY;
                model.SALES_TYPE = dto.SALES_TYPE;
                model.FLEET_COMPANY = dto.FLEET_COMPANY;
                model.FLEET_CODE = dto.FLEET_CODE;
                model.CONDITION = dto.CONDITION;
                model.FREEDOM_OF_CHOICE = dto.FREEDOM_OF_CHOICE;
                model.MC_WARRANTY_EXTENSION = dto.MC_WARRANTY_EXTENSION;
                model.MC_MECH_CHECK_NO = dto.MC_MECH_CHECK_NO;
                model.MC_POLICY_SALES_DATE = dto.MC_POLICY_SALES_DATE;
                model.MC_POLICY_NO = dto.MC_POLICY_NO;
                model.MC_POLICY_CODE = dto.MC_POLICY_CODE;
                model.PRE_OWNED_FREEWAY_PLAN_NO = dto.PRE_OWNED_FREEWAY_PLAN_NO;
                model.MM_CODE = dto.MM_CODE;
                model.RETAIL_REG_REF_NO = dto.RETAIL_REG_REF_NO;
                model.RETAIL_REG_STATUS = dto.RETAIL_REG_STATUS;
                model.EXTENDED_WARRANTY = dto.EXTENDED_WARRANTY;
                model.DFA_SELL_TOTAL = dto.DFA_SELL_TOTAL;
                model.DFA_COST_TOTAL = dto.DFA_COST_TOTAL;
                model.VAP_PROFIT = dto.VAP_PROFIT;
                model.TOTAL_NC_OPTIONS = dto.TOTAL_NC_OPTIONS;
                model.RETAIL_OPTIONS_1 = dto.RETAIL_OPTIONS_1;
                model.RETAIL_OPTIONS_2 = dto.RETAIL_OPTIONS_2;
                model.RETAIL_OPTIONS_3 = dto.RETAIL_OPTIONS_3;
                model.RETAIL_OPTIONS_4 = dto.RETAIL_OPTIONS_4;
                model.RETAIL_OPTIONS_5 = dto.RETAIL_OPTIONS_5;
                model.SHOW_INSTALLMENT = dto.SHOW_INSTALLMENT;
                model.ON_THE_ROAD_FEE = dto.ON_THE_ROAD_FEE;
                model.SHOW_THANK_YOU_MSG = dto.SHOW_THANK_YOU_MSG;
                model.ORIGINAL_CONTACT = dto.ORIGINAL_CONTACT;
                model.DISPLAY_MODEL_YEAR = dto.DISPLAY_MODEL_YEAR;
                model.MULTIPLIER = dto.MULTIPLIER;
                model.CONTACTS_ADDED = dto.CONTACTS_ADDED;
                model.ORIGINAL_QUOTE_NUM = dto.ORIGINAL_QUOTE_NUM;
                model.FLEET_SALE_TYPE = dto.FLEET_SALE_TYPE;
                model.FLEET_SALE = dto.FLEET_SALE;
                model.FFA_SELL_TOTAL = dto.FFA_SELL_TOTAL;
                model.FFA_COST_TOTAL = dto.FFA_COST_TOTAL;
                model.FACTORY_ASSIST = dto.FACTORY_ASSIST;
                model.RETAIL_INCENTIVE = dto.RETAIL_INCENTIVE;
                model.MANUAL_FLEET_CLAIM = dto.MANUAL_FLEET_CLAIM;
                model.GP = dto.GP;
                model.SERITI_DEALER_CODE = dto.SERITI_DEALER_CODE;
                model.BRANCH_CLNT_ACCOUNT_NO = dto.BRANCH_CLNT_ACCOUNT_NO;
                model.BRANCH_CODE = dto.BRANCH_CODE;
                model.BRANCH_VAT_REG = dto.BRANCH_VAT_REG;
                model.CLIENT_DETAILS_PRINTED = dto.CLIENT_DETAILS_PRINTED;
                model.CO2_TAX = dto.CO2_TAX;
                model.CONN_DRIVE_ATTACHED_IDNUM = dto.CONN_DRIVE_ATTACHED_IDNUM;
                model.CONN_DRIVE_PRINTED_YN = dto.CONN_DRIVE_PRINTED_YN;
                model.DATE_CONN_DRIVE_PRINTED = dto.DATE_CONN_DRIVE_PRINTED;
                model.DATE_SENT_TO_FS = dto.DATE_SENT_TO_FS;
                model.EMAIL_QUOTE_YN = dto.EMAIL_QUOTE_YN;
                model.FACTORY_ASSISTANCE = dto.FACTORY_ASSISTANCE;
                model.FAP = dto.FAP;
                model.FAP_PERC = dto.FAP_PERC;
                model.FIRST_REG_DATE = dto.FIRST_REG_DATE;
                model.FLEET_REBATE = dto.FLEET_REBATE;
                model.FS_APPROVED_YN = dto.FS_APPROVED_YN;
                model.INVOICE_DATE = dto.INVOICE_DATE;
                model.INVOICE_NO = dto.INVOICE_NO;
                model.LETTER_APPROVAL_PRINTED = dto.LETTER_APPROVAL_PRINTED;
                model.LETTER_APPROVAL2_PRINTED = dto.LETTER_APPROVAL2_PRINTED;
                model.LICENCE_AND_REG_COST = dto.LICENCE_AND_REG_COST;
                model.LOST_SALE_MAKE = dto.LOST_SALE_MAKE;
                model.LOST_SALE_MODEL = dto.LOST_SALE_MODEL;
                model.LOST_SALE_REASON = dto.LOST_SALE_REASON;
                model.LOST_SALE_SERIES = dto.LOST_SALE_SERIES;
                model.LOST_SALE_TYPE = dto.LOST_SALE_TYPE;
                model.MM_QUOTE_YN = dto.MM_QUOTE_YN;
                model.NOTE_TOP_YN = dto.NOTE_TOP_YN;
                model.OTP_PRINT_WHEN = dto.OTP_PRINT_WHEN;
                model.PERF_INVOICE_DATE = dto.PERF_INVOICE_DATE;
                model.PERF_INVOICE_NO = dto.PERF_INVOICE_NO;
                model.QUOTE_PRINT_WHEN = dto.QUOTE_PRINT_WHEN;
                model.REBATE_PERC = dto.REBATE_PERC;
                model.SENT_TO_FS_YN = dto.SENT_TO_FS_YN;
                model.SHOW_NEGATIVE_EQUITY = dto.SHOW_NEGATIVE_EQUITY;
                model.TRADEIN_REFUND = dto.TRADEIN_REFUND;
                model.TRADEIN_TOTALOFFERED = dto.TRADEIN_TOTALOFFERED;
                model.VEHICLE_TRADEIN_PRINTED = dto.VEHICLE_TRADEIN_PRINTED;
                model.VEHICLE_TRADEIN2_PRINTED = dto.VEHICLE_TRADEIN2_PRINTED;
                model.IdContact = dto.IdContact;
                model.IdUser = dto.IdUser;
                model.ClientIsDriver = dto.ClientIsDriver;
                model.IdDriver = dto.IdDriver;
                model.IdCompany = dto.IdCompany;
                model.IsActuallyDelivered = dto.IsActuallyDelivered;
                model.ActualDeliveryDate = dto.ActualDeliveryDate;
                model.IdFinanceHouse = dto.IdFinanceHouse;
                model.IdInsuranceProvider = dto.IdInsuranceProvider;
                model.IdStock = dto.IdStock;
                model.IsStockQuote = dto.IsStockQuote;
                model.IsVinQuote = dto.IsVinQuote;
                model.VinXml = dto.VinXml;
                model.OptionXml = dto.OptionXml;
                model.DateVinLookedUp = dto.DateVinLookedUp;
                model.PricingYear = dto.PricingYear;
                model.IsIXQuote = dto.IsIXQuote;
                model.IX_DealerID = dto.IX_DealerID;
                model.Electronic_OTP = dto.Electronic_OTP;
                model.QuicklySignDocKey = dto.QuicklySignDocKey;
                model.Quoted_DealerID = dto.Quoted_DealerID;
                model.CommissionNumber = dto.CommissionNumber;
                model.IsCommQuote = dto.IsCommQuote;
                model.DSP_URL = dto.DSP_URL;
                return model;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }
        }

        ////ECC/ END CUSTOM CODE SECTION 

        public class HashDashQuoteDto
        {
            [DataMember]
            [JsonRequired]
            public string BRAND { get; set; }
            [DataMember]
            [JsonRequired]
            public string SERIES_CODE { get; set; }
            [DataMember]
            [JsonRequired]
            public string SERIES_DESC { get; set; }
            [DataMember]
            [JsonRequired]
            public string MODEL_CODE { get; set; }
            [DataMember]
            [JsonRequired]
            public string MODEL_DESC { get; set; }
            [DataMember]
            [JsonRequired]
            public string VIN_NO{ get; set; }
            [DataMember]
            [JsonRequired]
            public string ENG_NO{ get; set; }
            [DataMember]
            [JsonRequired]
            public string STOCK_NO{ get; set; }
            [DataMember]
            [JsonRequired]
            public string REG_NO{ get; set; }
            [DataMember]
            [JsonRequired]
            public string MODEL_YEAR{ get; set; }
            [DataMember]
            [JsonRequired]
            public string COLOUR_CODE{ get; set; }
            [DataMember]
            [JsonRequired]
            public string COLOUR_DESC{ get; set; }
            [DataMember]
            [JsonRequired]
            public string TRIM_CODE{ get; set; }
            [DataMember]
            [JsonRequired]
            public string TRIM_DESC{ get; set; }
            [DataMember]
            [JsonRequired]
            public decimal BasePrice { get; set; }
            [DataMember]
            [JsonRequired]
            public decimal Discount { get; set; }
            [DataMember]
            [JsonRequired]
            public decimal Deposit { get; set; }
            [DataMember]
            [JsonRequired]
            public decimal TotalCost { get; set; }
            [DataMember]
            [JsonRequired]
            public OrderTypeEnum OrderType { get; set; }
            [DataMember]
            [JsonRequired]
            public PricingCategoryEnum PricingCategory { get; set; }
            [DataMember]
            public string Comment { get; set; }

        }

    }


}