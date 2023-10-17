using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Serializers;
using SWP_API.BL;
using SWP_API.Models;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;

namespace SWP_API.MuleSoft
{
    public class MuleSoftSubmitter
    {
        public enum ResouceCalls
        {
            [Description("/lead"), EnumMember(Value = "/lead")]
            lead = 0,
        }
        public async Task<UpdateLeadResponse> UpdateLead(UpdateLeadRequest Request)
        {

            using (var paramLogic = new ParamsAPILogic())
            {
                var response = new UpdateLeadResponse() { success = false, FriendlyErrorMessage = "Failed to retieve api configuration from db" };
                try
                {
                    //Get Params for the integration
                    List<ParamsApiDto> paramsLst = await paramLogic.GetAllParamsForDealerByCategory(Request.DealerID, "MuleSoft");
                    var UseMuleSoft = paramsLst.FirstOrDefault(x => x.CODE == "Use_MuleSoft")?.PARAM_VALUE == "Y" ? true : false;
                    var URL = paramsLst.FirstOrDefault(x => x.CODE == "URL")?.PARAM_VALUE ?? "";
                    var clientID = paramsLst.FirstOrDefault(x => x.CODE == "client_id")?.PARAM_VALUE ?? "";
                    var clientSecret = paramsLst.FirstOrDefault(x => x.CODE == "client_secret")?.PARAM_VALUE ?? "";
                    if (UseMuleSoft && !URL.IsNullOrWhitespace() && !clientID.IsNullOrWhitespace() && !clientSecret.IsNullOrWhitespace())
                    {
                        try
                        {
                            var PostData = JsonConvert.SerializeObject(Request.updateLead);
                            var webResponse = await DoWebRequest(URL, clientID, clientSecret, ResouceCalls.lead.Description(), Method.Patch, PostData);

                            if (webResponse != null)
                            {
                                if (webResponse.ResponseStatus == ResponseStatus.Error || webResponse.StatusCode == 0)
                                {


                                    try
                                    {
                                        response = Newtonsoft.Json.JsonConvert.DeserializeObject<UpdateLeadResponse>(webResponse.Content);
                                        StringBuilder errorMsges = new StringBuilder();
                                        if (response.errorDetails != null)
                                        {
                                            foreach (var error in response.errorDetails)
                                            {
                                                errorMsges.Append($@"Code:{error.code}|Reason:{error.reason}|Message:{error.message}");
                                            }
                                        }

                                        if (errorMsges?.Length == 0)
                                        {
                                            ErrorHandler.LogException(webResponse.ErrorException);
                                            ErrorHandler.LogMessage($@"Content: {webResponse.Content} - ErrorMsg:{webResponse.ErrorMessage} - Server:{webResponse.Server} - PostData: {PostData}");
                                            ErrorHandler.LogMessage($@"URL:{URL} - DealerID:{Request.DealerID}");

                                            response.FriendlyErrorMessage = $@"Error calling MuleSoft API. Check Error log {DateTime.Now}";
                                        }
                                        else
                                        {
                                            response.FriendlyErrorMessage = $@"Error calling MuleSoft API. errordetails {errorMsges.ToString()}";
                                        }
                                    }
                                    catch (Exception)
                                    {
                                        ErrorHandler.LogException(webResponse.ErrorException);
                                        ErrorHandler.LogMessage($@"Content: {webResponse.Content} - ErrorMsg:{webResponse.ErrorMessage} - Server:{webResponse.Server} - PostData: {PostData}");
                                        ErrorHandler.LogMessage($@"URL:{URL} - DealerID:{Request.DealerID}");
                                        response.FriendlyErrorMessage = $@"Error calling MuleSoft API. Check Error log {DateTime.Now}";
                                    }

                                    return response;
                                }

                                response = Newtonsoft.Json.JsonConvert.DeserializeObject<UpdateLeadResponse>(webResponse.Content);
                                if (webResponse.IsSuccessful)
                                {

                                    if (response.success || response.message.Contains("Success") || response.message == "Successfully updated lead status" || response.message == "Successfully lead status updated.")
                                    {
                                        response.success = true;
                                        response.FriendlyErrorMessage = response.message;
                                    }
                                    else
                                    {
                                        response.success = false;
                                        StringBuilder errorMsges = new StringBuilder();
                                        if (response.errorDetails != null)
                                        {
                                            foreach (var error in response.errorDetails)
                                            {
                                                errorMsges.Append($@"Code:{error.code}|Reason:{error.reason}|Message:{error.message}");
                                            }
                                        }

                                        response.FriendlyErrorMessage = errorMsges.ToString();
                                    }
                                }
                                else
                                {
                                    response.FriendlyErrorMessage = $@"Error calling MuleSoft API";

                                }
                            }
                            else
                            {
                                response.FriendlyErrorMessage = $@"Error calling MuleSoft API - Web Response is null";
                            }
                        }
                        catch (Exception ex)
                        {
                            response.FriendlyErrorMessage = $@"Error calling MuleSoft API. {ex.Message}";
                            response.hadError = true;
                        }

                    }
                    else
                    {
                        response.FriendlyErrorMessage = $@"MuleSoft integration is not configured for this dealer";
                    }
                    return response;
                }
                catch (Exception ex)
                {
                    ErrorHandler.LogException(ex);
                    return response;
                }

            }

        }
        private async Task<RestResponse> DoWebRequest(string url, string client_id, string client_secret, string resource, RestSharp.Method method, string PostData)
        {
            try
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                RestResponse response = new RestResponse();
                var client = new RestClient(url + resource);
                var request = new RestRequest();
                request.Method = method;
                request.AddHeader("cache-control", "no-cache");
                request.AddHeader("content-type", "application/json");
                request.AddHeader("client_id", client_id);
                request.AddHeader("client_secret", client_secret);
                request.AddBody(PostData, ContentType.Json);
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
