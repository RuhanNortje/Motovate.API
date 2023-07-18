using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
//using DSP_API.BL;
//using DSP_API.Models.Dto;
//using DSP_API.Shared.Handlers;

namespace SWP_API.ApiClasses
{
    public class BasicAuthenticationAttribute : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            //if(actionContext.Request.Headers.Authorization == null)
            //{
            //    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
            //}
            //else
            //{
            //    string auth64Token = actionContext.Request.Headers.Authorization.Scheme;
            //    if(auth64Token == null)
            //    {
            //        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
            //        return;
            //    }

            //    string decoded64Token = Encoding.UTF8.GetString(Convert.FromBase64String(auth64Token));
            //    string[] userPass = decoded64Token.Split(':');
            //    if (userPass.Length == 2) //Validate that we have both the username and the password here
            //    {
            //        string username = userPass[0];
            //        string password = userPass[1];

            //        //Now do local validation for this check
            //        if(username.IsNullOrWhiteSpace() || password.IsNullOrWhiteSpace())
            //        {
            //            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
            //        }
            //        else
            //        {
            //            AuthenticationLogic logic = new AuthenticationLogic();
            //            var result = logic.IsAuthorized(username, password);


            //            if (result)
            //            {
            //                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(username), null);
            //            }
            //            else
            //            {
            //                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
            //            }
            //        }
            //    }
            //    else
            //    {
            //        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
            //    }
            //}
        }
    }
}