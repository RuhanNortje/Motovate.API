using Newtonsoft.Json;
using Swashbuckle.Swagger;
using SWP_API.BL;
using SWP_API.BL.Features;
using SWP_API.HashDashApi;
using SWP_API.HashDashApi.ApiClasses.RequestObjects;
using SWP_API.HashDashApi.ApiClasses.ResponseObjects;
using SWP_API.IXApi;
using SWP_API.IXApi.APIClasses;
using SWP_API.IXApi.RequestObjects;
using SWP_API.IXApi.ResponseObjects;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.Models.CustomeDto;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using static SWP_API.Models.LeadsDto;

namespace SWP_API.Controllers
{
    public class QuotesController : ApiController
    {
        #region(HashDash)
        [ResponseType(typeof(HashDashUpdateQuoteResponse))]
        [HttpPost]
        [Authorize]
        public async Task<IHttpActionResult> SendQuoteUpdateToHashDash([FromBody] HashDashUpdateQuoteRequest request)
        {
            try
            {
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Quotes", "SendQuoteUpdateToHashDash", IntegrationID, request);

                if (!logResponse.IsSuccess)
                {
                    switch (logResponse.HttpStatusCode)
                    {
                        case HttpStatusCode.BadRequest:
                            return BadRequest(logResponse.FriendlyErrorMessage);
                        case HttpStatusCode.InternalServerError:
                            return InternalServerError();
                        default:
                            return InternalServerError();
                    }
                }

                var log = logResponse.log;
                #endregion
                if (log?.ID > 0)
                {
                    HashDashUpdateQuoteResponse response = new HashDashUpdateQuoteResponse() { IsWebCallSuccess = false };
                    DealerDto dealerDto;
                    using (var dealerLogic = new DealerLogic())
                    using (var swpapilogLogic = new SWP_API_LogLogic())
                    {
                        dealerDto = await dealerLogic.GetByDealerCode(request.HashDashUpdateQuote.DealerCode.ToInt());
                        if (dealerDto?.DEALER_ID <= 0)
                        {
                            response.HttpStatusCode = HttpStatusCode.BadRequest;
                            response.FriendlyErrorMessage = $@"Dealer with code {request.HashDashUpdateQuote.DealerCode} not found.";

                            log.FullResponse = JsonConvert.SerializeObject(response);
                            log.HadError = true;
                            log = (await swpapilogLogic.UpdateAsync(new Shared.RequestObjects.UpdateRequest<SWP_API_LogDto>(log.ID, log))).Item;

                            return BadRequest(log.FullResponse);
                        }


                        HashDashSubmitter submitter = new HashDashSubmitter(dealerDto.DEALER_ID);
                        HashDashUpdateQuoteResponse hashdashResponse = await submitter.SubmitQuoteUpdateToHashDash(request);

                        if (hashdashResponse.IsWebCallSuccess)
                        {
                            response.IsWebCallSuccess = true;
                            if (hashdashResponse.success)
                            {
                                response = hashdashResponse;
                                response.SuccessMessage = $@"Successfully updated quote {response.data.QuoteNo} for client {response.data.ClientID} on HashDash.";
                                log.HadError = false;
                            }
                            else
                            {
                                response.FriendlyErrorMessage = hashdashResponse.message;
                                log.HadError = true;
                            }
                        }
                        else
                        {
                            log.HadError = true;
                            response.FriendlyErrorMessage = hashdashResponse.message;
                        }

                        log.FullResponse = JsonConvert.SerializeObject(hashdashResponse);
                        log = (await swpapilogLogic.UpdateAsync(new Shared.RequestObjects.UpdateRequest<SWP_API_LogDto>(log.ID, log))).Item;


                    }

                    return Ok(response);
                }
                else
                {
                    ErrorHandler.LogMessage("Failed to save log for generateQuoteForHashDash.");
                    return InternalServerError();

                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }


        [ResponseType(typeof(HashDashCreateQuoteResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> GenerateQuoteForHashDash([FromBody] HashDashCreateQuoteRequest request)
        {
            try
            {
                string DealDocumentationDirectory = ConfigurationManager.AppSettings["DealDocumentationDirectory"];
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Quotes", "GenerateQuoteForHashDash", IntegrationID, request);

                if (!logResponse.IsSuccess)
                {
                    switch (logResponse.HttpStatusCode)
                    {
                        case HttpStatusCode.BadRequest:
                            return BadRequest(logResponse.FriendlyErrorMessage);
                        case HttpStatusCode.InternalServerError:
                            return InternalServerError();
                        default:
                            return InternalServerError();
                    }
                }

                var log = logResponse.log;
                #endregion
                if (log?.ID > 0)
                {
                    HashDashCreateQuoteResponse response = new HashDashCreateQuoteResponse();
                    DealerDto dealerDto = null;
                    UserDto userDto = null;
                    ContactDto contactDto = null;
                    QuoteDto quoteDto = null;
                    #region(Dealer Details Check)
                    using (var dealerLogic = new DealerLogic())
                    {
                        dealerDto = await dealerLogic.GetByDealerCode((int)request.Dealer.dealerCode);
                        if (dealerDto == null)
                        {
                            return BadRequest($@"Dealer with details {request.Dealer.dealerCode} not found.");
                        }
                    }
                    #endregion

                    #region (User Details Check)
                    using (var titleLogic = new TitleLogic())
                    using (var userLogic = new UserLogic())
                    {
                        response.User = new BaseActionRespnse();
                        try
                        {

                            userDto = await userLogic.GetByHashDashIDandDealerID(request.User.HD_User_ID, dealerDto.DEALER_ID);
                            if (userDto == null)
                            {
                                //Try and create the user if not found
                                userDto = new UserDto()
                                {
                                    DEALER_ID = dealerDto.DEALER_ID,
                                    USER_ID = request.User.USER_ID,
                                    TITLE = $@"{request.User.TITLE}.",
                                    FIRST_NAME = request.User.FIRST_NAME,
                                    LAST_NAME = request.User.LAST_NAME,
                                    CELLPHONE = request.User.CELLPHONE,
                                    EMAIL_ADDRESS = request.User.EMAIL_ADDRESS,
                                    IDNUMBER = request.User.IDNUMBER,
                                    HD_ID = request.User.HD_User_ID,
                                    ROLE_CODE = $@"{request.User.UserRole}",
                                    DELETED_YN = "N",
                                    ACTIVE_YN = "Y",
                                    LAST_CHANGE = DateTime.Now,
                                    LAST_CHANGE_BY = "MOTM_API",
                                    DEPARTMENT = $@"{request.User.Department}",
                                    MASTER_USER_YN = "N",
                                    SALES_MANAGER_YN = "N",
                                    SALES_EXEC_YN = "N",
                                    STOCK_CONTROLLER_YN = "N",
                                    REMINDERS_YN = "N",
                                    DP_YN = "N",
                                    IdTitle = (await titleLogic.GetByAbbreviation($@"{request.User.TITLE}."))?.IdTitle,
                                    PASSWORD = PasswordGenerator.GenerateRandomPassword(6)
                                };

                                userDto = userLogic.SetUserPropertiesFromRole(userDto);
                                userDto = (await userLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<UserDto>(userDto))).Item;

                                if (userDto?.ID > 0)
                                {
                                    response.User.Action = HashDashCusDto.ActionTaken.created;


                                }
                                else
                                {
                                    response.User.Action = HashDashCusDto.ActionTaken.error;
                                    response.User.errorMessage = $@"Failed to create {request.User.USER_ID}";
                                }
                            }
                            else
                            {
                                userDto.FIRST_NAME = request.User.FIRST_NAME;
                                userDto.LAST_NAME = request.User.LAST_NAME;
                                userDto.CELLPHONE = request.User.CELLPHONE;
                                userDto.EMAIL_ADDRESS = request.User.EMAIL_ADDRESS;
                                userDto.IDNUMBER = request.User.IDNUMBER;
                                userDto.DEPARTMENT = $@"{request.User.Department}";
                                userDto.LAST_CHANGE = DateTime.Now;
                                userDto.LAST_CHANGE_BY = "MOTM_API";

                                userDto = (await userLogic.UpdateAsync(new Shared.RequestObjects.UpdateRequest<UserDto>(userDto.ID, userDto))).Item;

                                response.User.Action = HashDashCusDto.ActionTaken.updated;
                            }
                            response.User.MOTMReferenceNo = userDto.USER_ID;
                            response.User.MOTMReferenceID = userDto.ID.ToString();

                            if(response.User.Action == HashDashCusDto.ActionTaken.error)
                            {
                                return BadRequest(JsonConvert.SerializeObject(response));
                            }
                        }
                        catch (Exception ex)
                        {
                            response.User.Action = HashDashCusDto.ActionTaken.error;
                            response.User.errorMessage = $@"Failed to process user information. Error: {ex.Message} - {ex.InnerException}";
                            response.ProcessStatus = "Failed";
                            return BadRequest(JsonConvert.SerializeObject(response));
                        }
                    }
                    #endregion

                    #region(Contact Details Check)
                    using (var contactLogic = new ContactLogic())
                    using (var contactUsersLogic = new ContactUserLogic())
                    using (var registerLogic = new RegisterLogic())
                        using(var titleLogic = new TitleLogic())
                    {
                        response.Contact = new BaseActionRespnse();
                        try
                        {
                            ContactUserDto contactUserDto = null;
                            contactDto = await contactLogic.GetByHashDashIDandDealerID(request.Contact.HD_Contact_ID, dealerDto.DEALER_ID);
                            if (contactDto == null)
                            {
                                //Try and create the user if not found
                                contactDto = new ContactDto()
                                {
                                    DEALER_ID = dealerDto.DEALER_ID,
                                    TITLE = $@"{request.Contact.TITLE}.",
                                    FIRST_NAME = request.Contact.FIRST_NAME,
                                    LAST_NAME = request.Contact.LAST_NAME,
                                    MOBILE = request.Contact.MOBILE,
                                    EMAIL = request.Contact.EMAIL,
                                    ID_NUMBER = request.Contact.ID_NUMBER,
                                    HD_ID = request.Contact.HD_Contact_ID,
                                    IsLicenseCardScanned = false,
                                    ID_TYPE = $@"{request.Contact.ID_Type}",
                                    TELW = request.Contact.TELW,
                                    TELH = request.Contact.TELH,
                                    STREET_ADDRESS_1 = request.Contact.STREET_ADDRESS_1,
                                    SUBURB = request.Contact.SUBURB,
                                    CITY = request.Contact.CITY,
                                    STREET_CODE = request.Contact.STREET_CODE,
                                    POSTAL_ADDRESS_1 = request.Contact.POSTAL_ADDRESS_1,
                                    POSTAL_SUBURB = request.Contact.POSTAL_SUBURB,
                                    POSTAL_CODE = request.Contact.POSTAL_CODE,
                                    General_Info_Communication = request.Contact.General_Info_Communication == true ? "Y" : "N",
                                    Promotional_Info_Communication = request.Contact.Promotional_Info_Communication == true ? "Y" : "N",
                                    CONTACT_ACTIVE_YN = "Y",
                                    DATE_CREATED = DateTime.Now,
                                    DATE_MODIFIED = DateTime.Now,
                                    CREATED_BY = userDto.USER_ID,
                                    MODIFIED_BY = userDto.USER_ID,
                                    IdTitle = (await titleLogic.GetByAbbreviation($@"{request.Contact.TITLE}."))?.IdTitle,
                                    IdCreatedBy = userDto.ID,
                                    INTERNET_ACCESS = "None"
                                };

                                //Validate contact existance
                                var foundContact = await contactLogic.VerifyIfContactExist(contactDto);
                                if (foundContact == null)
                                {
                                    //Safe to create
                                    contactDto.CONTACT_NO = (await registerLogic.GetNextRegisterNumberByDealerIdAndFlag(dealerDto.DEALER_ID, "C", null)).NEXT_NUMBER;
                                    contactDto = (await contactLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<ContactDto>(contactDto))).Item;

                                    if (contactDto?.ID > 0)
                                    {
                                        //Add contact user
                                        contactUserDto = new ContactUserDto()
                                        {
                                            DEALER_ID = dealerDto.DEALER_ID,
                                            CONTACT_NO = (int)contactDto.CONTACT_NO,
                                            USER_ID = userDto.USER_ID,
                                            IdUser = userDto.ID,
                                            IdContact = contactDto.ID
                                        };
                                        contactUserDto = (await contactUsersLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<ContactUserDto>(contactUserDto))).Item;
                                        if (contactUserDto?.ID <= 0)
                                        {
                                            response.Contact.Action = HashDashCusDto.ActionTaken.error;
                                            response.Contact.errorMessage = $@"Failed to create contact user. ContactUserJson:{JsonConvert.SerializeObject(contactUserDto)}";
                                            response.ProcessStatus = "Failed";
                                        }
                                        else
                                        {
                                            response.Contact.Action = HashDashCusDto.ActionTaken.created;
                                        }
                                    }
                                    else
                                    {
                                        response.Contact.Action = HashDashCusDto.ActionTaken.error;
                                        response.Contact.errorMessage = $@"Failed to create contact. ContactJson:{JsonConvert.SerializeObject(contactDto)}";
                                        response.ProcessStatus = "Failed";
                                    }




                                }
                                else
                                {
                                    if (foundContact.HD_ID.IsNullOrWhitespace())
                                    {
                                        //Validate if the user is still the same or do we need a transfer
                                        List<ContactUserDto> sharedContactUsers = await contactUsersLogic.GetByContactId(foundContact.ID);
                                        if (sharedContactUsers?.Any(x => x.IdUser == userDto.ID) == false)
                                        {
                                            //No transfer add to share list in contact users
                                            //if (await contactLogic.TransferContacts(dealerDto.DEALER_ID, contactUserDto.USER_ID, userDto.USER_ID, contactDto))
                                            //{
                                            //    response.Contact.Action = HashDashCusDto.ActionTaken.transfer;
                                            //    //Assign HD_ID to contact
                                            //    contactDto.HD_ID = request.Contact.HD_Contact_ID;
                                            //    contactDto.DATE_MODIFIED = DateTime.Now;
                                            //    contactDto.MODIFIED_BY = "MOTM_API";
                                            //    contactDto = (await contactLogic.UpdateAsync(new Shared.RequestObjects.UpdateRequest<ContactDto>(contactDto.ID, contactDto))).Item;
                                            //}
                                            //else
                                            //{
                                            //    response.Contact.Action = HashDashCusDto.ActionTaken.error;
                                            //    response.Contact.errorMessage = $@"Failed to complete contact transfer from {contactUserDto.USER_ID} to {userDto.USER_ID}. CU_ID:{contactUserDto.ID}";
                                            //    response.ProcessStatus = "Failed";
                                            //}

                                            //Share this contact 
                                            //Add contact user
                                            ContactUserDto sharedContactUserDto = new ContactUserDto()
                                            {
                                                DEALER_ID = dealerDto.DEALER_ID,
                                                CONTACT_NO = (int)foundContact.CONTACT_NO,
                                                USER_ID = userDto.USER_ID,
                                                IdUser = userDto.ID,
                                                IdContact = foundContact.ID
                                            };
                                            sharedContactUserDto = (await contactUsersLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<ContactUserDto>(sharedContactUserDto))).Item;
                                            if (sharedContactUserDto?.ID <= 0)
                                            {
                                                response.Contact.Action = HashDashCusDto.ActionTaken.error;
                                                response.Contact.errorMessage = $@"Failed to share this contact with user {userDto.USER_ID}. ContactUserJson:{JsonConvert.SerializeObject(sharedContactUserDto)}";
                                                response.ProcessStatus = "Failed";
                                            }
                                            else
                                            {
                                                response.Contact.Action = HashDashCusDto.ActionTaken.updated;
                                            }
                                        }
                                       
                                        contactDto = foundContact;
                                        contactDto.HD_ID = request.Contact.HD_Contact_ID;
                                        contactDto = (await contactLogic.UpdateAsync(new Shared.RequestObjects.UpdateRequest<ContactDto>(contactDto.ID, contactDto))).Item;
                                        if(contactDto?.ID <= 0)
                                        {
                                            response.Contact.Action = HashDashCusDto.ActionTaken.error;
                                            response.Contact.errorMessage = $@"Failed to update contact with HD_ID {contactDto.HD_ID}";
                                            response.ProcessStatus = "Failed";
                                        }
                                        else
                                        {
                                            response.Contact.Action = HashDashCusDto.ActionTaken.updated;
                                        }


                                    }
                                    else
                                    {
                                        response.Contact.Action = HashDashCusDto.ActionTaken.error;
                                        response.Contact.errorMessage = $@"Already found a contact with the same credentials. HD_ID: {foundContact.HD_ID}. FoundContactJson:{JsonConvert.SerializeObject(foundContact)}";
                                        response.ProcessStatus = "Failed";
                                      
                                    }
                                }



                            }
                            else
                            {
                                //contactDto.FIRST_NAME = request.User.FIRST_NAME;
                                //contactDto.LAST_NAME = request.User.LAST_NAME;
                                //contactDto.MOBILE = request.User.CELLPHONE;
                                //contactDto.EMAIL = request.User.EMAIL_ADDRESS;
                                //contactDto.ID_NUMBER = request.User.IDNUMBER;
                                //contactDto.DATE_MODIFIED = DateTime.Now;
                                //contactDto.MODIFIED_BY = "MOTM_API";

                                //contactDto = (await contactLogic.UpdateAsync(new Shared.RequestObjects.UpdateRequest<ContactDto>(contactDto.ID, contactDto))).Item;

                                //response.Contact.Action = HashDashCusDto.ActionTaken.updated;
                                response.Contact.Action = HashDashCusDto.ActionTaken.found;
                            }
                            response.Contact.MOTMReferenceNo = contactDto.CONTACT_NO.ToString();
                            response.Contact.MOTMReferenceID = contactDto.ID.ToString();

                            if(response.Contact.Action == HashDashCusDto.ActionTaken.error)
                            {
                                return BadRequest(JsonConvert.SerializeObject(response));
                            }
                        }
                        catch (Exception ex)
                        {
                            response.Contact.Action = HashDashCusDto.ActionTaken.error;
                            response.Contact.errorMessage = $@"Failed to process contact information. Error: {ex.Message} - {ex.InnerException}";
                            response.ProcessStatus = "Failed";
                            return BadRequest(JsonConvert.SerializeObject(response));
                        }
                    }

                    #endregion

                    #region(Quote Details)
                    using (var quoteLogic = new QuoteLogic())
                    using (var registerLogic = new RegisterLogic())
                    using (var paramLogic = new ParamsAPILogic())
                    {

                        response.IxStock = new BaseActionRespnse();
                        response.Quote = new QuoteReponseDetail();
                        Vehicles ixStockVehicle = new Vehicles();
                        //Check if we have a stock ix quote or normal quote
                        if (!request.IxStock.vin.IsNullOrWhitespace() && !request.IxStock.stockCode.IsNullOrWhitespace())
                        {

                            //Get Params for the integration
                            List<ParamsApiDto> paramsLst = await paramLogic.GetAllParamsForDealerByCategory(dealerDto.DEALER_ID, "IX");
                            var UseIX = paramsLst.FirstOrDefault(x => x.CODE == "Use_IX")?.PARAM_VALUE == "Y" ? true : false;
                            var URL = paramsLst.FirstOrDefault(x => x.CODE == "URL")?.PARAM_VALUE ?? "";
                            var Username = paramsLst.FirstOrDefault(x => x.CODE == "Username")?.PARAM_VALUE ?? "";
                            var Password = paramsLst.FirstOrDefault(x => x.CODE == "Password")?.PARAM_VALUE ?? "";


                            if (UseIX)
                            {
                                IXApiSubmitter ixSubmitter = new IXApiSubmitter();
                                GetFeedRequest ixRequest = new GetFeedRequest();
                                ixRequest.URL = URL;
                                ixRequest.Username = Username;
                                ixRequest.Password = Password;
                                ixRequest.vin = request.IxStock.vin;
                                ixRequest.StockNo = request.IxStock.stockCode;

                                ixStockVehicle = await ixSubmitter.GetVehicleFromFeed(ixRequest);
                                if (ixStockVehicle == null)
                                {
                                    response.IxStock.Action = HashDashCusDto.ActionTaken.error;
                                    response.IxStock.errorMessage = $@"Failed to retrieve IX vehicle from stock feed using vin:{ixRequest.vin} - stock no: {ixRequest.StockNo}.";
                                }
                                else
                                {
                                    response.IxStock.Action = HashDashCusDto.ActionTaken.found;
                                    response.IxStock.MOTMReferenceID = ixStockVehicle.vehicleStockID;
                                    response.IxStock.MOTMReferenceNo = ixStockVehicle.stockCode;
                                }
                            }
                            else
                            {
                                response.IxStock.Action = HashDashCusDto.ActionTaken.error;
                                response.IxStock.errorMessage = $@"IX not implemented.";
                            }
                        }
                        else
                        {
                            response.IxStock.Action = HashDashCusDto.ActionTaken.notUsed;
                        }

                        if (response.IxStock.Action == HashDashCusDto.ActionTaken.found || response.IxStock.Action == HashDashCusDto.ActionTaken.notUsed)
                        {
                            quoteDto = new QuoteDto()
                            {
                                DEALER_ID = dealerDto.DEALER_ID,
                                CONTACT_NO = (int)contactDto.CONTACT_NO,
                                QUOTE_NO = (await registerLogic.GetNextRegisterNumberByDealerIdAndFlag(dealerDto.DEALER_ID, "Q", null)).NEXT_NUMBER,
                                REG_IN_COMPANYNAME_YN = "N",
                                VALID_UNTIL = DateTime.Now,
                                DATE_CREATED = DateTime.Now,
                                CREATED_BY = userDto.USER_ID,
                                DATE_UPDATED = DateTime.Now,
                                UPDATED_BY = userDto.USER_ID,
                                PRICE_DATE = DateTime.Now,
                                PRICE_CATEGORY_ID = 0,//(int)request.Quote.PricingCategory,
                                //ORDER_TYPE_ID = (int)request.Quote.OrderType,
                                //BRAND = request.Quote.BRAND,
                                //MODEL_CODE = request.Quote.MODEL_CODE,
                                //SERIES_CODE = request.Quote.SERIES_CODE,
                                //MODEL_YEAR = request.Quote.MODEL_YEAR.ToInt(),
                                //MODEL_DESC = request.Quote.MODEL_DESC,
                                //SERIES_DESC = request.Quote.SERIES_DESC,
                                //VIN_NO = request.Quote.VIN_NO,
                                //ENGINE_NO = request.Quote.ENG_NO,
                                //EXT_COLOUR_CODE = request.Quote.COLOUR_CODE,
                                //EXT_COLOUR_DESC = request.Quote.COLOUR_DESC,
                                INT_TRIM_CODE = "",
                                INT_TRIM_DESC = "",
                                //STOCK_NO = request.Quote.STOCK_NO,
                                //REG_NO = request.Quote.REG_NO,
                                IdContact = contactDto.ID,
                                IdDriver = contactDto.ID,
                                IdUser = userDto.ID,
                                DELETED_YN = "N",
                                VEHICLE_PRICE = 0,// request.Quote.BasePrice,
                                DISCOUNT_AMOUNT = 0,// request.Quote.Discount,
                                DEPOSIT_AMOUNT = 0,// request.Quote.Deposit,
                                VEHICLE_COST = 0,// request.Quote.TotalCost,
                                NOTES = "Created from hashdash",// request.Quote.Comment,
                                STATUS = QuoteStatusEnum.QuoteSaved.Description(),
                                DEAL_NUMBER = 0,
                                BODY_CODE = "",
                                PACKAGE_PRICE = 0,
                                SUNDRIES = 0,
                                LICENCE_AND_REG_FEE = 0,
                                MANUF_FITTED_OPTIONS = 0,
                                DEALER_ADDED_OPTIONS = 0,
                                VAP_OPTIONS = 0,
                                DISCOUNT_PERC = 0,
                                DEPOSIT_PERC = 0,
                                RESIDUAL_AMOUNT = 0,
                                RESIDUAL_PERC = 0,
                                FUTURE_DEPOSIT_AMOUNT = 0,
                                FUTURE_DEPOSIT_PERC = 0,
                                EXTRA_CASH_DEPOSIT = 0,
                                TRADEIN_EQUITY = 0,
                                TOTAL_VAT_AMOUNT = 0,
                                DISC_AUTH_NEEDED_YN = "N",
                                QUOTE_AUTH_NEEDED_YN = "N",
                                OTP_AUTH_NEEDED_YN = "N",
                                CHASSISNO_LOOKEDUP_YN = "N",
                                STOCKNO_LOOKEDUP_YN = "N",
                                QUOTE_PRINT_COUNT = 0,
                                OTP_PRINT_COUNT = 0,
                                OTP_SIGNED_YN = "N",
                                CAR_SOLD_YN = "N",
                                CAR_DELIVERED_YN = "N",
                                TOTAL_VEHICLE_COST_EX_TAX = 0,
                                SELL_TO_COMPANY_YN = "N",
                                QUICK_QUOTE_YN = "N",
                                PNA_OPTIONS = 0,
                                LOCAL_PRICE = 0,
                                LOCAL_PRINCIPAL_DEBT = 0,
                                NOTE_TOP_YN = "N",
                                IsVinQuote = false,
                                IsStockQuote = false,
                                MM_QUOTE_YN = "N"
                            };


                            if (response.IxStock.Action == HashDashCusDto.ActionTaken.found)
                            {
                                quoteDto = await MapIXStockToQuote(quoteDto, ixStockVehicle, dealerDto);
                            }

                            quoteDto = (await quoteLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<QuoteDto>(quoteDto))).Item;
                            if (quoteDto?.ID > 0)
                            {
                                response.Quote.Action = HashDashCusDto.ActionTaken.created;
                                response.Quote.MOTMReferenceNo = quoteDto.QUOTE_NO.ToString();
                                response.Quote.MOTMReferenceID = quoteDto.ID.ToString();

                                response.Quote.QuoteDocument = new QuoteDocumentResponseDetails();
                                response.Quote.QuoteDocument.MOTMReferenceNo = quoteDto.QUOTE_NO.ToString();
                                response.Quote.QuoteDocument.MOTMReferenceID = quoteDto.ID.ToString();  
                                PdfGenerator pdfGenerator = new PdfGenerator();
                                var quoteXmlDoc = await pdfGenerator.CreateXmlDocumentForAutoQuoteCreate(quoteDto, dealerDto, contactDto, userDto, DealDocumentationDirectory);

                                if (quoteXmlDoc == null)
                                {
                                    response.Quote.QuoteDocument.Action = HashDashCusDto.ActionTaken.error;
                                    response.Quote.QuoteDocument.errorMessage = "Failed to create quote xml document.";
                                    response.ProcessStatus = "Failed";
                                }
                                else
                                {
                                    var pdfResponse = await quoteLogic.ProcessAndReturnQuoteDocument(quoteDto, DocumentTypeEnum.Quote, quoteXmlDoc, DealDocumentationDirectory);
                                    if (pdfResponse.IsSuccess)
                                    {
                                        response.Quote.QuoteDocument.Action = HashDashCusDto.ActionTaken.created;
                                        response.Quote.QuoteDocument.PhysicalDocument = pdfResponse.PhysicalDocument;
                                        response.ProcessStatus = "Success";
                                    }
                                    else
                                    {
                                        response.Quote.QuoteDocument.Action = HashDashCusDto.ActionTaken.error;
                                        response.Quote.QuoteDocument.errorMessage = pdfResponse.FriendlyErrorMessage;
                                        response.ProcessStatus = "Failed";
                                    }
                                }

                                var baseUrl = (await paramLogic.GetDealerParamsByCategoryCode(dealerDto.DEALER_ID, "HashDash", "Quote_Referral_Link_Base", true))?.PARAM_VALUE ?? "";
                                if (!baseUrl.IsNullOrWhitespace())
                                    response.Quote.ReferralLink = $@"{baseUrl}?id={contactDto.ID}&quoteid={quoteDto.ID}&ValidateUser=MOTM_API";
                            }
                        }
                        else
                        {
                            response.Quote.Action = HashDashCusDto.ActionTaken.error;
                            response.Quote.errorMessage = "IX stock provided but could not retrieve vehicle from feed. Quote not created.";
                            response.ProcessStatus = "Failed";
                        }
                    }
                    #endregion

                    return Ok(response);
                }
                else
                {
                    ErrorHandler.LogMessage("Failed to save log for generateQuoteForHashDash.");
                    return InternalServerError();

                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }

        private async Task<QuoteDto> MapIXStockToQuote(QuoteDto Quote, Vehicles stockItem, DealerDto dealerDto)
        {

            using (var registerLogic = new RegisterLogic())
            using (var lookupLogic = new LookupLogic())
            {
                Quote.STOCK_NO = stockItem.stockCode;
                Quote.MM_CODE = stockItem.mmCode;
                Quote.VIN_NO = stockItem.vin;
                Quote.ENGINE_NO = stockItem.engineNo;
                string ColourCode = "";

                var registerDto = (await registerLogic.GetNextRegisterNumberByDealerIdAndFlag(Quote.DEALER_ID, "O", null));
                if (registerDto != null)
                {
                    ColourCode = $@"CUS{registerDto.NEXT_NUMBER}";

                }
                Quote.BRAND = stockItem.make;
                Quote.SERIES_CODE = "";
                Quote.SERIES_DESC = stockItem.model;
                Quote.MODEL_CODE = "";
                Quote.MODEL_DESC = stockItem.description;

                var orderTypeCode = stockItem.department;
                var orderTypeLookup = await lookupLogic.GetByCategoryAndDescription("OrderType", orderTypeCode);
                if (orderTypeLookup != null)
                {
                    Quote.ORDER_TYPE_ID = orderTypeLookup.ID;
                }

                try
                {
                    Quote.MILEAGE = Convert.ToInt32(stockItem.mileage.ConvertToDecimalInvariant()).ToString() ?? "0";
                }
                catch (Exception)
                {
                }
                Quote.MODEL_YEAR = stockItem.year.ToInt();

                //IX pricing is including vat so we have to devat
                decimal convertedTax = $@"1.{dealerDto.LOCAL_TAX_RATE}".ConvertToDecimalInvariant();
                Quote.VEHICLE_PRICE = Convert.ToDecimal(stockItem.price.ConvertToDecimalInvariant() / convertedTax);

                Quote.REG_NO = stockItem.registration;
                Quote.EXT_LAC_CODE = ColourCode;
                Quote.EXT_LAC_DESC = stockItem.colour;
                Quote.EXT_COLOUR_PRICE = 0;
                Quote.EXT_COLOUR_CODE = ColourCode;
                Quote.EXT_COLOUR_DESC = stockItem.colour;
                Quote.IsStockQuote = true;
                Quote.IsIXQuote = true;
                Quote.IX_DealerID = stockItem.clientID.ToInt();
                Quote.EXT_PICNAME = stockItem.primaryImage;

                return Quote;
            }
        }
        #endregion

    }
}
