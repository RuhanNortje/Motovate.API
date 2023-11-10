using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Infrastructure;
using Microsoft.Owin.Security.OAuth;
using SWP_API.ApiClasses;
using SWP_API.BL;
using SWP_API.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SWP_API.Provider
{
    public class RefreshtokenProvider : IAuthenticationTokenProvider
    {
        private static ConcurrentDictionary<string, AuthenticationTicket> _refreshTokens = new ConcurrentDictionary<string, AuthenticationTicket>();

        public void Create(AuthenticationTokenCreateContext context)
        {
            // Generate a refresh token
            var refreshTokenId = Guid.NewGuid().ToString("n");
            context.SetToken(refreshTokenId);

            // Store the refresh token in your data store
            // Associate it with the user and set its expiration time
        }

        void IAuthenticationTokenProvider.Create(AuthenticationTokenCreateContext context)
        {
            throw new NotImplementedException();
        }

        public async Task CreateAsync(AuthenticationTokenCreateContext context)
        {

            var body = await Readbody();


            //Get the client ID from the Ticket properties
            var clientid = await GetVariableValue("client_id", body); //context.Ticket.Properties.Dictionary["client_id"];
            if (string.IsNullOrEmpty(clientid))
            {
                return;
            }

            // Generate a new refresh token
            var refreshTokenId = Guid.NewGuid().ToString("n");

            using(var refreshtokenlogic = new RefreshTokenLogic())
            {

                var refreshTokenLifeTime = context.OwinContext.Get<string>("ta:clientRefreshTokenLifeTime");
                var identity = await HashRefreshToken(refreshTokenId); //new ClaimsIdentity(context.Ticket.Properties.Dictionary["as:client_id"].ToString());
                // Set the refresh token
                context.SetToken(refreshTokenId);

                // Store the refresh token with the user and set its expiration time
                var refreshToken = new RefreshTokenDto
                {
                    UserId = identity,
                    ClientID = clientid,
                    UserName = context.Ticket.Identity.Name,
                    IssuedTime = DateTime.UtcNow,
                    ExpiredTime = DateTime.UtcNow.AddMinutes(Convert.ToDouble(refreshTokenLifeTime))
                };

                // Store the refresh token              
                refreshtokenlogic.SaveRefreshToken(refreshToken);

                context.SetToken(refreshTokenId);
                // Should you want to add optional claims to the token:
                // var ticket = new AuthenticationTicket(context.Ticket.Identity, null);
                // context.SerializedTicket = ticket.Serialize();

            }           

        }

        void IAuthenticationTokenProvider.Receive(AuthenticationTokenReceiveContext context)
        {
            throw new NotImplementedException();
        }

        public async Task ReceiveAsync(AuthenticationTokenReceiveContext context)
        {
            Guid token;

            if (Guid.TryParse(context.Token, out token))
            {
                AuthenticationTicket ticket;

                if (_refreshTokens.TryRemove(ComputeHash(token), out ticket))
                {
                    context.SetTicket(ticket);
                }
            }
        }

        public async Task<string> Readbody()
        {
            string requestBody = "";
            // Access the HTTP request object
            HttpRequest request = HttpContext.Current.Request;

            // Read the request body
            using (Stream body = request.InputStream)
            using (StreamReader reader = new StreamReader(body))
            {
                 requestBody = reader.ReadToEnd();
                // Parse and process the request body data as needed
            }

            return requestBody;
        }

        public async Task<string> GetVariableValue(string variablename, string body)
        {
            string value = "";
            string[] bodyarray = body.Split('&');
            foreach (var item in bodyarray)
            {
                if (item.Contains(variablename))
                {
                    value = item.Replace(variablename + "=", "");
                }
            }

            return value;
        }

        private string ComputeHash(Guid input)
        {
            byte[] source = input.ToByteArray();

            var encoder = new SHA256Managed();
            byte[] encoded = encoder.ComputeHash(source);

            return Convert.ToBase64String(encoded);
        }

        public async Task<string> HashRefreshToken(string refreshToken)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
                return BitConverter.ToString(hashBytes).Replace("-", string.Empty);
            }
        }

        public void ReceiveRefreshToken(AuthenticationTokenReceiveContext context)
        {
            // Get the refresh token from the request body
            var refreshToken = context.Token;

            // Retrieve the refresh token from your data store
           /* using (var refreshTokenLogic = new RefreshTokenLogic())
            {
                var storedRefreshToken = refreshTokenLogic.GetRefreshToken(refreshToken);

                // Check if the refresh token exists and is valid
                if (storedRefreshToken != null && storedRefreshToken.ExpiredTime > DateTime.UtcNow)
                {
                    // Create a new ClaimsIdentity for the user
                    var identity = new ClaimsIdentity(context.Ticket.Identity);

                    // Set the new ClaimsIdentity as the current user
                    context.SetTicket(new AuthenticationTicket(identity, context.Ticket.Properties));
                }
            }  */
        }

        public Task ReceiveRefreshTokenAsync(AuthenticationTokenReceiveContext context)
        {
            throw new NotImplementedException();
        }


    }
}