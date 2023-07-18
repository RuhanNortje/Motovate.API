using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using SWP_API.Shared.Handlers;

namespace SWP_API.Controllers
{
    public class TestController : ApiController
    {
        [ResponseType(typeof(bool))]
        [HttpGet]
        public async Task<IHttpActionResult> TestErrorLogs()
        {
            ErrorHandler.LogException(new Exception("Testing Exception from API"));
            ErrorHandler.LogMessage("Testing Message from API");

            return Ok(true);
            //return NotFound();


        }
    }
}
