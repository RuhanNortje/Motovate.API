using Newtonsoft.Json;
using Swashbuckle.Swagger;
using SWP_API.BL;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.Models.RequestObjects;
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
    [Authorize]
    [RoutePrefix("api/Dealers")]
    public class DealersController : ApiController
    {
        // GET: Dealers  
        [ResponseType(typeof(DealerResponse))]
        [HttpGet]
        //[Route("api/GetDealers")]
        public async Task<IHttpActionResult> GetDealers()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

             

                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Dealers", "GetDealer", IntegrationID, new EmptyRequest() { Empty = "No_Request_Needed"});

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


        //comment back when doing API versioning
        /*
        [ResponseType(typeof(DealerResponse))]
        [HttpGet]
        [Route("api/v2/GetDealers")]
        public async Task<IHttpActionResult> GetDealersV2()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }



                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Dealers", "GetDealer", IntegrationID, new EmptyRequest() { Empty = "No_Request_Needed" });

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
        */
    }
}