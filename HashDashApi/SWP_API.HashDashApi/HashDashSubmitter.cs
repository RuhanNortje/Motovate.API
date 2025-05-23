using Newtonsoft.Json.Linq;
using RestSharp;
using SWP_API.BL;
using SWP_API.DAL;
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
using System.Text;

namespace SWP_API.HashDashApi
{
    public class HashDashSubmitter 
    {
        public enum ResouceCalls
        {
            [Description("/Quotations/"), EnumMember(Value = "/Quotations/")]
            quotes = 0,
            [Description("/Leads/"), EnumMember(Value = "/Leads/")]
            leads = 1,
            [Description("/Motovate/"), EnumMember(Value = "/Motovate/")]
            Motovate = 2,
        }
        public bool UseHashDash { get; set; }  
        public string URL { get; set; } 
        public string APIKey { get; set; }
        public int DealerID { get; set; }

        public HashDashSubmitter(int dealerid)
        {
            DealerID = dealerid;
            
        }
        public async Task<HashDashUpdateQuoteResponse> SubmitQuoteUpdateToHashDash(HashDashUpdateQuoteRequest request)
        {
            var response = new HashDashUpdateQuoteResponse
            {
                IsWebCallSuccess = false, success = false
            };
            try
            {

                using (var paramLogic = new ParamsAPILogic())
                {
                    //Get Params for the integration
                    List<ParamsApiDto> paramsLst = await paramLogic.GetAllParamsForDealerByCategory(DealerID, "HashDash");
                    UseHashDash = paramsLst.FirstOrDefault(x => x.CODE == "IsHashDashIntegrated")?.PARAM_VALUE == "Y" ? true : false;
                    URL = paramsLst.FirstOrDefault(x => x.CODE == "Url")?.PARAM_VALUE ?? "";
                    APIKey = paramsLst.FirstOrDefault(x => x.CODE == "APIKey")?.PARAM_VALUE ?? "";

                }

                if (UseHashDash && URL.IsNullOrWhitespace() && APIKey.IsNullOrWhitespace())
                {
                    response.FriendlyErrorMessage = $@"HashDash integration is not configured for this dealer";
                    return response;
                }

                var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashUpdateQuote);
                var restResponse = await DoWebRequest(URL, APIKey, ResouceCalls.Motovate.Description(), RestSharp.Method.Post, SerializedObject, "InputQuote");
                if (!restResponse.IsSuccessful)
                {
                    response.IsWebCallSuccess = false;
                    response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Web call content: {restResponse.Content}";
                    //ErrorHandler.LogMessage($@"Hash Dash Error: - " + restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}");
                    return response;
                }
                else
                {
                    response = Newtonsoft.Json.JsonConvert.DeserializeObject<HashDashUpdateQuoteResponse>(restResponse.Content);
                }


                response.IsWebCallSuccess = true;
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.IsWebCallSuccess = false;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
                return response;
            }
        }

        public async Task<HashDashUpdateLeadResponse> UpdateLead(HashDashUpdateLeadRequest request)
        {
            var response = new HashDashUpdateLeadResponse
            {
                IsWebCallSuccess = false
            };
            try
            {
                using (var paramLogic = new ParamsAPILogic())
                {
                    //Get Params for the integration
                    List<ParamsApiDto> paramsLst = await paramLogic.GetAllParamsForDealerByCategory(DealerID, "HashDash");
                    UseHashDash = paramsLst.FirstOrDefault(x => x.CODE == "IsHashDashIntegrated")?.PARAM_VALUE == "Y" ? true : false;

                    if (paramsLst.FirstOrDefault(x => x.CODE == "Use_PROD_URL")?.PARAM_VALUE == "Y" ? true : false)
                    {
                        URL = paramsLst.FirstOrDefault(x => x.CODE == "Lead_URL_PROD")?.PARAM_VALUE ?? "";
                        APIKey = paramsLst.FirstOrDefault(x => x.CODE == "PROD_API_Key")?.PARAM_VALUE ?? "";
                    }
                    else
                    {
                        URL = paramsLst.FirstOrDefault(x => x.CODE == "Lead_URL_Staging")?.PARAM_VALUE ?? "";
                        APIKey = paramsLst.FirstOrDefault(x => x.CODE == "VQA_API_Key")?.PARAM_VALUE ?? "";
                    }
                }

                if (UseHashDash && !URL.IsNullOrWhitespace() && !APIKey.IsNullOrWhitespace())
                {
                    response.FriendlyErrorMessage = $@"HashDash integration is not configured for this dealer";
                    return response;
                }

                var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashUpdateLead);
                var restResponse = await DoWebRequest(URL, APIKey, ResouceCalls.leads.Description(), RestSharp.Method.Post, SerializedObject, "UpdateLeads");
                if (!restResponse.IsSuccessful)
                {
                    response.IsWebCallSuccess = false;
                    response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}";
                    
                    return response;
                }
                else
                {
                   response = Newtonsoft.Json.JsonConvert.DeserializeObject<HashDashUpdateLeadResponse>(restResponse.Content);
                }

