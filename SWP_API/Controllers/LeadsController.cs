using Newtonsoft.Json;
using Swashbuckle.Swagger;
using SWP_API.BL;
using SWP_API.DAL;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.MuleSoft;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using static SWP_API.Models.LeadsDto;
using SWP_API.HashDashApi;
using SWP_API.HashDashApi.ApiClasses.RequestObjects;
using SWP_API.Shared.Enums;
using SWP_API.HashDashApi.ResponseObjects;

namespace SWP_API.Controllers
{
    [Authorize]
    [RoutePrefix("api/Leads")]
    public class LeadsController : ApiController
    {
        [ResponseType(typeof(LeadsResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> SubmitLead([FromBody] LeadsRequest request)
        {
            try
            {
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if (integrationClient == null)
                {
                    return BadRequest("Could not retrieve a valid integration client.");
                }

                request.Integration_Company = integrationClient.INTEGRATION_COMPANY;

                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<LeadsRequest>.ValidateObj(request, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(request);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Leads",
                    Controller_Function = "SubmitLead",
                    From_IdIntegration = IntegrationID, //RequestContext.Principal.Identity.Name.ToInt(),
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    LeadsLogic logic = new LeadsLogic();
                    LeadsResponse response = await logic.SubmitLead(request);


                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Lead_ID:{response.SWP_Lead_ID}";
                    log = await SharedMethods.DoAPILog(log);

                    return Ok(response);
                }
                else
                {
                    return InternalServerError();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }


        [ResponseType(typeof(LeadsResponseHashDash))]
        [HttpPost]
        public async Task<IHttpActionResult> SubmitLeadHashDash([FromBody] LeadsRequestHashDash request)
        {
            try
            {
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if (integrationClient == null)
                {
                    return BadRequest("Could not retrieve a valid integration client.");
                }

                request.Integration_Company = integrationClient.INTEGRATION_COMPANY;

                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<LeadsRequestHashDash>.ValidateObj(request, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(request);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Leads",
                    Controller_Function = "SubmitLead",
                    From_IdIntegration = IntegrationID, //RequestContext.Principal.Identity.Name.ToInt(),
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    LeadsLogic logic = new LeadsLogic();
                    LeadsResponseHashDash response = await logic.SubmitLead(request);


                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|Lead_ID:{response.Lead_ID}|Contact_ID:{response.Contact_ID}";
                    log = await SharedMethods.DoAPILog(log);

                    return Ok(response);
                }
                else
                {
                    return InternalServerError();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }

        [ResponseType(typeof(LeadsResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> SubmitLeadSalesForce([FromBody] LeadsRequestSalesForce request)
        {
            try
            {
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if (integrationClient == null)
                {
                    return BadRequest("Could not retrieve a valid integration client.");
                }

                request.Integration_Company = integrationClient.INTEGRATION_COMPANY;

                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<LeadsRequestSalesForce>.ValidateObj(request, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(request);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Leads",
                    Controller_Function = "SubmitLead",
                    From_IdIntegration = IntegrationID, //RequestContext.Principal.Identity.Name.ToInt(),
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    LeadsLogic logic = new LeadsLogic();
                    LeadsResponse response = await logic.SubmitLead(request);


                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Lead_ID:{response.SWP_Lead_ID}";
                    log = await SharedMethods.DoAPILog(log);

                    return Ok(response);
                }
                else
                {
                    return InternalServerError();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }

        [ResponseType(typeof(LeadsResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> SubmitCarsLead([FromBody] LeadCarsRequest request)
        {
            try
            {
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if (integrationClient == null)
                {
                    return BadRequest("Could not retrieve a valid integration client.");
                }

                request.Integration_Company = integrationClient.INTEGRATION_COMPANY;

                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<LeadCarsRequest>.ValidateObj(request, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(request);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Leads",
                    Controller_Function = "SubmitLead",
                    From_IdIntegration = IntegrationID, //RequestContext.Principal.Identity.Name.ToInt(),
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    using (var dealerLogic = new DealerLogic())
                    using (var paramAPIlogic = new ParamsAPILogic())
                    using (var logic = new LeadsLogic())
                    {

                        var param = await paramAPIlogic.GetDealerParamsByCategoryCode(request.Dealer_ID, "Cars.co.za", "USE_CARS_CO_ZA");

                        var use_service = param?.PARAM_VALUE == "Y" ? true : false;

                        param = await paramAPIlogic.GetDealerParamsByCategoryCode(request.Dealer_ID, "Cars.co.za", "USE_AUTOALLOCATE_LEADS");

                        var use_autoallocate = param?.PARAM_VALUE == "Y" ? true : false;

                        if (!use_service)
                        {
                            log.FullResponse = $@"Status:False|Message:Service not enabled for this dealer";
                            log = await SharedMethods.DoAPILog(log);

                            return Ok(new LeadsResponse() { Status = "Failed", Message = "Service not enabled for this dealer" });
                        }

                        //check if dealer exists
                        var dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = request.Dealer_ID });
                        if (dealer == null)
                        {
                            log.FullResponse = $@"Status:False|Message:Service not enabled for this dealer";
                            log = await SharedMethods.DoAPILog(log);

                            return Ok(new LeadsResponse() { Status = "Failed", Message = "Provided dealer not found" });

                        }

                        if (request.NEW_OR_USED.ToLower() != "new" && request.NEW_OR_USED.ToLower() != "used")
                        {
                            log.FullResponse = $@"Status:False|Message:NEW_OR_USED did not match condition";
                            log = await SharedMethods.DoAPILog(log);

                            return Ok(new LeadsResponse() { Status = "Failed", Message = "Vehicle not stated if NEW or USED " });

                        }
                        request.LEAD_TEXT = request.NEW_OR_USED;

                        var dealergroups = dealerLogic.GetDealerGroups(request.Dealer_ID);
                        //swap dealer id with parent id if we have a dealer group
                        if (dealergroups.Any())
                        {
                            request.sent_to_Dealer = request.Dealer_ID.ToString();

                            request.Dealer_ID = dealergroups.FirstOrDefault().PARENT_ID;

                        }
                        request.LEAD_CategoryDescription = param.CATEGORY + "Lead";

                        LeadsResponse response = await logic.SubmitLead(request);

                        if (response.Status.ToLower() == "success" && use_autoallocate)
                        {
                            var lead = await logic.GetByLeadID(response.SWP_Lead_ID);
                            await logic.AutoAllocateLeads(lead);
                        }

                        log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Lead_ID:{response.SWP_Lead_ID}";
                        log = await SharedMethods.DoAPILog(log);

                        return Ok(response);

                    }

                }
                else
                {
                    return InternalServerError();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }


        [ResponseType(typeof(UpdateLeadResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> UpdateExternalLeadStatus([FromBody] ExternalLeadsStatusUpdateRequest request)
        {
            try
            {
                int IntegrationID = 0;
                string requestString = "";

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Leads",
                    Controller_Function = "UpdateExternalLeadStatus",
                    //From_IdIntegration = RequestContext.Principal.Identity.Name.ToInt(),
                    From_IdIntegration = IntegrationID,
                    FullRequest = requestString,
                });

                IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if (integrationClient == null)
                {
                    log.FullResponse = $@"Could not retrieve a valid integration client. Integration ID: {IntegrationID} - Headers: {Request.Headers} ";
                    log.HadError = true;
                    log = await SharedMethods.DoAPILog(log);

                    return BadRequest("Could not retrieve a valid integration client.");
                }
                else
                {
                    log.From_IdIntegration = IntegrationID;
                    log = await SharedMethods.DoAPILog(log);
                }

                UpdateLeadResponse response = new UpdateLeadResponse() { success = false };

                try
                {
                    string ErrorMessage = "";
                    if (JsonPropertyValidator<ExternalLeadsStatusUpdateRequest>.ValidateObj(request, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(request);
                        log.FullRequest = requestString;
                        log = await SharedMethods.DoAPILog(log);
                    }
                    else
                    {
                        log.FullResponse = $@"Json object validation failed. {ErrorMessage}";
                        log.HadError = true;
                        log = await SharedMethods.DoAPILog(log);
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    log.FullResponse = $@"Unable to serialize json object. {ex.Message}";
                    log.HadError = true;
                    log = await SharedMethods.DoAPILog(log);
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }



                if (log?.ID > 0)
                {
                    //Check who we need to update                    
                    using (var logic = new LeadsLogic())
                    using (var leadSourceLogic = new LeadSourceLogic())
                    using (var dealerLogic = new DealerLogic())
                    {
                        var lead = await logic.GetByLeadID(request.SWP_Lead_ID);
                        if (lead == null)
                        {
                            log.FullResponse = $@"No valid lead found:{request.SWP_Lead_ID}";
                            log = await SharedMethods.DoAPILog(log);

                            return BadRequest($@"No valid lead found.");
                        }

                        var leadSource = await leadSourceLogic.GetByLeadSourceID(lead.IdLeadSource ?? 0);
                        if (leadSource == null)
                        {
                            log.FullResponse = $@"No valid lead source found:{lead.IdLeadSource}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"No lead source found for this lead.");
                        }

                        if (leadSource.Source_Name == "SalesForce")
                        {
                            MuleSoftSubmitter submitter = new MuleSoftSubmitter();
                            UpdateLeadRequest updateLeadRequest = new UpdateLeadRequest();

                            string formattedDealerCode = "";
                            var dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = lead.DEALER_ID });
                            if (dealer == null)
                            {
                                log.FullResponse = $@"Could not retrieve dealer with ID:{lead.DEALER_ID}";
                                log = await SharedMethods.DoAPILog(log);
                                return BadRequest($@"Could not retrieve dealer with ID.");
                            }
                            else
                            {
                                //0000001621
                                int requiredLen = 10;
                                StringBuilder dealerCodeBuilder = new StringBuilder();
                                if (dealer.DEALER_CODE.ToString().Length < requiredLen)
                                {
                                    dealerCodeBuilder.Append('0', requiredLen - dealer.DEALER_CODE.ToString().Length);
                                }
                                dealerCodeBuilder.Append(dealer.DEALER_CODE);
                                formattedDealerCode = dealerCodeBuilder.ToString();
                            }

                            response = await submitter.UpdateLead(new MuleSoft.RequestObjects.UpdateLeadRequest()
                            {
                                DealerID = lead.DEALER_ID,
                                updateLead = new MuleSoft.APIClasses.UpdateLead()
                                {
                                    id = lead.SF_ID,
                                    status = request.Status,
                                    statusreason = request.Reason,
                                    dealercomment = request.Remark,
                                    dealer = formattedDealerCode,
                                    contacteddatetime = lead.DATE_CONTACTED,
                                    allocateddatetime = lead.DATE_ALLOCATED,
                                    orderid = request.Retail_Reg_Reference,
                                    leadnumber = lead.SAP_LEADS_NUMBER
                                }
                            });


                            log.FullResponse = $@"success:{response.success}|Message:{response.FriendlyErrorMessage}|ErrorList:{(response.errorDetails?.Any() == true ? JsonConvert.SerializeObject(response.errorDetails) : response.FriendlyErrorMessage)}";
                            log.HadError = response.hadError;
                            log = await SharedMethods.DoAPILog(log);
                            return Ok(response);

                        }
                        else if (leadSource.Source_Name == "HashDash")
                        {
                            HashDashSubmitter submitter = new HashDashSubmitter(lead.DEALER_ID);
                            UpdateLeadRequest updateLeadRequest = new UpdateLeadRequest();

                            var dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = lead.DEALER_ID });
                            if (dealer == null)
                            {
                                log.FullResponse = $@"Could not retrieve dealer with ID:{lead.DEALER_ID}";
                                log = await SharedMethods.DoAPILog(log);
                                return BadRequest($@"Could not retrieve dealer with ID.");
                            }
                          

                            var hashDashResponse = await submitter.UpdateLead(new HashDashUpdateLeadRequest()
                            {
                                HashDashUpdateLead = new HashDashUpdateLead()
                                {
                                    SWP_DealerCode = dealer.DEALER_CODE,
                                    TITLE = (TitleEnums)Enum.Parse(typeof(TitleEnums), lead.TITLE),
                                    FIRST_NAME = lead.FIRST_NAME,
                                    LAST_NAME = lead.LAST_NAME,
                                    EMAIL_ADDRESS = lead.EMAIL_ADDRESS,
                                    LEAD_CategoryDescription = lead.LEAD_CATEGORIESDESCRIPTION,
                                    LEAD_NUMBER = lead.SAP_LEADS_NUMBER,
                                    HD_ID = lead.HD_ID,
                                    SWP_UserID = lead.USER_ID,
                                    ID_Number = lead.ID_NUMBER,
                                    MobileNr = lead.MOBILE,
                                    WorkTelNr = lead.TELW,
                                    HomeTelNr = lead.TELH,
                                    Brand = lead.BRAND,
                                    Series_Code = lead.SERIES_CODE,
                                    Series = lead.SERIES_DESC,
                                    Lead_Status_Enum = 0,// request.Status,
                                    Cancel_Reason = request.Reason,
                                    Date_Allocated = lead.DATE_ALLOCATED,
                                }

                            });

                            if(hashDashResponse.IsSuccess)
                            {
                                response.success = true;
                                response.message = hashDashResponse.SuccessMessage;
                                response.FriendlyErrorMessage = hashDashResponse.FriendlyErrorMessage;
                            }


                            log.FullResponse = $@"success:{response.success}|Message:{response.FriendlyErrorMessage}|ErrorList:{(response.errorDetails?.Any() == true ? JsonConvert.SerializeObject(response.errorDetails) : response.FriendlyErrorMessage)}";
                            log.HadError = response.hadError;
                            log = await SharedMethods.DoAPILog(log);
                            return Ok(response);

                        }
                        else
                        {
                            return BadRequest("Lead source to update not found in database.");
                        }


                    }
                }
                else
                {
                    ErrorHandler.LogMessage("Failed to save log for mulesoft.");
                    return InternalServerError();

                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }

        [ResponseType(typeof(HashDashCreateLeadResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> PushExternalLeadHashDash([FromBody] HashDashCreateLeadRequest request)
        {
            try
            {
              #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Leads", "PushExternalLeadHashDash", IntegrationID, request);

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
                    HashDashCreateLeadResponse response = new HashDashCreateLeadResponse() { success = false };

                    HashDashSubmitter submitter = new HashDashSubmitter(request.HashDashUpdateLead.SWP_DealerID);
                   
                    var hashDashResponse = await submitter.CreateLead(request);

                    if (hashDashResponse.IsSuccess)
                    {
                        response.success = true;
                        response.message = hashDashResponse.SuccessMessage;
                        response.FriendlyErrorMessage = hashDashResponse.FriendlyErrorMessage;
                    }


                    log.FullResponse = $@"success:{response.success}|Message:{response.FriendlyErrorMessage}";
                    log.HadError = response.hadError;
                    log = await SharedMethods.DoAPILog(log);
                    return Ok(response);
                }
                else
                {
                    ErrorHandler.LogMessage("Failed to save log for mulesoft.");
                    return InternalServerError();

                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }

    }
}
