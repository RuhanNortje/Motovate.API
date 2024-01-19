using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SWP_API.DAL;
using SWP_API.IXApi.APIClasses;
using static SWP_API.Models.CustomeDto.HashDashCusDto;
using static SWP_API.Models.QuoteDtoMapper;

namespace SWP_API.Models.CustomeDto
{
    [DataContract(Namespace = "SWP_API.Models.CustomeDto", Name = "HashDashCusDto")]

    [KnownType(typeof(HashDashCusDto))]
    public class HashDashCusDto
    {

        public enum ActionTaken
        {
            created = 1,
            updated = 2,
            deleted = 3,
            found = 4,
            error = 5,
            transfer = 6,
            notUsed = 7
        }
    }

    public static class LeadsDtoMapper
    {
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


    }
    #region(Custom)
    #region(Classes)

    public class BaseActionRespnse
    {
    
        public ActionTaken Action { get; set; }

        public string MOTMReferenceNo { get; set; }

        public string MOTMReferenceID { get; set; }

        public string errorMessage { get; set; }

    }
    public class QuoteDocumentResponseDetails: BaseActionRespnse
    {
        public byte[] PhysicalDocument { get; set; }
    }
    public class QuoteReponseDetail : BaseActionRespnse
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public string ReferralLink { get; set; }

        [DataMember] public QuoteDocumentResponseDetails QuoteDocument { get; set; }

    }
    #endregion
    #region(Responses)
    public class HashDashCreateQuoteResponse
    {
        [DataMember]
        public QuoteReponseDetail Quote { get; set; }
        [DataMember]
        public BaseActionRespnse Contact { get; set; }
        [DataMember]
        public BaseActionRespnse User { get; set; }
        [DataMember]
        public BaseActionRespnse IxStock { get; set; }
        [DataMember]
        public string ProcessStatus { get; set; }

    }
    #endregion
    #region(Requests)
    public class HashDashCreateQuoteRequest
    {
        [DataMember]
        [JsonRequired]
        public HashDashDealerDto Dealer { get; set; }
        [DataMember]
        [JsonRequired]
        public HashDashUserDto User { get; set; }
        [DataMember]
        [JsonRequired]
        public HashDashContactDto Contact { get; set; }
        [DataMember]
        [JsonRequired]
        public HashDashIXStock IxStock { get; set; }
        //[DataMember]
        //[JsonRequired]
        //public HashDashQuoteDto Quote { get; set; }

    }

    #endregion

    #endregion
}
