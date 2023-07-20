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
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace SWP_API.Controllers
{
    public class LeadsController : ApiController
    {
        [ResponseType(typeof(LeadsResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> SubmitLead([FromBody]LeadsRequest request)
        {
            try
            {
                string requestString = "";
                try
                {
                    requestString = JsonConvert.SerializeObject(request);
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }
                
                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Leads",
                    Controller_Function = "SubmitLead",
                    From_IdIntegration = RequestContext.Principal.Identity.Name.ToInt(),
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

    }
}
