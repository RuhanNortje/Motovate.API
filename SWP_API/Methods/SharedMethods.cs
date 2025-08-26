using Newtonsoft.Json;
using NLog.Fluent;
using SWP_API.BL;
using SWP_API.HashDashApi;
using SWP_API.HashDashApi.ApiClasses.RequestObjects;
using SWP_API.Models;
using SWP_API.Models.CustomeDto;
using SWP_API.MuleSoft;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace SWP_API.Methods
{

    public static class SharedMethods
    {
        public class draftMails
        {
            public string Header { get; set; }
            public string Body { get; set; }
            public string Footer { get; set; }
            public string Email { get; set; }
            public int UserId { get; set; }

            public bool NewItem { get; set; }

        }
        public static draftMails ProcessDraftMail(draftMails draft, LeadsDto lead, UserDto user, string URLLink, string escTime)
        {
            try
            {
                //Get Information related to draft
                var itemIDLink = URLLink + $@"{lead.ID}";
                string LeadRefHyperlink = $@"<a href='{itemIDLink}'>{lead.SAP_LEADS_NUMBER}</a>";
                var CategoryName = lead.LEAD_CATEGORIESDESCRIPTION;
                var fullName = user.FullName;
                var email = user.EMAIL_ADDRESS;
                var LeadModelDesc = lead.MODEL_DESC;

                //Now create/edit draft 

                var mailToBeAdded = new draftMails();
                mailToBeAdded.Header = $@"Dear {fullName},";
                mailToBeAdded.Body = $@" </br></br> New lead {LeadRefHyperlink} created on {DateTime.Now} from {CategoryName} {lead.LEAD_DESC} for {LeadModelDesc} is in Sales Workplace. 
                                             </br></br> Please contact the customer urgently and update the lead status within {escTime} hour(s). </br></br>";
                mailToBeAdded.Footer = $@"Kind Regards</br></br> Volkswagen Group South Africa";
                mailToBeAdded.Email = email;
                mailToBeAdded.UserId = user.ID;

                mailToBeAdded.NewItem = true;

                return mailToBeAdded;

                //else
                //{
                //    draft.Body += $@" </br></br> New lead {LeadRefHyperlink} created on {noteItem.Date_Inserted} from {CategoryName} {lead.LEAD_DESC} for {LeadModelDesc} is in Sales Workplace. 
                //                             </br></br> Please contact the customer urgently and update the lead status within {escTime} hour(s). </br></br>";

                //    //check if the lead notification ID has been added for update
                //    var notID = draft.LeadNotification_ID.FirstOrDefault(x => x == noteItem.ID);
                //    if (notID <= 0)
                //    {
                //        draft.LeadNotification_ID.Add(noteItem.ID);
                //    }
                //    draft.NewItem = false;
                //    return draft;
                //}
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }

        }
        public static async Task<UpdateLeadResponse> UpdateExternalLeadStatusLocalAsync([FromBody] ExternalLeadsStatusUpdateRequest request, int IntegrationID)
        {
            UpdateLeadResponse returnResponse = new UpdateLeadResponse();
            try
            {



                #region(Controller Request Default)
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);


                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Leads", "UpdateExternalLeadStatus", IntegrationID, request);

                if (!logResponse.IsSuccess)
                {
                    returnResponse.FriendlyErrorMessage = $@"Failed to create Log record. {logResponse.FriendlyErrorMessage}";
                    returnResponse.success = false;
                    return returnResponse;
                }

                var log = logResponse.log;
                #endregion
                UpdateLeadResponse response = new UpdateLeadResponse() { success = false };
                if (log?.ID > 0)
                {
                    //Check who we need to update                    
                    using (var logic = new LeadsLogic())
                    using (var leadSourceLogic = new LeadSourceLogic())
                    using (var leadSourceLinkLogic = new LeadSourceLinkLogic())
                    using (var dealerLogic = new DealerLogic())
                    {
                        var lead = await logic.GetByLeadID(request.SWP_Lead_ID);
                        if (lead == null)
                        {
                            log.FullResponse = $@"No valid lead found:{request.SWP_Lead_ID}";
                            log = await SharedMethods.DoAPILog(log);

                            returnResponse.FriendlyErrorMessage = $@"No valid lead found.";
                            returnResponse.success = false;
                            return returnResponse;
                        }

                        var leadLinkedSources = await leadSourceLinkLogic.GetLeadLinkedSources(request.SWP_Lead_ID);
                        if (leadLinkedSources == null)
                        {


                            log.FullResponse = $@"No valid lead source found.";
                            log = await SharedMethods.DoAPILog(log);
                            returnResponse.FriendlyErrorMessage = $@"No lead source found for this lead.";
                            returnResponse.success = false;
                            return returnResponse;
                        }

                        leadLinkedSources = leadLinkedSources.Where(x => x.SourceCanUpdate)?.ToList();
                        if (leadLinkedSources?.Any() == false)
                        {
                            log.FullResponse = $@"No lead source found with updates to set";
                            log = await SharedMethods.DoAPILog(log);
                            returnResponse.FriendlyErrorMessage = $@"No lead source found for this lead.";
                            returnResponse.success = false;
                            return returnResponse;
                        }

                        foreach (var leadSrc in leadLinkedSources)
                        {
                            if (leadSrc.SourceName == "SalesForce")
                            {
                                MuleSoftSubmitter submitter = new MuleSoftSubmitter();
                                UpdateLeadRequest updateLeadRequest = new UpdateLeadRequest();

                                string formattedDealerCode = "";
                                var dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = lead.DEALER_ID });
                                if (dealer == null)
                                {
                                    log.FullResponse = $@"Could not retrieve dealer with ID:{lead.DEALER_ID}";
                                    log = await SharedMethods.DoAPILog(log);
                                    returnResponse.FriendlyErrorMessage = $@"Could not retrieve dealer with ID.";
                                    returnResponse.SFSuccess = false;
                                    return returnResponse;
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

                                var mulesoftRequest = new MuleSoft.RequestObjects.UpdateLeadRequest()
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
                                };

                                if (mulesoftRequest.updateLead.status == "E0009")
                                {
                                    mulesoftRequest.updateLead.statusreason = null;
                                }

                                #region (Log mulesoft request and response for audit)
                                //We need to log the request details. Link it to the same person who submitted the request
                                SWP_API_LogDto requestLog = new SWP_API_LogDto()
                                {
                                    Controller_Name = "MulesoftSubmitter",
                                    Controller_Function = "UpdateLead",
                                    From_IdIntegration = IntegrationID,
                                    FullRequest = JsonConvert.SerializeObject(mulesoftRequest),
                                    Call_Date = DateTime.Now
                                };

                                try
                                {
                                    requestLog = await SharedMethods.DoAPILog(requestLog);
                                }
                                catch (Exception ex)
                                {
                                    ErrorHandler.LogMessage("Failed to save log mulesoft request json in the logs.");
                                }
                                var sfResponse = await submitter.UpdateLead(mulesoftRequest);
                                if (sfResponse.success)
                                {
                                    response.message += " Successfully updated SalesForce ";
                                    returnResponse.SFSuccess = true;

                                }
                                else
                                {
                                    response.message += " Failed to update SalesForce";
                                    response.FriendlyErrorMessage += sfResponse.FriendlyErrorMessage;
                                    returnResponse.SFSuccess = false;
                                }

                                requestLog.Call_Return_Date = DateTime.Now;
                                requestLog.FullResponse = JsonConvert.SerializeObject(sfResponse);
                                requestLog.HadError = sfResponse.hadError;
                                requestLog = await SharedMethods.DoAPILog(requestLog);
                                #endregion


                                log.FullResponse = $@"success:{sfResponse.success}|Message:{sfResponse.FriendlyErrorMessage}|ErrorList:{(sfResponse.errorDetails?.Any() == true ? JsonConvert.SerializeObject(sfResponse.errorDetails) : sfResponse.FriendlyErrorMessage)}";
                                log.HadError = sfResponse.hadError;
                                log.Call_Return_Date = DateTime.Now;
                                log = await SharedMethods.DoAPILog(log);


                            }
                            else if (leadSrc.SourceName == "HashDash")
                            {
                                HashDashSubmitter submitter = new HashDashSubmitter(lead.DEALER_ID);
                                UpdateLeadRequest updateLeadRequest = new UpdateLeadRequest();

                                var dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = lead.DEALER_ID });
                                if (dealer == null)
                                {
                                    log.FullResponse = $@"Could not retrieve dealer with ID:{lead.DEALER_ID}";
                                    log = await SharedMethods.DoAPILog(log);
                                    returnResponse.success = false;
                                    returnResponse.FriendlyErrorMessage = $@"Could not retrieve dealer with ID.";
                                    return returnResponse;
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

                                if (hashDashResponse.IsSuccess)
                                {
                                    response.message += hashDashResponse.SuccessMessage;
                                    returnResponse.HashDashSuccess = true;

                                }
                                else
                                {
                                    response.message += "Failed to update hashdash";
                                    returnResponse.HashDashSuccess = false;
                                }

                                response.FriendlyErrorMessage += hashDashResponse.FriendlyErrorMessage;


                                log.FullResponse = $@"success:{response.success}|Message:{response.FriendlyErrorMessage}|ErrorList:{(response.errorDetails?.Any() == true ? JsonConvert.SerializeObject(response.errorDetails) : response.FriendlyErrorMessage)}";
                                log.HadError = response.hadError;
                                log.Call_Return_Date = DateTime.Now;
                                log = await SharedMethods.DoAPILog(log);


                            }
                            else
                            {
                                returnResponse.success = false;
                                returnResponse.FriendlyErrorMessage = "Lead source to update not found in database.";
                                return returnResponse;
                            }
                        }
                        returnResponse.success = true;
                        return returnResponse;

                    }
                }
                else
                {
                    ErrorHandler.LogMessage("Failed to save log for mulesoft.");
                    returnResponse.success = false;
                    return returnResponse;

                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                returnResponse.success = false;
                return returnResponse;
            }

        }


        public static async Task<SWP_API_LOGControllerCreateResponse> DoControllerCallAPILog<TRequest>(string Controller, string Method, int IntegrationID, TRequest request)
        {

            SWP_API_LOGControllerCreateResponse returnResponse = new SWP_API_LOGControllerCreateResponse() { IsSuccess = false };
            var log = await DoAPILog(new SWP_API_LogDto()
            {
                Controller_Name = Controller,
                Controller_Function = Method,
                From_IdIntegration = IntegrationID,
                FullRequest = "",
                Call_Date = DateTime.Now
            });

            var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

            if (integrationClient == null)
            {
                log.FullResponse = $@"Could not retrieve a valid integration client. Integration ID: {IntegrationID} ";
                log.HadError = true;
                await DoAPILog(log);

                returnResponse.HttpStatusCode = HttpStatusCode.BadRequest;
                returnResponse.FriendlyErrorMessage = "Could not retrieve a valid integration client.";
                return returnResponse;
            }
            else
            {
                string ErrorMessage = "";
                try
                {
                    string fullRequest = JsonConvert.SerializeObject(request);
                    log.FullRequest = fullRequest;
                    if (!JsonPropertyValidator<object>.ValidateObj(request, out ErrorMessage))
                    {
                        log.FullResponse = $@"Json object validation failed. {ErrorMessage}";
                        log.HadError = true;
                        log = await DoAPILog(log);

                        returnResponse.HttpStatusCode = HttpStatusCode.BadRequest;
                        returnResponse.FriendlyErrorMessage = $@"Json object validation failed. {ErrorMessage}";
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessage = ex.Message;
                }

                returnResponse.IsSuccess = true;

                log.From_IdIntegration = IntegrationID;
                await DoAPILog(log);



                returnResponse.log = log;
                return returnResponse;

            }
        }

        public static async Task<SWP_API_LogDto> DoAPILog(SWP_API_LogDto request)
        {
            using (var data = new SWP_API_LogLogic())
            {
                try
                {
                    return await data.LogRequest(request);
                }
                catch (Exception ex)
                {
                    ErrorHandler.LogException(ex);
                    request.HadError = true;
                    return request;
                }
            }
        }
    }
}