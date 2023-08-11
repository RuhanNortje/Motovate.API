using Newtonsoft.Json;
using Swashbuckle.Swagger;
using SWP_API.BL;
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

namespace SWP_API.Controllers
{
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

        [ResponseType(typeof(LeadsResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> SubmitLeadSalesForce([FromBody] LeadsRequestSalesForce request)
        {
            try
            {
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if(integrationClient == null)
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
        public async Task<IHttpActionResult> SubmitLeadWithProcessing([FromBody] LeadsRequest request)
        {
            try
            {
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
                var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                if (integrationClient == null)
                {
                    return BadRequest("Could not retrieve a valid integration client.");
                }

                //Validate status enum
                if (!Enum.IsDefined(typeof(LeadStatusEnum), request.Lead_Status_Enum))
                {
                    return BadRequest("Invalid Status");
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
                    LeadsResponse response = await logic.SubmitLeadWithProcessing(request);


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

        [ResponseType(typeof(UpdateLeadResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> UpdateExternalLeadStatus([FromBody] ExternalLeadsStatusUpdateRequest request)
        {
            try
            {
                UpdateLeadResponse response = new UpdateLeadResponse() { success = false };
                string requestString = "";
                try
                {
                    string ErrorMessage = "";
                    if (JsonPropertyValidator<ExternalLeadsStatusUpdateRequest>.ValidateObj(request, out ErrorMessage))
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
                    Controller_Function = "UpdateExternalLeadStatus",
                    From_IdIntegration = RequestContext.Principal.Identity.Name.ToInt(),
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    //Check who we need to update                    
                    using(var logic = new LeadsLogic())
                    using(var leadSourceLogic = new LeadSourceLogic())
                    using(var dealerLogic = new DealerLogic())
                    {
                        var lead = await logic.GetByLeadID(request.SWP_Lead_ID);
                        if(lead == null)
                        {
                            log.FullResponse = $@"No valid lead found:{request.SWP_Lead_ID}";
                            log = await SharedMethods.DoAPILog(log);

                            return BadRequest($@"No valid lead found.");
                        }

                        var leadSource = await leadSourceLogic.GetByLeadSourceID((int)lead.IdLeadSource);
                        if(leadSource == null)
                        {
                            log.FullResponse = $@"No valid lead source found:{lead.IdLeadSource}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"No lead source found for this lead.");
                        }

                        if(leadSource.Source_Name == "SalesForce")
                        {
                            MuleSoftSubmitter submitter = new MuleSoftSubmitter();
                            UpdateLeadRequest updateLeadRequest = new UpdateLeadRequest();

                            string formattedDealerCode = "";
                            var dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = lead.DEALER_ID });
                            if(dealer == null)
                            {
                                log.FullResponse = $@"Could not retrieve dealer with ID:{lead.DEALER_ID}";
                                log = await SharedMethods.DoAPILog(log);
                                return BadRequest($@"Could not retrieve dealer with ID.");
                            }
                            else
                            {
                                //000001621
                                int requiredLen = 9;
                                StringBuilder dealerCodeBuilder = new StringBuilder();
                                if (dealer.DEALER_CODE.ToString().Length < requiredLen)
                                {
                                    dealerCodeBuilder.Append('0', requiredLen - dealer.DEALER_CODE.ToString().Length);
                                }
                                dealerCodeBuilder.Append(dealer.DEALER_CODE);
                                formattedDealerCode = dealerCodeBuilder.ToString();
                            }

                            var submission = await submitter.UpdateLead(new MuleSoft.RequestObjects.UpdateLeadRequest()
                            {
                                DealerID = lead.DEALER_ID,
                                updateLead = new MuleSoft.APIClasses.UpdateLead()
                                {
                                    id = lead.SAP_LEADS_NUMBER,
                                    status = request.Status,
                                    statusreason = request.Reason,
                                    dealercomment = request.Remark,
                                    dealer = formattedDealerCode,
                                    contacteddatetime = lead.DATE_CONTACTED,
                                    allocateddatetime = lead.DATE_ALLOCATED

                                    //orderid
                                }
                            });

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
