using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Text;
using Microsoft.Ajax.Utilities;
using SWP_API.BL;
using System.Security.Principal;
using System.Threading;

namespace SWP_API.Provider
{
    public class OAuthAppProvider : OAuthAuthorizationServerProvider
    {
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
          context.Validated();
        }

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            var headers = context.Request.Headers;

            if (headers["Authorization"] == null)
            {
                context.SetError("invalid_client", "No auth header supplied.");
            }

            var auth64Token = headers["Authorization"];

            string decoded64Token = "";
            try
            {
                auth64Token = auth64Token.Contains("Basic ") ? auth64Token.Replace("Basic ", "") : auth64Token;

                decoded64Token = Encoding.UTF8.GetString(Convert.FromBase64String(auth64Token));
                string[] userPass = decoded64Token.Split(':');

                if (userPass.Length == 2) //Validate that we have both the username and the password here
                {
                    string username = userPass[0];
                    string password = userPass[1];

                    if (username.IsNullOrWhiteSpace() || password.IsNullOrWhiteSpace())
                    {
                        context.SetError("invalid_client", "Client credentials should not be empty.");
                    }
                    else
                    {
                        var result = AuthenticationLogic.IsAuthorized(username, password);

                        var identity = new ClaimsIdentity(context.Options.AuthenticationType);
                        if (result > 0)
                        {
                            Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(result.ToString()), new string[] { "SWPINT" });

                            identity.AddClaim(new Claim(ClaimTypes.Name, username));
                            identity.AddClaim(new Claim(ClaimTypes.Role, "USER")); 
                            identity.AddClaim(new Claim("username", "SWPINT"));

                            var props = new AuthenticationProperties(new Dictionary<string, string>
                            {
                                {
                                    "client_id", (context.ClientId == null) ? string.Empty : context.ClientId
                                },
                                {
                                    "userName", username
                                }
                            });

                            var ticket = new AuthenticationTicket(identity, props);

                            context.Validated(ticket); 
                        }
                        else
                        {
                            context.SetError("invalid_client", "Client credentials are invalid.");
                        }
                    }
                }
                else
                {
                    context.SetError("invalid_client", "Invalid auth details.");
                }

            }
            catch (FormatException fe)
            {
                context.SetError("invalid_client", fe.Message);
            }
            catch (Exception)
            {
                context.SetError("invalid_client", "Error parsing Auth Token");
            }
        }

        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            foreach (var property in context.Properties.Dictionary)
            {
                context.AdditionalResponseParameters.Add(property.Key, property.Value);
            }

            return Task.FromResult<object>(null);
        }
    }
}