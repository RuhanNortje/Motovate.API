using Newtonsoft.Json;
using SWP_API.BL;
using SWP_API.Models;
using SWP_API.Models.CustomeDto;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;

namespace SWP_API.Methods
{
    public static class SharedMethods
    {

        public static async Task<SWP_API_LOGControllerCreateResponse> DoControllerCallAPILog<TRequest>(string Controller, string Method, int IntegrationID, TRequest request)
        {

            SWP_API_LOGControllerCreateResponse returnResponse = new SWP_API_LOGControllerCreateResponse() { IsSuccess = false };
            var log = await DoAPILog(new SWP_API_LogDto()
            {
                Controller_Name = Controller,
                Controller_Function = Method,
                From_IdIntegration = IntegrationID,
                FullRequest = "",
                Call_Date = DateTime.Now
            });

            var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

            if (integrationClient == null)
            {
                log.FullResponse = $@"Could not retrieve a valid integration client. Integration ID: {IntegrationID} ";
                log.HadError = true;
                await DoAPILog(log);

                returnResponse.HttpStatusCode = HttpStatusCode.BadRequest;
                returnResponse.FriendlyErrorMessage = "Could not retrieve a valid integration client.";
                return returnResponse;
            }
            else
            {
                string ErrorMessage = "";
                try
                {
                    if (JsonPropertyValidator<object>.ValidateObj(request, out ErrorMessage))
                    {
                        string fullRequest = JsonConvert.SerializeObject(request);
                        log.FullRequest = fullRequest;
                    }
                    else
                    {
                        log.FullResponse = $@"Json object validation failed. {ErrorMessage}";
                        log.HadError = true;
                        log = await DoAPILog(log);

                        returnResponse.HttpStatusCode = HttpStatusCode.BadRequest;
                        returnResponse.FriendlyErrorMessage = $@"Json object validation failed. {ErrorMessage}";
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessage = ex.Message;
                }

                returnResponse.IsSuccess = true;

                log.From_IdIntegration = IntegrationID;
                await DoAPILog(log);



                returnResponse.log = log;
                return returnResponse;

            }
        }

        public static async Task<SWP_API_LogDto> DoAPILog(SWP_API_LogDto request)
        {
            using (var data = new SWP_API_LogLogic())
            {
                try
                {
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