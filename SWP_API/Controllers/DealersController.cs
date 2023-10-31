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

namespace SWP_API.Controllers
{
    public class DealersController : ApiController
    {
        // GET: Dealers  
        [Authorize]
        [ResponseType(typeof(DealerResponse))]
        [HttpGet]
        public async Task<IHttpActionResult> GetDealers()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

             

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Dealer",
                    Controller_Function = "Get",
                });

                if (log?.ID > 0)
                {
                    DealerLogic logic = new DealerLogic();
                    DealerResponse response = await logic.GetDealers();

                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}";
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