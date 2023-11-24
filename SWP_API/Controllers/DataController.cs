using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace SWP_API.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class DataController : ApiController
    {
        [AllowAnonymous]
        [HttpGet]
        [Route("api/Data/forall")]
       
        public IHttpActionResult Get()
        {
            return Ok("Now server time is: " + DateTime.Now.ToString());
        }

        [Authorize]
        [HttpGet]
        [Route("api/Data/authenticate")]
        public IHttpActionResult GetForAuthenticate()
        {
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            return Ok("Hello " + identity.Name);
        }
         
    }
}
