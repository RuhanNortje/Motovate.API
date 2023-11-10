using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using Newtonsoft.Json;
using SWP_API.BL;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;

namespace SWP_API.Controllers
{
    public class UsersController : ApiController
    {
        //[ResponseType(typeof(UserHashDashResponse))]
        //[HttpPost]

        //public async Task<IHttpActionResult> GetUserDetails([FromBody] UserHashDashRequest request)
        //{
        //    try
        //    {
        //        int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();
        //        var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

        //        if (integrationClient == null)
        //        {
        //            return BadRequest("Could not retrieve a valid integration client.");
        //        }

        //        request.Integration_Company = integrationClient.INTEGRATION_COMPANY;

        //        string requestString = "";
        //        try
        //        {

        //            string ErrorMessage = "";
        //            if (JsonPropertyValidator<UserHashDashRequest>.ValidateObj(request, out ErrorMessage))
        //            {
        //                requestString = JsonConvert.SerializeObject(request);
        //            }
        //            else
        //            {
        //                return BadRequest($@"Json object validation failed. {ErrorMessage}");
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            return BadRequest($@"Unable to serialize json object. {ex.Message}");
        //        }

        //        var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
        //        {
        //            Controller_Name = "Users",
        //            Controller_Function = "GetUserDetails",
        //            From_IdIntegration = IntegrationID, //RequestContext.Principal.Identity.Name.ToInt(),
        //            FullRequest = requestString,
        //        });

        //        if (log?.ID > 0)
        //        {
        //            UserLogic logic = new UserLogic();
        //            UserHashDashResponse response = await logic.GetUserDetails(request);


        //            log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|Users:{JsonConvert.SerializeObject(response.Users)}";
        //            log = await SharedMethods.DoAPILog(log);

        //            return Ok(response);
        //        }
        //        else
        //        {
        //            return InternalServerError();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorHandler.LogException(ex);
        //        return InternalServerError(ex);
        //    }
        //}
    }
}
