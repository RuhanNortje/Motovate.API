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
 
        public class RefreshtokenProvider : AuthenticationTokenProvider 
        { 
            private readonly ConcurrentDictionary<string, AuthenticationTicket> _refreshTokens = new ConcurrentDictionary<string, AuthenticationTicket>();
            public override void Create(AuthenticationTokenCreateContext context)
            {
                context.SetToken(Guid.NewGuid().ToString("n") + Guid.NewGuid().ToString("n")); _refreshTokens[context.Token] = context.Ticket; 
            } 
        
            public override void Receive(AuthenticationTokenReceiveContext context) 
            {
                if (_refreshTokens.TryRemove(context.Token, out var ticket)) { context.SetTicket(ticket); 
                } 
            } 
    
        }
         
}