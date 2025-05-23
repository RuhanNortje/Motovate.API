using RestSharp;
using SWP_API.BL;
using SWP_API.Models;
using SWP_API.NMIApi.RequestObjects;
using SWP_API.NMIApi.ResponseObjects;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.NMIApi
{
    public class NMISubmitter
    {
        public bool UseNMI { get; set; }
        public string URL { get; set; }
        public string authGUID { get; set; }
        public string NMIDealershipID { get; set; }    


        private enum ResourceCalls
        {
            [Description("/Leads/")]
            Leads = 1
        }
        public async Task<CreateNMILeadResponse> CreateLead(CreateNMILeadRequest request)
        {
            var response = new CreateNMILeadResponse
            {
                APICallSuccess = false,
                success = false
            };
            try
            {
                using (var paramLogic = new ParamsAPILogic())
                {
                    //Get Params for the integration
                    List<ParamsApiDto> paramsLst = await paramLogic.GetAllParamsForDealerByCategory(request.DealerID, "NMI_API");
                    UseNMI = paramsLst.FirstOrDefault(x => x.CODE == "IsNMIIntegrated")?.PARAM_VALUE == "Y" ? true : false;
                    NMIDealershipID = paramsLst.FirstOrDefault(x => x.CODE == "DealershipId")?.PARAM_VALUE ?? "";
                    URL = paramsLst.FirstOrDefault(x => x.CODE == "URL")?.PARAM_VALUE ?? "";
                    authGUID = paramsLst.FirstOrDefault(x => x.CODE == "authGUID")?.PARAM_VALUE ?? "";

                }

                if (UseNMI && (URL.IsNullOrWhitespace() || authGUID.IsNullOrWhitespace() || NMIDealershipID.IsNullOrWhitespace()))
                {
                    response.FriendlyErrorMessage = $@"NMI integration is not configured for this dealer";
                    return response;
                }
                request.nmiLead.dealershipID = NMIDealershipID.ToInt();
                var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.nmiLead);
                var restResponse = await DoWebRequest(URL, authGUID, ResourceCalls.Leads.Description(), RestSharp.Method.Post, SerializedObject, "Lead");
                if (!restResponse.IsSuccessful)
                {
                    response.APICallSuccess = false;
                    response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Web call content: {restResponse.Content}";

                    return response;
                }
                else
                {
                    response = Newtonsoft.Json.JsonConvert.DeserializeObject<CreateNMILeadResponse>(restResponse.Content);
                }

                response.SuccessMessage = restResponse.Content;
                response.APICallSuccess = true;
                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.APICallSuccess = false;
                response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
                return response;
            }
        }

        private async Task<RestResponse> DoWebRequest(string url, string authGUID, string resource, RestSharp.Method method, string POSTdata, string action)
        {
            try
            {

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                RestResponse response = new RestResponse();
                var client = new RestClient(url + resource + action);
                var request = new RestRequest();
                request.Method = method;
                request.AddHeader("authguid", authGUID);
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
