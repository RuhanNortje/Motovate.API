using Microsoft.Ajax.Utilities;
using SWP_API.BL;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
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
            try
            {
                if (actionContext.Request.Headers.Authorization == null)
                {
                    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                    actionContext.Response.Content = new StringContent("No auth header supplied");
                }
                else
                {
                    string authScheme = actionContext.Request.Headers.Authorization.Scheme;
                    if(authScheme != "Basic")
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                        actionContext.Response.Content = new StringContent("Incorrect auth scheme supplied");
                        return;
                    }

                    string auth64Token = actionContext.Request.Headers.Authorization.Parameter;
                    if (auth64Token == null)
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                        actionContext.Response.Content = new StringContent("Failed to retrieve auth param");
                        return;
                    }

                    var integrationID = actionContext.Request.Headers.GetValues("IntegrationID").FirstOrDefault();
                    if(integrationID.IsNullOrWhitespace())
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                        actionContext.Response.Content = new StringContent("No Integration ID supplied");
                        return;
                    }
                    if(integrationID.ToInt() == 0)
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                        actionContext.Response.Content = new StringContent("Invalid Integration ID supplied");
                        return;
                    }

                    string decoded64Token = Encoding.UTF8.GetString(Convert.FromBase64String(auth64Token));
                    string[] userPass = decoded64Token.Split(':');
                    if (userPass.Length == 2) //Validate that we have both the username and the password here
                    {
                        string username = userPass[0];
                        string password = userPass[1];

                        //Now do local validation for this check
                        if (username.IsNullOrWhiteSpace() || password.IsNullOrWhiteSpace())
                        {
                            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                            actionContext.Response.Content = new StringContent("Invalid credentials");
                        }
                        else
                        { 
                            var result = AuthenticationLogic.IsAuthorized(username, password);


                            if (result > 0)
                            {
                                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(result.ToString()), new string[]{ "SWPINT"});
                            }
                            else
                            {
                                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                                actionContext.Response.Content = new StringContent($@"User not authorized");
                            }
                        }
                    }
                    else
                    {
                        actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                        actionContext.Response.Content = new StringContent("Invalid auth details");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.InternalServerError);
                actionContext.Response.Content = new StringContent($@"Error occured - {ex.Message}");
            }
        }
    }
}