using Newtonsoft.Json;
using SWP_API.BL;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace SWP_API.Controllers
{
    [Authorize]
    [RoutePrefix("api/Extraction")]
    public class ExtractionController : ApiController
    {
        [ResponseType(typeof(ExtractionResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> GetContactQuoteDetails([FromBody] ExtractionRequest request)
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

                    ExtractionResponse response = new ExtractionResponse() { Message = "Integration Client not setup for data extraction." };

                    //Need to verify which dealers this integration client is allowed to pull data from
                    ParamsAPILogic pLogic = new ParamsAPILogic();
                    string allowedDealersJSON = (await pLogic.GetDealerParamsByCategoryCode(0, "API_Extractions", "Extraction_JSON", false))?.PARAM_VALUE ?? "";
                    if (allowedDealersJSON.IsNullOrWhitespace())
                    {
                        return Ok(response);
                    }
                    else
                    {
                        //Allowed
                        AllowedDealerExtraction allowedDealerExtraction = JsonConvert.DeserializeObject<AllowedDealerExtraction>(allowedDealersJSON);
                        List<int> allowedDealerIds = allowedDealerExtraction.allowedDealerIds;

                        //Requested
                        List<int> requestedDealerIds = request.DealerIdsCommaSep.Split(',').Select(x => x.ToInt()).ToList();

                        if (requestedDealerIds.All(id => allowedDealerIds.Contains(id)))
                        {
                            response.Message = "All requested dealer IDs are allowed: ";
                        }
                        else
                        {
                            var unauthorizedIds = requestedDealerIds.Except(allowedDealerIds).ToList();


                            response.Message = $"Unauthorized dealer IDs: {string.Join(", ", unauthorizedIds)}";
                        }

                    }




                    APIExtractionLogic logic = new APIExtractionLogic();
                     var returnObj= await logic.GetContactQuoteDetails(request);

                    response.Message += returnObj.Message;
                    response.Data = returnObj.Data;


                    log.FullResponse = $@"Message: {response.Message}";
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



    }
}