                response.SuccessMessage = restResponse.Content;
                response.IsWebCallSuccess = true;
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.IsWebCallSuccess = false;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
                return response;
            }
        }
        public async Task<HashDashCreateLeadResponse> CreateLead(HashDashCreateLeadRequest request)
        {
            var response = new HashDashCreateLeadResponse
            {
                IsWebCallSuccess = false
            };
            try
            {
                using (var paramLogic = new ParamsAPILogic())
                {
                    //Get Params for the integration
                    List<ParamsApiDto> paramsLst = await paramLogic.GetAllParamsForDealerByCategory(DealerID, "HashDash");
                    UseHashDash = paramsLst.FirstOrDefault(x => x.CODE == "IsHashDashIntegrated")?.PARAM_VALUE == "Y" ? true : false;
                    
                    if(paramsLst.FirstOrDefault(x => x.CODE == "Use_PROD_URL")?.PARAM_VALUE == "Y" ? true : false)
                            {
                        URL = paramsLst.FirstOrDefault(x => x.CODE == "Lead_URL_PROD")?.PARAM_VALUE ?? "";
                        APIKey = paramsLst.FirstOrDefault(x => x.CODE == "PROD_API_Key")?.PARAM_VALUE ?? "";
                    }
                    else
                    {
                        URL = paramsLst.FirstOrDefault(x => x.CODE == "Lead_URL_Staging")?.PARAM_VALUE ?? "";
                        APIKey = paramsLst.FirstOrDefault(x => x.CODE == "VQA_API_Key")?.PARAM_VALUE ?? "";
                    }
                }

                if (UseHashDash && (URL.IsNullOrWhitespace() || APIKey.IsNullOrWhitespace()))
                {
                    response.FriendlyErrorMessage = $@"HashDash integration is not configured for this dealer";
                    return response;
                }

                var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashCreateLead);
                var restResponse = await DoWebRequest(URL, APIKey, ResouceCalls.leads.Description(), RestSharp.Method.Post, SerializedObject, "CreateLead");
                if (!restResponse.IsSuccessful)
                {
                    response.IsWebCallSuccess = false;
                    response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Web call failed Content: {restResponse.Content}";

                    return response;
                }
                else
                {
                    response = Newtonsoft.Json.JsonConvert.DeserializeObject<HashDashCreateLeadResponse>(restResponse.Content);
                    response.IsWebCallSuccess = true;
                    if (response.message.Contains("Lead exists"))
                    {
                        response.success = true;
                    }

                    if(response.success)
                    {
                        response.SuccessMessage = restResponse.Content;
                        
                    }
                    else
                    {
                        response.FriendlyErrorMessage = response.message;
                    }
                }

               
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.IsWebCallSuccess = false;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
                return response;
            }
        }

        private async Task<RestResponse> DoWebRequest(string url, string APIKey, string resource, RestSharp.Method method, string POSTdata, string action)
        {
            try
            {

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                RestResponse response = new RestResponse();
                var client = new RestClient(url + resource + action);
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
