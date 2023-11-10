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
        public override Task GrantRefreshToken(OAuthGrantRefreshTokenContext context)
        {
            var newRefreshToken = Guid.NewGuid().ToString("n");

            // Implement the logic to validate the refresh token and generate a new access token
            var newIdentity = new ClaimsIdentity(context.Ticket.Identity);
            var newTicket = new AuthenticationTicket(newIdentity, context.Ticket.Properties);


            context.Ticket.Properties.Dictionary.Add("refresh_token", newRefreshToken);

            context.Validated(newTicket);
            return Task.FromResult<object>(null);
        }


        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            string clientId;
            string clientSecret;

            if (context.TryGetBasicCredentials(out clientId, out clientSecret) ||
                context.TryGetFormCredentials(out clientId, out clientSecret))
            {
                // Validate the client credentials
                if (IsClientValid(clientId, clientSecret))
                {
                    context.Validated();
                }
                else
                {
                    context.SetError("unauthorized_client", "Client credentials are invalid.");
                    return;
                }
            }
            else
            {
                // Client credentials are missing
                context.SetError("unauthorized_client", "Client credentials are missing.");
                return;
            }
        }

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            var headers = context.Request.Headers;

            if (headers["Username"] == null  && headers["Password"] == null)
            {
                context.SetError("invalid_client", "No auth header supplied.");
            }

             //var auth64Token = headers["Authorization"];

            //string decoded64Token = "";
            try
            {
                //auth64Token = auth64Token.Contains("Basic ") ? auth64Token.Replace("Basic ", "") : auth64Token;

                //decoded64Token = Encoding.UTF8.GetString(Convert.FromBase64String(auth64Token));
                //string[] userPass = decoded64Token.Split(':');

                if (headers["Username"].Length > 0 && headers["Password"].Length > 0) //Validate that we have both the username and the password here
                {
                    string username = headers["Username"].ToString();
                    string password = headers["Password"].ToString();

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

        private bool IsClientValid(string clientId, string clientSecret)
        {
            // Implement the logic to validate the client credentials
            // This can include checking the client ID and client secret against a data store or other storage mechanism
            // Return true if the client is valid; otherwise, return false
            return true;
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