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

namespace SWP_API.Controllers
{
    [Route("api/[controller]")]
    public class TestController : ApiController
    {
        [ResponseType(typeof(bool))]
        [HttpPost]
        
        public async Task<IHttpActionResult> TestErrorLogs([FromBody] SWP_API_LogDto request)
        {
            var requestString = JsonConvert.SerializeObject(request);
            var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
            {
                Controller_Name = "Test",
                Controller_Function = "TestErrorLogs",
                From_IdIntegration = RequestContext.Principal.Identity.Name.ToInt(),
                FullRequest = requestString,
            });

            if(log?.ID > 0)
            {
                ErrorHandler.LogException(new Exception("Testing Exception from API"));
                ErrorHandler.LogMessage("Testing Message from API");

                log.FullResponse = "Success";
                log = await SharedMethods.DoAPILog(log);

                return Ok("Test Completed");
            }
            else
            {
                return InternalServerError();
            }
            

            //return Ok(true);
            //return NotFound();


        }
    }
}
