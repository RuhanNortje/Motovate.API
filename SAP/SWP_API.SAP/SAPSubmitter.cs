using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using RestSharp;
using RestSharp.Serializers;
using SWP_API.Models;
using SWP_API.Models.CustomeDto;
using SWP_API.SAP.RequestObjects;
using SWP_API.SAP.ResponseObjects;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;

namespace SWP_API.SAP
{
    public class SAPSubmitter
    {
        private List<ParamsApiDto> sapParams { get; set; }
        public SAPSubmitter(List<ParamsApiDto> SAPParams)
        {
            sapParams = SAPParams;
        }
        public async Task<ReserveVehicleResponse> ReserveVehicleInSAP(ReserveVehicleRequest request)
        {
            var response = new ReserveVehicleResponse() { IsSuccess = false };
            try
            {
                var username = sapParams.FirstOrDefault(x => x.CODE == "SAP_USERNAME")?.PARAM_VALUE;
                var password = sapParams.FirstOrDefault(x => x.CODE == "SAP_PASSWORD")?.PARAM_VALUE;
                var url = sapParams.FirstOrDefault(x => x.CODE == "Reserve_Vehicle_URL")?.PARAM_VALUE;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(url))
                {
                    response.Message = $@"SAP credentials are missing in params api for dealer id : {request.DealerID}";
                    return response;
                }

                var xml = XmlUtility.SerializeObjectToPlainXML(request.VehicleDetails);
                var webResponse = await SubmitXmlWebRequest(url, "POST", xml, username, password);

                if (webResponse == null)
                {
                    response.FriendlyErrorMessage = $@"Failed to get response from SAP. Exception occured";
                    return response;
                }
                else
                {
                    //Use stream to get actual response content
                    string responseString = "";
                    using (var s = webResponse.GetResponseStream())
                    {
                        using (var sr = new StreamReader(s))
                        {
                            responseString = sr.ReadToEnd();
                        }
                    }

                    if (webResponse.StatusCode == HttpStatusCode.OK)
                    {
                        try
                        {

                            response = XmlUtility.DeserializeObject<ReserveVehicleResponse>(responseString);

                            if (response.Message == "Update Completed" || response.Message == "Vehicle already reserved")
                            {
                                response.IsSuccess = true;
                                response.Message = "Vehicle reserved successfully";
                            }
                            else
                            {
                                response.FriendlyErrorMessage = $@"Failed to reserve vehicle. SAP returned message : {response.Message}";
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorHandler.LogException(ex);
                            response.FriendlyErrorMessage = $@"Failed to deserialize response from SAP";
                        }


                    }
                    else
                    {
                        response.FriendlyErrorMessage = $@"Failed to reserve vehicle. SAP returned status code : {webResponse.StatusCode} - {responseString}";
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.FriendlyErrorMessage = $@"Failed to reserve vehicle. Exception occured - {ex.Message} {ex.InnerException}";
                return response;
            }
        }

        public async Task<HttpWebResponse> SubmitXmlWebRequest(string url, string method, string body, string username, string password)
        {


            HttpWebResponse response = null;
            try
            {
                var request = WebRequest.CreateHttp(url);
                request.Method = method;
                request.Credentials = new NetworkCredential(username, password);
                request.ContentType = "text/xml"; // Adjust this as needed

                body = $@"$xmldata={body}";
                byte[] postData = Encoding.UTF8.GetBytes(body);
                request.ContentLength = postData.Length;

                using (var requestStream = await request.GetRequestStreamAsync())
                {
                    await requestStream.WriteAsync(postData, 0, postData.Length);
                }

                response = (HttpWebResponse)await Task.Factory.FromAsync<WebResponse>(
                    request.BeginGetResponse,
                    request.EndGetResponse,
                    null
                );

                //using (var responseStream = response.GetResponseStream())
                //{
                //    using (var reader = new StreamReader(responseStream))
                //    {
                //        string responseText = await reader.ReadToEndAsync();
                //        // Process the response text as needed
                //    }
                //}

                return response;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }

        }


    }
}
