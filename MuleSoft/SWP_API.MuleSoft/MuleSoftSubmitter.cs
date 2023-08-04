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
using SWP_API.BL;
using SWP_API.Models;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.Shared.Extensions;

namespace SWP_API.MuleSoft
{
    public class MuleSoftSubmitter
    {
        public enum ResouceCalls
        {
            [Description("leads"), EnumMember(Value = "leads")]
            leads = 0,
        }
        public async Task<UpdateLeadResponse> UpdateLead(UpdateLeadRequest Request)
        {
            using (var paramLogic = new ParamsAPILogic())
            {
                var response = new UpdateLeadResponse() { success = false };

                //Get Params for the integration
                List<ParamsApiDto> paramsLst = await paramLogic.GetAllParamsForDealerByCategory(Request.DealerID, "MuleSoft");
                var UseMuleSoft = paramsLst.FirstOrDefault(x => x.CODE == "Use_MuleSoft")?.PARAM_VALUE == "Y" ? true : false;
                var URL = paramsLst.FirstOrDefault(x => x.CODE == "URL")?.PARAM_VALUE ?? "";

                if (UseMuleSoft && !URL.IsNullOrWhitespace())
                {
                    var PostData = JsonConvert.SerializeObject(Request);

                    var webResponse = await DoWebRequest(URL,ResouceCalls.leads.Description(), Method.Patch);

                    if (webResponse.IsSuccessful)
                    {
                        response = Newtonsoft.Json.JsonConvert.DeserializeObject<UpdateLeadResponse>(webResponse.Content);
                        if (response.success)
                        {
                            response.success = true;
                            response.FriendlyErrorMessage = response.message;
                        }
                        else
                        {
                            response.success = false;
                            StringBuilder errorMsges = new StringBuilder();
                            foreach(var error in response.errorDetails)
                            {
                                errorMsges.Append($@"Code:{error.code}|Reason:{error.reason}|Message:{error.message}");
                            }
                            response.FriendlyErrorMessage = errorMsges.ToString();
                        }
                    }
                }

                return response;
            }

        }
        private async Task<RestResponse> DoWebRequest(string url,string resource, RestSharp.Method method)
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            RestResponse response = new RestResponse();
            var client = new RestClient(url);
            var request = new RestRequest(resource,method);
            request.AddHeader("cache-control", "no-cache");
            request.AddHeader("content-type", "application/json");
            return await client.ExecuteAsync(request);
        }
    }
}
