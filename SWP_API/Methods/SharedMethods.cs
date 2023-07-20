using SWP_API.BL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace SWP_API.Methods
{
    public static class SharedMethods
    {
        public static async Task<SWP_API_LogDto> DoAPILog(SWP_API_LogDto request)
        {
            using (var data = new SWP_API_LogLogic())
            {
                try
                {
                    request.Call_Date = DateTime.Now;
                    return await data.LogRequest(request);
                }
                catch (Exception ex)
                {
                    ErrorHandler.LogException(ex);
                    request.HadError = true;
                    return request;
                }
            }
        }
    }
}