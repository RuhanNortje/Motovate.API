using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using NLog.Fluent;
using Swashbuckle.Swagger;
using SWP_API.BL;
using SWP_API.DAL;
using SWP_API.EmailHub;
using SWP_API.EmailHub.RequestObject;
using SWP_API.EmailHub.ResponseObjects;
using SWP_API.HashDashApi;
using SWP_API.HashDashApi.ApiClasses.RequestObjects;
using SWP_API.HashDashApi.ApiClasses.ResponseObjects;
using SWP_API.HashDashApi.ResponseObjects;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.MuleSoft;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.NMIApi;
using SWP_API.NMIApi.ApiClasses;
using SWP_API.NMIApi.RequestObjects;
using SWP_API.NMIApi.ResponseObjects;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.RequestObjects;
using SWP_API.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.UI.WebControls;
using static SWP_API.Models.LeadsDto;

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
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if (integrationClient == null)
                {
                    return BadRequest("Could not retrieve a valid integration client.");
                }

                request.Integration_Company = integrationClient.INTEGRATION_COMPANY;
                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Leads", "SubmitLead", IntegrationID, request);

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
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);
                request.Integration_Company = integrationClient?.INTEGRATION_COMPANY;

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Leads", "SubmitLeadSalesForce", IntegrationID, request);

                if (!logResponse.IsSuccess || logResponse.log.HadError == true)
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
                    LeadsLogic logic = new LeadsLogic();
                    request.SWP_LOG_ID = log.ID;
                    LeadsResponse response = await logic.SubmitLead(request);


                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Lead_ID:{response.SWP_Lead_ID}";


                    //Check if we need to send an email to SAP if reserved failed as manual intervention is required
                    #region send email 

                    if (response.EcommerceIntegrated && response.SuccessfullyReserved == false)
                    {
                        EmailHub.EmailHub emailHub = new EmailHub.EmailHub();
                        EmailResponse emailResponse = new EmailResponse();


                        string emailBody = "";

                        emailBody = $@"<p>Hi, </p>
                                                <p>Please note, reservation request for VIN: {response.VIN} has failed. {response.returnEmailBodyAddition}</p>
                                                <p>Immediate action required.</p>
                                                <p>Kind regards,</p>
                                                <p>Sales Work Place</p>";

                        emailResponse = await emailHub.SendEmail(new EmailRequest
                        {

                            Body = emailBody,
                            ToRecipients = response.emailAddresses,
                            Subject = "Vehicle Reservation FAILED",
                            HasAttachment = false,
                            ShouldSend = true,
                            RequiresAPIBase = true,
                            dealerID = response.dealerId,
                            LocalIdDealer = response.dealerId
                        });

                        log.FullResponse += $@"|FailureEmailSent:{emailResponse.IsSuccess}";
                    }
                    #endregion


                    log = await SharedMethods.DoAPILog(log);

                    Task.Run(() =>
                    {

                        DoExternalLeadTasks(response.SWP_Lead_ID, log, IntegrationID, response.isNewLead);

                    });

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
        private async void DoExternalLeadTasks(int idLead, SWP_API_LogDto log, int IntegrationID, bool IsNewLead)
        {
            System.Threading.Thread.Sleep(1000);
            string LogMessage = "External- ";

            LeadsLogic logic = new LeadsLogic();
            UserLogic uLogic = new UserLogic();
            ParameterLogic pLogic = new ParameterLogic();
            var lead = await logic.GetByLeadID(idLead);

            #region(Send notification Email)


            LogMessage += $@"|Email Notification:";

            if (IsNewLead)
            {

                var emailUsrLst = await uLogic.GetAllNotificationUsersByDealerId(lead.DEALER_ID);
                var URLlink = (await pLogic.GetByCategoryCodeAndDealerId("Leads", "LEADLINK", lead.DEALER_ID, false))?.PARAM_VALUE ?? "";
                var esca1 = (await pLogic.GetByCategoryCodeAndDealerId("LEADS", "ESCALTIONTIME1", lead.DEALER_ID, false))?.PARAM_VALUE.ToInt() ?? 1;

                var EmailsNew = emailUsrLst.Where(x => x.UseDefaultNewVehicleLeads == "Y").ToList();
                var EmailsUsed = emailUsrLst.Where(x => x.UseDefaultMasterCarPreOwnedVehicleLeads == "Y").ToList();

                var isUsedLead = false;
                string vCat = lead.Vehicle_Category.ToLower();

                if (vCat != "new")
                {
                    isUsedLead = true;
                }

                if (!isUsedLead && EmailsNew.Any() == false)
                {
                    LogMessage += $@" No new notification user found|";
                }
                else if (isUsedLead && EmailsUsed.Any() == false)
                {
                    LogMessage += $@" No used notification user found|";
                }

                EmailHub.EmailHub emailHub = new EmailHub.EmailHub();
                EmailResponse emailResponse = new EmailResponse();

                if (!isUsedLead) //New
                {
                    foreach (var Useritem in EmailsNew)
                    {
                        var draft = SharedMethods.ProcessDraftMail(null, lead, Useritem, URLlink, esca1.ToString());
                        var emailContents = draft.Header + draft.Body + $@" </br></br>" + draft.Footer;
                        var notificationEmailResponse = await emailHub.SendEmail(new EmailRequest
                        {

                            Body = emailContents,
                            ToRecipients = new List<string>() { draft.Email },
                            Subject = "New leads available to action",
                            HasAttachment = false,
                            ShouldSend = true,
                            RequiresAPIBase = true,
                            dealerID = lead.DEALER_ID,
                            LocalIdDealer = lead.DEALER_ID
                        });

                        LeadNotificationsDto leadNot = new LeadNotificationsDto();
                        leadNot.Dealer_ID = lead.DEALER_ID;
                        leadNot.Lead_ID = lead.ID;
                        leadNot.Lead_Reference_No = lead.SAP_LEADS_NUMBER;
                        leadNot.Date_Inserted = DateTime.Now;
                        leadNot.Actioned = false;
                        leadNot.Action_Success = false;


                        if (notificationEmailResponse.IsSuccess)
                        {
                            leadNot.Actioned = true;
                            leadNot.Actioned_Type = "S";
                            leadNot.Action_Success = true;
                            leadNot.Action_Count = 1;
                            leadNot.Email_Date_Sent = DateTime.Now;
                            leadNot.Email_Msg = "";
                            leadNot.EscalationDate = DateTime.Now;

                            LogMessage += $@" Successfully sent email to : {draft.Email}|";
                        }
                        else
                        {
                            leadNot.Actioned = true;
                            leadNot.Actioned_Type = "S";
                            leadNot.Action_Success = false;
                            leadNot.Action_Count++;
                            leadNot.Email_Msg = notificationEmailResponse.FriendlyErrorMessage;
                            leadNot.Email_Date_Sent = DateTime.Now;
                            leadNot.EscalationDate = DateTime.Now;

                            LogMessage += $@" Failed to send email to : {draft.Email}|";
                        }
                    }
                }
                else
                {
                    foreach (var Useritem in EmailsUsed)
                    {
                        var draft = SharedMethods.ProcessDraftMail(null, lead, Useritem, URLlink, esca1.ToString());
                        var emailContents = draft.Header + draft.Body + $@" </br></br>" + draft.Footer;
                        var notificationEmailResponse = await emailHub.SendEmail(new EmailRequest
                        {

                            Body = emailContents,
                            ToRecipients = new List<string>() { draft.Email },
                            Subject = "New leads available to action",
                            HasAttachment = false,
                            ShouldSend = true,
                            RequiresAPIBase = true,
                            dealerID = lead.DEALER_ID,
                            LocalIdDealer = lead.DEALER_ID
                        });

                        LeadNotificationsDto leadNot = new LeadNotificationsDto();
                        leadNot.Dealer_ID = lead.DEALER_ID;
                        leadNot.Lead_ID = lead.ID;
                        leadNot.Lead_Reference_No = lead.SAP_LEADS_NUMBER;
                        leadNot.Date_Inserted = DateTime.Now;
                        leadNot.Actioned = false;
                        leadNot.Action_Success = false;


                        if (notificationEmailResponse.IsSuccess)
                        {
                            leadNot.Actioned = true;
                            leadNot.Actioned_Type = "S";
                            leadNot.Action_Success = true;
                            leadNot.Action_Count = 1;
                            leadNot.Email_Date_Sent = DateTime.Now;
                            leadNot.Email_Msg = "";
                            leadNot.EscalationDate = DateTime.Now;

                            LogMessage += $@" Successfully sent email to : {draft.Email}|";
                        }
                        else
                        {
                            leadNot.Actioned = true;
                            leadNot.Actioned_Type = "S";
                            leadNot.Action_Success = false;
                            leadNot.Action_Count++;
                            leadNot.Email_Msg = notificationEmailResponse.FriendlyErrorMessage;
                            leadNot.Email_Date_Sent = DateTime.Now;
                            leadNot.EscalationDate = DateTime.Now;

                            LogMessage += $@" Failed to send email to : {draft.Email}|";
                        }
                    }
                }
            }
            else
            {
                LogMessage += $@" Not new lead|";
            }

            #endregion

            #region(Send To NMI)
            using (ParamsAPILogic paramAPIlogic = new ParamsAPILogic())
            using (UserLogic userLogic = new UserLogic())
            {
                var NMIParams = await paramAPIlogic.GetAllParamsForDealerByCategory(lead.DEALER_ID, "NMI_API");
                if (NMIParams?.Any() == true)
                {
                    if (NMIParams.FirstOrDefault(x => x.CODE == "IsNMIIntegrated")?.PARAM_VALUE == "Y" ? true : false)
                    {
                        LogMessage += $@" NMI Process :";

                        //Do leadType mapping 
                        var leadTypeID = (int)NMILead.LeadTypeEnum.USED;
                        if (lead.Vehicle_Category != null)
                        {
                            if (lead.Vehicle_Category.ToLower() == "new")
                            {
                                leadTypeID = (int)NMILead.LeadTypeEnum.NEW;
                            }
                            else
                            {
                                leadTypeID = (int)NMILead.LeadTypeEnum.USED;
                            }
                        }

                        CreateNMILeadRequest createNMIRequest = new CreateNMILeadRequest();
                        createNMIRequest.DealerID = lead.DEALER_ID;
                        createNMIRequest.nmiLead = new NMIApi.ApiClasses.NMILead()
                        {
                            source = lead.LEAD_DESC,
                            leadTypeEnum = leadTypeID,
                            message = lead.LEAD_TEXT,
                            customer = new NMICustomer()
                            {
                                firstName = lead.FIRST_NAME,
                                lastName = lead.LAST_NAME,
                                email = lead.EMAIL_ADDRESS,
                                contactNumber = lead.MOBILE

                            },
                            vehicle = new NMIVehicle()
                            {
                                vehicleMake = lead.BRAND,
                                vehicleModel = lead.MODEL_DESC,
                                vehicleYear = "",
                                stockBookNumber = lead.Stock_ID
                            }

                        };

                        NMISubmitter nmiSubmitter = new NMISubmitter();
                        var submissionResponse = await nmiSubmitter.CreateLead(createNMIRequest);

                        if (submissionResponse.APICallSuccess)
                        {

                            if (submissionResponse.success)
                            {
                                LogMessage += $@" Lead created|";
                            }
                            else
                            {
                                LogMessage += $@" Failed to create Lead : {submissionResponse.message}|";
                            }
                        }
                        else
                        {
                            LogMessage += $@" Webresponse failed : {submissionResponse.FriendlyErrorMessage}|";
                        }

                    }
                }
            }
            #endregion

            #region(Send To HashDash)
            using (ParamsAPILogic paramAPIlogic = new ParamsAPILogic())
            using (UserLogic userLogic = new UserLogic())
            using (DealerLogic dealerLogic = new DealerLogic())
            {
                var HashDashParams = await paramAPIlogic.GetAllParamsForDealerByCategory(lead.DEALER_ID, "HashDash");
                if (HashDashParams?.Any() == true)
                {
                    if (HashDashParams.FirstOrDefault(x => x.CODE == "Send_Leads_To_Hashdash")?.PARAM_VALUE == "Y" ? true : false)
                    {
                        LogMessage += $@" HadhDash Process :";

                        var dealer = (await dealerLogic.GetByIdAsync(new GetByIdRequest<DealerDto>(lead.DEALER_ID))).Item;
                        //Get the first manager and assign the lead to them
                        var managerUser = await userLogic.GetFirstUserForDealerWithRole(lead.DEALER_ID, UserDto.UserRolesEnum.SalesManager);

                        int IdContact = 0;
                        if (managerUser?.ID > 0)
                        {
                            //We need to create a contact from lead before sending to hashdash
                            var leadContact = logic.CreateContactFromLead(lead.ID, managerUser.ID);

                            if (leadContact == null)
                            {
                                LogMessage += $@" Failed to convert lead to contact for hashDash push: leadID: {lead.ID}|";
                            }
                            else
                            {
                                IdContact = leadContact.ID;
                                //Do department mapping 

                                var depID = (int)HashDashSubmission.LeadInfo.DepartmentCodes.Unkown;
                                if (lead.Vehicle_Category != null)
                                {
                                    if (lead.Vehicle_Category.ToLower() == "new")
                                    {
                                        depID = (int)HashDashSubmission.LeadInfo.DepartmentCodes.NewCar;
                                    }
                                    else
                                    {
                                        depID = (int)HashDashSubmission.LeadInfo.DepartmentCodes.UsedCar;
                                    }
                                }

                                HashDashCreateLeadRequest createHashDashRequest = new HashDashCreateLeadRequest();
                                createHashDashRequest.HashDashCreateLead = new HashDashSubmission()
                                {
                                    DealerCode = dealer.DEALER_CODE.ToString(),
                                    Lead = new HashDashSubmission.LeadInfo()
                                    {
                                        LeadDepartmentID = depID,
                                        ID = lead.ID.ToString(),
                                        UserID = managerUser?.HD_ID.ToInt() == 0 ? null : managerUser?.HD_ID.ToInt(),
                                        Description = lead.LEAD_TEXT

                                    },
                                    leadVehicle = new HashDashSubmission.LeadVehicle()
                                    {
                                        Make = lead.BRAND,
                                        Model = lead.MODEL_DESC,
                                        VIN = lead.VinNumber,
                                        Reference = lead.LEAD_DESC,
                                    },
                                    Client = new HashDashSubmission.ClientInfo()
                                    {
                                        ID = IdContact.ToString(),
                                        FirstName = lead.FIRST_NAME,
                                        Surname = lead.LAST_NAME,
                                        Email = lead.EMAIL_ADDRESS,
                                        WorkNumber = lead.TELW,
                                        ContactNumber = lead.MOBILE,
                                        HomeNumber = lead.TELH,
                                        IDNumber = lead.ID_NUMBER,

                                    }
                                };

                                HashDashSubmitter hashDashSubmitter = new HashDashSubmitter(lead.DEALER_ID);
                                var submissionResponse = await hashDashSubmitter.CreateLead(createHashDashRequest);

                                if (submissionResponse.success)
                                {
                                    LogMessage += $@"{submissionResponse.success} - {submissionResponse.message} - lead ref: {submissionResponse.lead_ref}|";

                                    //Update the lead
                                    LeadsLogic lLogic = new LeadsLogic();

                                    lead.HD_ID = submissionResponse.lead_ref;
                                    lead.ALLOCATED_YN = "Y";
                                    lead.DATE_CONTACTED = DateTime.Now;
                                    lead.CONTACTED_YN = "Y";
                                    lead.DATE_ALLOCATED = DateTime.Now;
                                    lead.REMARK += "Lead allocated and marked as contacted by Ebam after push to HashDash";
                                    lead.IdUser = managerUser?.ID ?? null;
                                    lead.USER_ID = managerUser?.USER_ID ?? null;

                                    lead = (await lLogic.UpdateAsync(new Shared.RequestObjects.UpdateRequest<LeadsDto>(lead.ID, lead))).Item;

                                    LogMessage += $@" Lead Auto Allocated|";

                                    Lead_ActivityLogic laLogic = new Lead_ActivityLogic();

                                    //needs to do lead acitivity back to SF
                                    //Allocated
                                    LeadActivityDto leadAct = new LeadActivityDto()
                                    {
                                        LEADS_ID = lead.ID,
                                        DEALER_ID = lead.DEALER_ID,
                                        CONTACT_NO = 0,
                                        STATUS = "E0002",
                                        REMARK = "",
                                        DATEADDED = DateTime.Now,
                                        DATETIMEPROCESS = DateTime.Now,
                                    };

                                    leadAct = (await laLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<LeadActivityDto>(leadAct))).Item;
                                    var updates = await SharedMethods.UpdateExternalLeadStatusLocalAsync(new ExternalLeadsStatusUpdateRequest()
                                    {
                                        SWP_Lead_ID = lead.ID,
                                        Status = "E0002",
                                        Remark = "",
                                        Reason = "0210",

                                    }, IntegrationID);

                                    if (updates.success && updates.SFSuccess)
                                    {
                                        LogMessage += " Updated SF status to allocated|";
                                    }
                                    else
                                    {
                                        LogMessage += " Failed to update SF status to allocated|";
                                    }

                                    //Contacted
                                    LeadActivityDto leadConAct = new LeadActivityDto()
                                    {
                                        LEADS_ID = lead.ID,
                                        DEALER_ID = lead.DEALER_ID,
                                        CONTACT_NO = 0,
                                        STATUS = "E0005",
                                        REMARK = "Lead Contacted",
                                        DATEADDED = DateTime.Now,
                                        DATETIMEPROCESS = DateTime.Now,
                                    };

                                    leadAct = (await laLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<LeadActivityDto>(leadConAct))).Item;

                                    updates = await SharedMethods.UpdateExternalLeadStatusLocalAsync(new ExternalLeadsStatusUpdateRequest()
                                    {
                                        SWP_Lead_ID = lead.ID,
                                        Status = "E0005",
                                        Remark = "Lead Contacted",
                                        Reason = "0510",

                                    }, IntegrationID);

                                    if (updates.success && updates.SFSuccess)
                                    {
                                        LogMessage += " Updated SF status to contacted|";
                                    }
                                    else
                                    {
                                        LogMessage += " Failed to update SF status to contacted|";
                                    }
                                }
                                else
                                {
                                    LogMessage += $@" Create Lead FAILED: {submissionResponse.FriendlyErrorMessage}|";
                                }
                            }

                        }
                        else
                        {
                            LogMessage += $@"Failed to retrieve sales manager user for Leads Push - idLead:{lead.ID}|";

                        }



                    }
                }
            }
            #endregion

            //Save the updated log 
            SWP_API_LogLogic apiLogLogic = new SWP_API_LogLogic();
            log.FullResponse += $@" {LogMessage}";
            log = (await apiLogLogic.UpdateAsync(new UpdateRequest<SWP_API_LogDto>(log.ID, log))).Item;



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

                #region(Controller Request Default) 

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Leads", "SubmitCarsLead", IntegrationID, request);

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
                    using (var dealerLogic = new DealerLogic())
                    using (var paramAPIlogic = new ParamsAPILogic())
                    using (var logic = new LeadsLogic())
                    {

                        var param = await paramAPIlogic.GetDealerParamsByCategoryCode(request.Dealer_ID, "Cars.co.za", "USE_CARS_CO_ZA");

                        var use_service = param?.PARAM_VALUE == "Y" ? true : false;

                        var param_autoallo = await paramAPIlogic.GetDealerParamsByCategoryCode(request.Dealer_ID, "Cars.co.za", "USE_AUTOALLOCATE_LEADS");

                        var use_autoallocate = param_autoallo?.PARAM_VALUE == "Y" ? true : false;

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


                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);


                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Leads", "UpdateExternalLeadStatus", IntegrationID, request);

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

                            return BadRequest($@"No valid lead found.");
                        }


                        var leadLinkedSources = await leadSourceLinkLogic.GetLeadLinkedSources(request.SWP_Lead_ID);
                        if (leadLinkedSources == null)
                        {
                            log.FullResponse = $@"No valid lead source found:{lead.IdLeadSource}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"No lead source found for this lead.");
                        }

                        foreach (var leadSrc in leadLinkedSources.Where(x => x.SourceCanUpdate))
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

                                }
                                else
                                {
                                    response.message += " Failed to update SalesForce";
                                    response.FriendlyErrorMessage += sfResponse.FriendlyErrorMessage;
                                }

                                requestLog.Call_Return_Date = DateTime.Now;
                                requestLog.FullResponse = JsonConvert.SerializeObject(sfResponse);
                                requestLog.HadError = response.hadError;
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

                                if (hashDashResponse.IsSuccess)
                                {
                                    response.message += hashDashResponse.SuccessMessage;

                                }
                                else
                                {
                                    response.message += "Failed to update hashdash";
                                }

                                response.FriendlyErrorMessage += hashDashResponse.FriendlyErrorMessage;


                                log.FullResponse = $@"success:{response.success}|Message:{response.FriendlyErrorMessage}|ErrorList:{(response.errorDetails?.Any() == true ? JsonConvert.SerializeObject(response.errorDetails) : response.FriendlyErrorMessage)}";
                                log.HadError = response.hadError;
                                log.Call_Return_Date = DateTime.Now;
                                log = await SharedMethods.DoAPILog(log);


                            }
                            else
                            {
                                return BadRequest("Lead source to update not found in database.");
                            }
                        }

                        return Ok(response);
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

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("HashDash", "PushExternalLeadHashDash", IntegrationID, request);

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

                    HashDashSubmitter submitter = new HashDashSubmitter(request.HashDashCreateLead.DealerID);

                    var hashDashResponse = await submitter.CreateLead(request);

                    if (hashDashResponse.IsWebCallSuccess)
                    {
                        if (hashDashResponse.success)
                        {
                            response.success = true;
                            response.message = hashDashResponse.SuccessMessage;
                            response.FriendlyErrorMessage = hashDashResponse.FriendlyErrorMessage;
                            log.HadError = false;
                        }
                        else
                        {
                            log.HadError = true;
                            response.FriendlyErrorMessage = hashDashResponse.FriendlyErrorMessage;
                        }
                    }
                    else
                    {
                        log.HadError = true;
                        response.FriendlyErrorMessage = hashDashResponse.FriendlyErrorMessage;
                    }


                    log.FullResponse = $@"success:{response.success}|Message:{(response.success ? hashDashResponse.SuccessMessage : response.FriendlyErrorMessage)}";
                    log = await SharedMethods.DoAPILog(log);
                    response.id_swpApi_Log = log.ID;
                    return Ok(response);
                }
                else
                {
                    ErrorHandler.LogMessage("Failed to save log for hash dash push external lead.");
                    return InternalServerError();

                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }

        }

        [ResponseType(typeof(CreateNMILeadResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> PushExternalLeadNMI([FromBody] CreateNMILeadRequest request)
        {
            try
            {
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("NMI", "PushExternalLeadNMI", IntegrationID, request);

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
                    CreateNMILeadResponse response = new CreateNMILeadResponse() { success = false };

                    NMISubmitter submitter = new NMISubmitter();

                    var nmiResponse = await submitter.CreateLead(request);

                    if (nmiResponse.APICallSuccess && nmiResponse.success)
                    {
                        response.success = true;
                        response.message = nmiResponse.SuccessMessage;
                        response.FriendlyErrorMessage = nmiResponse.FriendlyErrorMessage;
                        log.HadError = false;
                    }
                    else
                    {
                        log.HadError = true;
                        response.FriendlyErrorMessage = nmiResponse.FriendlyErrorMessage + nmiResponse.message;
                    }


                    log.FullResponse = $@"success:{response.success}|Message:{response.FriendlyErrorMessage}";
                    log = await SharedMethods.DoAPILog(log);
                    response.id_swpApi_Log = log.ID;
                    return Ok(response);
                }
                else
                {
                    ErrorHandler.LogMessage("Failed to save log for nmi push external lead.");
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
