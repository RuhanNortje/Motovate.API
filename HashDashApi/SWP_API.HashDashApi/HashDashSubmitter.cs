using RestSharp;
using SWP_API.HashDashApi.ApiClasses.RequestObjects;
using SWP_API.HashDashApi.ApiClasses.ResponseObjects;
using SWP_API.Shared.Handlers;
using System;

namespace SWP_API.HashDashApi
{
    public class HashDashSubmitter 
    {

        //public HashDashSubmissionResponse SubmitToHashDash(HashDashSubmissionRequest request)
        //{
        //    var response = new HashDashSubmissionResponse
        //    {
        //        IsSuccess = false
        //    };
        //    try
        //    {
        //        var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashSubmission);
        //        var restResponse = DoWebRequest(request.Host, request.APIKey, RestSharp.Method.POST, SerializedObject);
        //        if (!restResponse.IsSuccessful)
        //        {
        //            response.IsSuccess = false;
        //            response.LocalErrorCode = (int)restResponse.StatusCode;
        //            response.FriendlyErrorMessage = restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}";
        //            ErrorHandler.LogMessage($@"Hash Dash Error: - " + restResponse.ErrorMessage + $@" - Contact: {restResponse.Content}");
        //            return response;
        //        }

        //        response.SuccessMessage = restResponse.Content;
        //        response.IsSuccess = true;
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorHandler.LogException(ex);
        //        response.IsSuccess = false;
        //        response.LocalErrorCode = (int)MotovateErrorsEnum.ExceptionEncountered;
        //        response.FriendlyErrorMessage = MotovateErrorsEnum.ExceptionEncountered.FriendlyErrorMessage();
        //        return response;
        //    }
        //}
        //public string GetHashDashJsonOnly(HashDashSubmissionRequest request)
        //{
        //    try
        //    {
        //        var SerializedObject = Newtonsoft.Json.JsonConvert.SerializeObject(request.HashDashSubmission);

        //        return SerializedObject;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorHandler.LogException(ex);

        //        return "";
        //    }
        //}


        //private RestResponse DoWebRequest(string url, string APIKey, RestSharp.Method method, string POSTdata)
        //{
        //    System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

        //    RestResponse response = new RestResponse();
        //    var client = new RestClient(url);
        //    var request = new RestRequest(method);
        //    //request.AddHeader("postman-token", "ce97f90a-c01b-7308-54c5-07ed72faa133");
        //    request.AddHeader("ApiKey", APIKey);
        //    request.AddHeader("cache-control", "no-cache");
        //    request.AddHeader("content-type", "application/json");
        //    request.AddParameter("application/json", POSTdata, ParameterType.RequestBody);
        //    return client.Execute(request);
        //}

    }
}
