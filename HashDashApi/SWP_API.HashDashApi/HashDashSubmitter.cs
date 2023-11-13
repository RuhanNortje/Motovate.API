using Newtonsoft.Json.Linq;
using RestSharp;
using SWP_API.BL;
using SWP_API.HashDashApi.ApiClasses.RequestObjects;
using SWP_API.HashDashApi.ApiClasses.ResponseObjects;
using SWP_API.HashDashApi.ResponseObjects;
using SWP_API.Models;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi
{
    public class HashDashSubmitter 
    {
        public enum ResouceCalls
        {
            [Description("/Quotes"), EnumMember(Value = "/Quotes")]
            quotes = 0,
            [Description("/Leads"), EnumMember(Value = "/Leads")]
            leads = 1,
        }
        public bool UseHashDash { get; set; }  
        public string URL { get; set; } 
        public string APIKey { get; set; }

        public HashDashSubmitter(int DealerID)
        {
            using (var paramLogic = new ParamsAPILogic())
            {
                //Get Params for the integration
                List<ParamsApiDto> paramsLst = paramLogic.GetAllParamsForDealerByCategory(DealerID, "HashDash").Result;
                UseHashDash = paramsLst.FirstOrDefault(x => x.CODE == "IsHashDashIntegrated")?.PARAM_VALUE == "Y" ? true : false;
                URL = paramsLst.FirstOrDefault(x => x.CODE == "Url")?.PARAM_VALUE ?? "";
                APIKey = paramsLst.FirstOrDefault(x => x.CODE == "APIKey")?.PARAM_VALUE ?? "";
                
            }
        }
        public async Task<HashDashSubmissionResponse> SubmitQuoteUpdateToHashDash(HashDashSubmissionRequest request)
        {
            var response = new HashDashSubmissionResponse
            {
                IsSuccess = false
            };
            try
            {

                if (UseHashDash && !URL.IsNullOrWhitespace() && !APIKey.IsNullOrWhitespace())
                {
                    response.FriendlyErrorMessage = $@"HashDash integration is not configured for this dealer";
                    return response;
                }

                var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashSubmission);
                var restResponse = await DoWebRequest(URL, APIKey, ResouceCalls.quotes.Description(), RestSharp.Method.Post, SerializedObject);
                if (!restResponse.IsSuccessful)
                {
                    response.IsSuccess = false;
                    response.LocalErrorCode = (int)restResponse.StatusCode;
                    response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}";
                    //ErrorHandler.LogMessage($@"Hash Dash Error: - " + restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}");
                    return response;
                }
                else
                {
                    response = Newtonsoft.Json.JsonConvert.DeserializeObject<HashDashSubmissionResponse>(restResponse.Content);
                }

                response.SuccessMessage = restResponse.Content;
                response.IsSuccess = true;
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.IsSuccess = false;
                response.LocalErrorCode = (int)MotovateErrorsEnum.ExceptionEncountered;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
                return response;
            }
        }

        public async Task<HashDashUpdateLeadResponse> UpdateLead(HashDashUpdateLeadRequest request)
        {
            var response = new HashDashUpdateLeadResponse
            {
                IsSuccess = false
            };
            try
            {
                if (UseHashDash && !URL.IsNullOrWhitespace() && !APIKey.IsNullOrWhitespace())
                {
                    response.FriendlyErrorMessage = $@"HashDash integration is not configured for this dealer";
                    return response;
                }

                var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashUpdateLead);
                var restResponse = await DoWebRequest(URL, APIKey, ResouceCalls.leads.Description(), RestSharp.Method.Post, SerializedObject);
                if (!restResponse.IsSuccessful)
                {
                    response.IsSuccess = false;
                    response.LocalErrorCode = (int)restResponse.StatusCode;
                    response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}";
                    
                    return response;
                }
                else
                {
                   response = Newtonsoft.Json.JsonConvert.DeserializeObject<HashDashUpdateLeadResponse>(restResponse.Content);
                }

                response.SuccessMessage = restResponse.Content;
                response.IsSuccess = true;
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.IsSuccess = false;
                response.LocalErrorCode = (int)MotovateErrorsEnum.ExceptionEncountered;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
                return response;
            }
        }
        public async Task<HashDashCreateLeadResponse> CreateLead(HashDashCreateLeadRequest request)
        {
            var response = new HashDashCreateLeadResponse
            {
                IsSuccess = false
            };
            try
            {
                if (UseHashDash && !URL.IsNullOrWhitespace() && !APIKey.IsNullOrWhitespace())
                {
                    response.FriendlyErrorMessage = $@"HashDash integration is not configured for this dealer";
                    return response;
                }

                var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashUpdateLead);
                var restResponse = await DoWebRequest(URL, APIKey, ResouceCalls.leads.Description(), RestSharp.Method.Post, SerializedObject);
                if (!restResponse.IsSuccessful)
                {
                    response.IsSuccess = false;
                    response.LocalErrorCode = (int)restResponse.StatusCode;
                    response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}";

                    return response;
                }
                else
                {
                    response = Newtonsoft.Json.JsonConvert.DeserializeObject<HashDashCreateLeadResponse>(restResponse.Content);
                }

                response.SuccessMessage = restResponse.Content;
                response.IsSuccess = true;
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.IsSuccess = false;
                response.LocalErrorCode = (int)MotovateErrorsEnum.ExceptionEncountered;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
                return response;
            }
        }

        private async Task<RestResponse> DoWebRequest(string url, string APIKey, string resource, RestSharp.Method method, string POSTdata)
        {
            try
            {

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                RestResponse response = new RestResponse();
                var client = new RestClient(url + resource);
                var request = new RestRequest();
                request.Method = method;
                request.AddHeader("ApiKey", APIKey);
                request.AddHeader("cache-control", "no-cache");
                request.AddHeader("content-type", "application/json");
                request.AddParameter("application/json", POSTdata, ParameterType.RequestBody);
                return await client.ExecuteAsync(request);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }
        }

    }
}
