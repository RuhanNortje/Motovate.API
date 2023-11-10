
using Newtonsoft.Json;
using RestSharp;
using SWP_API.IXApi.APIClasses;
using SWP_API.IXApi.RequestObjects;
using SWP_API.IXApi.ResponseObjects;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.IXApi
{
    public class IXApiSubmitter
    {
        //public GetFeedResonse GetDealerStockFeed(GetFeedRequest Request)
        //{
        //    var response = new GetFeedResonse() { IsSuccess = false };

        //    //Alter URL to match criteria
        //    //https://stock.service.ix.co.za/api/v1.0/list/feed/HashDash235/H4shD4sh!/active

        //    var NewURL = Request.URL + ($@"/{Request.Username}/{Request.Password}/{Request.feedType.ToString()}/DealerID={Request.IX_DealerID}");

        //    var webResponse = await DoWebRequest(NewURL, Method.Get);

        //    if (webResponse.IsSuccessful)
        //    {
        //        response = JsonConvert.DeserializeObject<GetFeedResonse>(webResponse.Content);
        //        response.IsSuccess = true;
        //        return response;
        //    }

        //    response.IsSuccess = false;
        //    return response;

        //}
        public async Task<Vehicles> GetVehicleFromFeed(GetFeedRequest Request)
        {

            //Alter URL to match criteria
            //https://stock.service.ix.co.za/api/v1.0/list/feed/HashDash235/H4shD4sh!/active


            GetFeedRequest.FeedType FeedType = GetFeedRequest.FeedType.Active;
            string NewURL;

            //Do Active
            NewURL = Request.URL + ($@"/{Request.Username}/{Request.Password}/{FeedType}");
            var webResponse = await DoWebRequest(NewURL, Method.Get);

            if (webResponse.IsSuccessful)
            {
                var feedResponse = JsonConvert.DeserializeObject<GetFeedResonse>(webResponse.Content);
                return  feedResponse.result.FirstOrDefault(x => x.vehicleStockID == Request.VehicleStockID && x.stockCode == Request.StockNo);

            }

            //Do Invalid
            FeedType = GetFeedRequest.FeedType.Invalid;
            NewURL = Request.URL + ($@"/{Request.Username}/{Request.Password}/{FeedType}");
            var invalidWebResponse = await DoWebRequest(NewURL, Method.Get);

            if (webResponse.IsSuccessful)
            {
                var feedResponse = JsonConvert.DeserializeObject<GetFeedResonse>(invalidWebResponse.Content);
                return feedResponse.result.FirstOrDefault(x => x.vehicleStockID == Request.VehicleStockID && x.stockCode == Request.StockNo);

            }

            //Do Excluded
            FeedType = GetFeedRequest.FeedType.Excluded;
            NewURL = Request.URL + ($@"/{Request.Username}/{Request.Password}/{FeedType}");
            var ExcludedWebResponse = await DoWebRequest(NewURL, Method.Get);

            if (webResponse.IsSuccessful)
            {
                var feedResponse = JsonConvert.DeserializeObject<GetFeedResonse>(ExcludedWebResponse.Content);
                return feedResponse.result.FirstOrDefault(x => x.vehicleStockID == Request.VehicleStockID && x.stockCode == Request.StockNo);

            }

            return null;

        }


        private async Task<RestResponse> DoWebRequest(string url, RestSharp.Method method)
        {
            try
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                RestResponse response = new RestResponse();
                var client = new RestClient(url);
                var request = new RestRequest();
                request.Method = method;
                request.AddHeader("cache-control", "no-cache");
                request.AddHeader("content-type", "application/json");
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
