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
    [Authorize]
    [RoutePrefix("api/Users")]
    public class UsersController : ApiController
    {
        [ResponseType(typeof(UserResponse))]
        [HttpPost]

        public async Task<IHttpActionResult> GetUserDetails([FromBody] UserRequest request)
        {
            try
            {
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Users", "GetUserDetails", IntegrationID, request);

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
                    UserLogic logic = new UserLogic();
                    UserResponse response = await logic.GetUserDetails(request);


                    log.FullResponse = $@"Status:{response.IsSuccess}|Message:{response.FriendlyErrorMessage}{response.SuccessMessage}|User:{JsonConvert.SerializeObject(response)}";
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

        #region(HashDash)

        [ResponseType(typeof(HashDashUserResponse))]
        [HttpPost]

        public async Task<IHttpActionResult> GetHashDashUserDetails([FromBody] HashDashUserRequest request)
        {
            try
            {
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Users", "GetHashDashUserDetails", IntegrationID, request);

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
                    UserLogic logic = new UserLogic();
                    HashDashUserResponse response = await logic.GetUserDetails(request);


                    log.FullResponse = $@"Status:{response.IsSuccess}|Message:{response.FriendlyErrorMessage}{response.SuccessMessage}|User:{JsonConvert.SerializeObject(response)}";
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

        [ResponseType(typeof(HashDashUserResponse))]
        [HttpPost]

        public async Task<IHttpActionResult> SubmitHashDashUser([FromBody] HashDashUserDto request)
        {
            try
            {
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Users", "SubmitHashDashUser", IntegrationID, request);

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
                    UserLogic logic = new UserLogic();
                    HashDashUserResponse response = await logic.SubmitHashDashUser(request);


                    log.FullResponse = $@"Status:{response.IsSuccess}|Message:{response.FriendlyErrorMessage}{response.SuccessMessage}|User:{JsonConvert.SerializeObject(response)}";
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
        [ResponseType(typeof(HashDashUserResponse))]
        [HttpPost]

        public async Task<IHttpActionResult> UpdateHashDashUser([FromBody] HashDashUserDto request)
        {
            try
            {
                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Users", "UpdateHashDashUser", IntegrationID, request);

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
                    UserLogic logic = new UserLogic();
                    HashDashUserResponse response = await logic.UpdateHashDashUser(request);


                    log.FullResponse = $@"Status:{response.IsSuccess}|Message:{response.FriendlyErrorMessage}{response.SuccessMessage}|User:{JsonConvert.SerializeObject(response)}";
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
        #endregion
    }
}
