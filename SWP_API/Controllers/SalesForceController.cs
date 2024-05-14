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
    [RoutePrefix("api/SalesForce")]
    public class SalesForceController : ApiController
    {
        [ResponseType(typeof(CreateLeadResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> CreateSalesForceLead([FromBody] CreateLeadRequest request)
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
                    var response = new CreateLeadResponse() { success = false };
                    MuleSoftSubmitter submitter = new MuleSoftSubmitter();
                    
                    response = await submitter.CreateSalesForceLead(request);

                    log.FullResponse = $@"success:{response.success}|Message:{response.FriendlyErrorMessage}|ErrorList:{(response.errorDetails?.Any() == true ? JsonConvert.SerializeObject(response.errorDetails) : response.FriendlyErrorMessage)}";
                    log.HadError = response.hadError;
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
